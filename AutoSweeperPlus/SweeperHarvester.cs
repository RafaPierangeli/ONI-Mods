// using System;
// using System.Collections.Generic;
// using System.Runtime.CompilerServices;
// using KSerialization;
// using UnityEngine;

// namespace AutoSweeperPlus
// {
// 	[SerializationConfig(MemberSerialization.OptIn)]
// 	public sealed class SweeperHarvester : KMonoBehaviour, ICheckboxControl, ISim200ms
// 	{
// 		private const float SCAN_INTERVAL = 1f;
// 		private const float AFTER_HARVEST_COOLDOWN = 1.5f;
// 		private const float TURN_TIMEOUT = 3f;
// 		private const float TURN_FALLBACK = 0.6f;

// 		// ids de evento do vanilla
// 		private const int REFRESH_USER_MENU = 493375141;
// 		private const int COPY_SETTINGS   = -905833192;

// 		private static readonly ConditionalWeakTable<SolidTransferArm, SweeperHarvester> byArm =
// 			new ConditionalWeakTable<SolidTransferArm, SweeperHarvester>();

// 		internal static StatusItem HarvestingStatus;

// 		private static readonly Action<object, object> OnRefreshUserMenuDelegate =
// 			delegate(object component, object data)
// 			{
// 				((SweeperHarvester)component).OnRefreshUserMenu(data);
// 			};

// 		private static readonly Action<object, object> OnCopySettingsDelegate =
// 			delegate(object component, object data)
// 			{
// 				((SweeperHarvester)component).OnCopySettings(data);
// 			};

// 		[Serialize]
// 		private bool autoHarvest;

// 		[Serialize]
// 		private bool settingsInitialized;

// 		[MyCmpReq]
// 		private SolidTransferArm arm;

// 		[MyCmpReq]
// 		private Operational operational;

// 		[MyCmpGet]
// 		private ChoreDriver choreDriver;

// 		[MyCmpGet]
// 		private KSelectable selectable;

// 		private int refreshMenuHandle = -1;
// 		private int copySettingsHandle = -1;

// 		private Phase phase;
// 		private Harvestable target;
// 		private float phaseTime;
// 		private float scanCooldown;
// 		private int rotateFrames;
// 		private bool rotateSoundOn;
// 		private bool armTakenOver;
// 		private Guid statusGuid = Guid.Empty;

// 		private enum Phase
// 		{
// 			Idle,
// 			Turning,
// 			Working
// 		}

// 		internal static SweeperHarvester Get(SolidTransferArm arm)
// 		{
// 			if (arm == null)
// 				return null;
// 			return byArm.TryGetValue(arm, out SweeperHarvester h) ? h : null;
// 		}

// 		public bool AutoHarvest
// 		{
// 			get { return this.autoHarvest; }
// 			set
// 			{
// 				if (this.autoHarvest == value)
// 					return;

// 				this.autoHarvest = value;

// 				if (!value)
// 					this.Abort();

// 				if (AutoSweeperPlusMod.Options.ShowUserMenuButton && Game.Instance != null)
// 					Game.Instance.userMenu.Refresh(base.gameObject);
// 			}
// 		}

// 		internal bool IsHarvesting
// 		{
// 			get { return this.phase > Phase.Idle; }
// 		}

// 		internal bool ControlsArm
// 		{
// 			get { return this.phase != Phase.Idle && this.armTakenOver && ArmVisuals.Enabled; }
// 		}

// 		private bool ArmHasChore
// 		{
// 			get { return this.choreDriver != null && this.choreDriver.HasChore(); }
// 		}

// 		protected override void OnSpawn()
// 		{
// 			base.OnSpawn();

// 			this.refreshMenuHandle = base.Subscribe(
// 				REFRESH_USER_MENU, OnRefreshUserMenuDelegate, this);
// 			this.copySettingsHandle = base.Subscribe(
// 				COPY_SETTINGS, OnCopySettingsDelegate, this);

// 			if (!this.settingsInitialized)
// 			{
// 				this.autoHarvest = AutoSweeperPlusMod.Options.DefaultEnabled;
// 				this.settingsInitialized = true;
// 			}

// 			byArm.Remove(this.arm);
// 			byArm.Add(this.arm, this);

// 			this.scanCooldown = UnityEngine.Random.Range(0f, 1f);
// 		}

// 		protected override void OnCleanUp()
// 		{
// 			this.Abort();

// 			if (this.refreshMenuHandle != -1)
// 				base.Unsubscribe(ref this.refreshMenuHandle);

// 			if (this.copySettingsHandle != -1)
// 				base.Unsubscribe(ref this.copySettingsHandle);

// 			if (this.arm != null)
// 				byArm.Remove(this.arm);

// 			base.OnCleanUp();
// 		}

// 		// ---------- checkbox ----------

// 		public string CheckboxTitleKey => "STRINGS.UI.UISIDESCREENS.SWEEPERHARVEST.TITLE";

// 		public string CheckboxLabel =>
// 			Strings.Get("STRINGS.UI.UISIDESCREENS.SWEEPERHARVEST.LABEL");

// 		public string CheckboxTooltip
// 		{
// 			get
// 			{
// 				return Strings.Get(AutoSweeperPlusMod.Options.Mode == HarvestMode.AllRipe
// 					? "STRINGS.UI.UISIDESCREENS.SWEEPERHARVEST.TOOLTIP_ALL"
// 					: "STRINGS.UI.UISIDESCREENS.SWEEPERHARVEST.TOOLTIP_FOLLOW");
// 			}
// 		}

// 		public bool GetCheckboxValue() => this.autoHarvest;

// 		public void SetCheckboxValue(bool value) => this.AutoHarvest = value;

// 		// ---------- eventos ----------

// 		private void OnCopySettings(object data)
// 		{
// 			GameObject go = data as GameObject;
// 			if (go == null)
// 				return;

// 			SweeperHarvester other = go.GetComponent<SweeperHarvester>();
// 			if (other != null)
// 				this.AutoHarvest = other.autoHarvest;
// 		}

// 		private void OnRefreshUserMenu(object data)
// 		{
// 			if (!AutoSweeperPlusMod.Options.ShowUserMenuButton)
// 				return;

// 			bool on = this.autoHarvest;

// 			KIconButtonMenu.ButtonInfo button = new KIconButtonMenu.ButtonInfo(
// 				"action_harvest",
// 				Strings.Get(on
// 					? "STRINGS.UI.USERMENUACTIONS.SWEEPERHARVEST.DISABLE"
// 					: "STRINGS.UI.USERMENUACTIONS.SWEEPERHARVEST.ENABLE"),
// 				new System.Action(this.OnToggleFromMenu),
// 				global::Action.Find,
// 				null, null, null,
// 				Strings.Get(on
// 					? "STRINGS.UI.USERMENUACTIONS.SWEEPERHARVEST.TOOLTIP_DISABLE"
// 					: "STRINGS.UI.USERMENUACTIONS.SWEEPERHARVEST.TOOLTIP_ENABLE"),
// 				true);

// 			Game.Instance.userMenu.AddButton(base.gameObject, button, 1f);
// 		}

// 		private void OnToggleFromMenu()
// 		{
// 			this.AutoHarvest = !this.autoHarvest;
// 		}

// 		// ---------- sim ----------

// 		public void Sim200ms(float dt)
// 		{
// 			try
// 			{
// 				if (this.phase == Phase.Idle)
// 					this.TryStart(dt);
// 				else
// 					this.Advance(dt);
// 			}
// 			catch (Exception e)
// 			{
// 				AutoSweeperPlusMod.Warn("Erro na colheita, abandonando alvo: " + e);
// 				this.Abort();
// 			}
// 		}

// 		private void TryStart(float dt)
// 		{
// 			if (!this.autoHarvest)
// 				return;

// 			this.scanCooldown -= dt;
// 			if (this.scanCooldown > 0f)
// 				return;

// 			this.scanCooldown = SCAN_INTERVAL;

// 			if (!this.operational.IsOperational)
// 				return;

// 			ModOptions cfg = AutoSweeperPlusMod.Options;

// 			bool armHasChore = this.ArmHasChore;
// 			if (armHasChore && cfg.RequireIdle)
// 				return;

// 			Harvestable candidate = this.FindTarget();
// 			if (candidate == null || !HarvestClaims.TryClaim(candidate, this))
// 				return;

// 			this.target = candidate;
// 			this.phaseTime = 0f;
// 			this.rotateFrames = 0;
// 			this.armTakenOver = !armHasChore && cfg.AnimateArm && ArmVisuals.Enabled;
// 			this.phase = this.armTakenOver ? Phase.Turning : Phase.Working;
// 			this.operational.SetActive(true, false);

// 			if (this.selectable != null && HarvestingStatus != null)
// 				this.statusGuid = this.selectable.AddStatusItem(
// 					HarvestingStatus, candidate.GetProperName());
// 		}

// 		private void Advance(float dt)
// 		{
// 			if (!this.autoHarvest || !this.operational.IsOperational || !this.IsTargetStillValid())
// 			{
// 				this.Abort();
// 				return;
// 			}

// 			this.phaseTime += dt;

// 			if (this.phase == Phase.Turning)
// 			{
// 				bool done;

// 				if (!this.ControlsArm)
// 				{
// 					done = true;
// 				}
// 				else if (ArmVisuals.TryGetRotationComplete(this.arm, out bool complete))
// 				{
// 					done = complete && this.rotateFrames >= 2;
// 				}
// 				else
// 				{
// 					done = this.phaseTime >= TURN_FALLBACK;
// 				}

// 				if (done || this.phaseTime >= TURN_TIMEOUT)
// 				{
// 					this.phase = Phase.Working;
// 					this.phaseTime = 0f;
// 				}
// 				return;
// 			}

// 			if (this.phase == Phase.Working &&
// 				this.phaseTime >= AutoSweeperPlusMod.Options.Duration)
// 			{
// 				this.Complete();
// 			}
// 		}

// 		internal void DriveArm(float dt)
// 		{
// 			if (this.target == null)
// 				return;

// 			Vector3 dir = TargetPoint(this.target) - base.transform.GetPosition();
// 			dir.z = 0f;

// 			if (dir.sqrMagnitude < 1e-6f)
// 				dir = Vector3.up;

// 			dir.Normalize();
// 			ArmVisuals.RotateArm(this.arm, dir, dt);

// 			if (this.phase == Phase.Turning)
// 			{
// 				this.rotateFrames++;
// 				ArmVisuals.SetIdleAnim(this.arm);

// 				if (!this.rotateSoundOn)
// 				{
// 					ArmVisuals.StartRotateSound(this.arm);
// 					this.rotateSoundOn = true;
// 				}
// 				return;
// 			}

// 			if (this.rotateSoundOn)
// 			{
// 				ArmVisuals.StopRotateSound(this.arm);
// 				this.rotateSoundOn = false;
// 			}

// 			ArmVisuals.SetPickupAnim(this.arm);
// 		}

// 		// ---------- busca ----------

// 		private Harvestable FindTarget()
// 		{
// 			int selfCell = Grid.PosToCell(this);
// 			if (!Grid.IsValidCell(selfCell))
// 				return null;

// 			Grid.CellToXY(selfCell, out int ax, out int ay);
// 			int worldId = (int)Grid.WorldIdx[selfCell];

// 			int range = Math.Max(1, this.arm.pickupRange);
// 			int tolX = range + 2;
// 			int tolY = range + 3;

// 			HarvestMode mode = AutoSweeperPlusMod.Options.Mode;

// 			Harvestable best = null;
// 			int bestDist = int.MaxValue;
// 			int bestCell = int.MaxValue;

// 			List<Harvestable> plants = Components.Harvestables.Items;
// 			for (int i = 0; i < plants.Count; i++)
// 			{
// 				Harvestable plant = plants[i];
// 				if (plant == null || !plant.CanBeHarvested)
// 					continue;

// 				int cell = Grid.PosToCell(plant);
// 				if (!Grid.IsValidCell(cell))
// 					continue;
// 				if ((int)Grid.WorldIdx[cell] != worldId)
// 					continue;

// 				Grid.CellToXY(cell, out int px, out int py);

// 				int dx = Math.Abs(px - ax);
// 				if (dx > tolX)
// 					continue;

// 				int dy = Math.Abs(py - ay);
// 				if (dy > tolY)
// 					continue;

// 				int dist = dx + dy;
// 				if (dist > bestDist)
// 					continue;
// 				if (dist == bestDist && cell >= bestCell)
// 					continue;

// 				if (!ModeAllows(plant, mode))
// 					continue;
// 				if (plant.GetWorker() != null)
// 					continue;
// 				if (HarvestClaims.IsClaimedByOther(plant, this))
// 					continue;
// 				if (!this.IsReachable(plant, cell))
// 					continue;

// 				best = plant;
// 				bestDist = dist;
// 				bestCell = cell;
// 			}

// 			return best;
// 		}

// 		private static bool ModeAllows(Harvestable plant, HarvestMode mode)
// 		{
// 			if (mode == HarvestMode.AllRipe)
// 				return true;

// 			HarvestDesignatable designatable = plant.harvestDesignatable;
// 			return designatable != null &&
// 			       (designatable.MarkedForHarvest || designatable.HarvestWhenReady);
// 		}

// 		private bool IsTargetStillValid()
// 		{
// 			if (this.target == null || !this.target.CanBeHarvested)
// 				return false;
// 			if (this.target.GetWorker() != null)
// 				return false;
// 			if (!HarvestClaims.IsClaimedBy(this.target, this))
// 				return false;

// 			int targetCell = Grid.PosToCell(this.target);
// 			int selfCell = Grid.PosToCell(this);

// 			if (!Grid.IsValidCell(targetCell) || !Grid.IsValidCell(selfCell))
// 				return false;
// 			if (Grid.WorldIdx[targetCell] != Grid.WorldIdx[selfCell])
// 				return false;

// 			return this.IsReachable(this.target, targetCell);
// 		}

// 		private bool IsReachable(Harvestable plant, int baseCell)
// 		{
// 			if (this.CellReachable(baseCell))
// 				return true;

// 			OccupyArea area = SweeperHarvestCache.GetArea(plant);
// 			if (area == null)
// 				return false;

// 			CellOffset[] offsets = area.OccupiedCellsOffsets;
// 			if (offsets == null)
// 				return false;

// 			for (int i = 0; i < offsets.Length; i++)
// 			{
// 				int cell = Grid.OffsetCell(baseCell, offsets[i]);
// 				if (Grid.IsValidCell(cell) && this.CellReachable(cell))
// 					return true;
// 			}

// 			return false;
// 		}

// 		private bool CellReachable(int cell)
// 		{
// 			return this.arm.IsCellReachable(cell);
// 		}

// 		private static Vector3 TargetPoint(Harvestable plant)
// 		{
// 			return plant.GetTargetPoint();
// 		}

// 		// ---------- conclusao ----------

// 		private void Complete()
// 		{
// 			Harvestable plant = this.target;
// 			if (plant == null)
// 			{
// 				this.End();
// 				return;
// 			}

// 			string plantName = plant.GetProperName();
// 			bool harvested = HarvestAccess.HarvestLikeDuplicant(plant);

// 			this.End();
// 			this.scanCooldown = AFTER_HARVEST_COOLDOWN;

// 			if (harvested
// 				&& AutoSweeperPlusMod.Options.PopFx
// 				&& PopFXManager.Instance != null
// 				&& plant != null)
// 			{
// 				PopFXManager.Instance.SpawnFX(
// 					PopFXManager.Instance.sprite_Plus,
// 					string.Format(Strings.Get("STRINGS.AUTOSWEEPERPLUS.POPFX.HARVESTED"), plantName),
// 					plant.transform, 1.5f, false);
// 			}
// 		}

// 		private void Abort()
// 		{
// 			if (this.phase != Phase.Idle || this.target != null)
// 				this.End();
// 		}

// 		private void End()
// 		{
// 			if (this.target != null)
// 				HarvestClaims.Release(this.target, this);

// 			this.target = null;

// 			if (this.armTakenOver && this.arm != null)
// 			{
// 				try
// 				{
// 					if (this.rotateSoundOn)
// 						ArmVisuals.StopRotateSound(this.arm);
// 					ArmVisuals.SetIdleAnim(this.arm);
// 				}
// 				catch
// 				{
// 					// animacao ja pode ter sido desligada
// 				}
// 			}

// 			this.rotateSoundOn = false;
// 			this.armTakenOver = false;
// 			this.phase = Phase.Idle;
// 			this.phaseTime = 0f;

// 			if (this.statusGuid != Guid.Empty && this.selectable != null)
// 				this.statusGuid = this.selectable.RemoveStatusItem(this.statusGuid, false);
// 			this.statusGuid = Guid.Empty;

// 			if (this.operational != null)
// 				this.operational.SetActive(this.ArmHasChore, false);
// 		}
// 	}
// }

//v2 - testes

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using KSerialization;
using UnityEngine;

namespace AutoSweeperPlus
{
	[SerializationConfig(MemberSerialization.OptIn)]
	public sealed class SweeperHarvester : KMonoBehaviour, ISim200ms
	{
		private const float SCAN_INTERVAL = 1f;
		private const float AFTER_HARVEST_COOLDOWN = 1.5f;
		private const float TURN_TIMEOUT = 3f;
		private const float TURN_FALLBACK = 0.6f;

		private const int REFRESH_USER_MENU = 493375141;
		private const int COPY_SETTINGS   = -905833192;

		private static readonly ConditionalWeakTable<SolidTransferArm, SweeperHarvester> byArm =
			new ConditionalWeakTable<SolidTransferArm, SweeperHarvester>();

		private static readonly Action<object, object> OnRefreshUserMenuDelegate =
			delegate(object component, object data)
			{
				((SweeperHarvester)component).OnRefreshUserMenu(data);
			};

		private static readonly Action<object, object> OnCopySettingsDelegate =
			delegate(object component, object data)
			{
				((SweeperHarvester)component).OnCopySettings(data);
			};

		internal static StatusItem HarvestingStatus;

		[MyCmpReq]
		public SolidTransferArm arm;

		[MyCmpReq]
		public Operational operational;

		[MyCmpGet]
		public ChoreDriver choreDriver;

		[MyCmpGet]
		public KSelectable selectable;

		[Serialize]
		private bool autoHarvest;

		[Serialize]
		private bool settingsInitialized;

		private int refreshMenuHandle = -1;
		private int copySettingsHandle = -1;

		private SweeperArmRange rangeComp;

		private Phase phase;
		private Harvestable target;
		private float phaseTime;
		private float scanCooldown;
		private int rotateFrames;
		private bool rotateSoundOn;
		private bool armTakenOver;
		private Guid statusGuid = Guid.Empty;

		private enum Phase
		{
			Idle,
			Turning,
			Working
		}

		internal static SweeperHarvester Get(SolidTransferArm arm)
		{
			if (arm == null)
				return null;
			return byArm.TryGetValue(arm, out SweeperHarvester h) ? h : null;
		}

		public bool AutoHarvest
		{
			get { return this.autoHarvest; }
			set
			{
				if (this.autoHarvest == value)
					return;

				this.autoHarvest = value;

				if (!value)
					this.Abort();

				if (AutoSweeperPlusMod.Options.ShowUserMenuButton && Game.Instance != null)
					Game.Instance.userMenu.Refresh(base.gameObject);
			}
		}

		internal bool IsHarvesting
		{
			get { return this.phase > Phase.Idle; }
		}

		internal bool ControlsArm
		{
			get { return this.phase != Phase.Idle && this.armTakenOver && ArmVisuals.Enabled; }
		}

		private bool ArmHasChore
		{
			get { return this.choreDriver != null && this.choreDriver.HasChore(); }
		}

		private SweeperArmRange RangeComp
		{
			get
			{
				if (this.rangeComp == null)
					this.rangeComp = this.GetComponent<SweeperArmRange>();
				return this.rangeComp;
			}
		}

		private void GetSpans(out int width, out int height)
		{
			SweeperArmRange comp = this.RangeComp;
			if (comp != null)
			{
				width = comp.rangeWidth;
				height = comp.rangeHeight;
			}
			else
			{
				int fallback = Mathf.Max(1, this.arm.pickupRange);
				width = fallback;
				height = fallback;
			}

			width = Mathf.Max(1, width);
			height = Mathf.Max(1, height);
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();

			this.refreshMenuHandle = base.Subscribe(
				REFRESH_USER_MENU, OnRefreshUserMenuDelegate, this);
			this.copySettingsHandle = base.Subscribe(
				COPY_SETTINGS, OnCopySettingsDelegate, this);

			if (!this.settingsInitialized)
			{
				this.autoHarvest = AutoSweeperPlusMod.Options.DefaultEnabled;
				this.settingsInitialized = true;
			}

			byArm.Remove(this.arm);
			byArm.Add(this.arm, this);

			this.scanCooldown = UnityEngine.Random.Range(0f, 1f);
		}

		protected override void OnCleanUp()
		{
			this.Abort();

			if (this.refreshMenuHandle != -1)
				base.Unsubscribe(ref this.refreshMenuHandle);

			if (this.copySettingsHandle != -1)
				base.Unsubscribe(ref this.copySettingsHandle);

			if (this.arm != null)
				byArm.Remove(this.arm);

			base.OnCleanUp();
		}

		// ---------- eventos ----------

		private void OnCopySettings(object data)
		{
			GameObject go = data as GameObject;
			if (go == null)
				return;

			SweeperHarvester other = go.GetComponent<SweeperHarvester>();
			if (other != null)
				this.AutoHarvest = other.autoHarvest;
		}

		private void OnRefreshUserMenu(object data)
		{
			if (!AutoSweeperPlusMod.Options.ShowUserMenuButton)
				return;

			bool on = this.autoHarvest;

			KIconButtonMenu.ButtonInfo button = new KIconButtonMenu.ButtonInfo(
				"action_harvest",
				Strings.Get(on
					? "STRINGS.UI.USERMENUACTIONS.SWEEPERHARVEST.DISABLE"
					: "STRINGS.UI.USERMENUACTIONS.SWEEPERHARVEST.ENABLE"),
				new System.Action(this.OnToggleFromMenu),
				global::Action.Find,
				null, null, null,
				Strings.Get(on
					? "STRINGS.UI.USERMENUACTIONS.SWEEPERHARVEST.TOOLTIP_DISABLE"
					: "STRINGS.UI.USERMENUACTIONS.SWEEPERHARVEST.TOOLTIP_ENABLE"),
				true);

			Game.Instance.userMenu.AddButton(base.gameObject, button, 1f);
		}

		private void OnToggleFromMenu()
		{
			this.AutoHarvest = !this.autoHarvest;
		}

		// ---------- sim ----------

		public void Sim200ms(float dt)
		{
			try
			{
				if (this.phase == Phase.Idle)
					this.TryStart(dt);
				else
					this.Advance(dt);
			}
			catch (Exception e)
			{
				AutoSweeperPlusMod.Warn("Erro na colheita, abandonando alvo: " + e);
				this.Abort();
			}
		}

		private void TryStart(float dt)
		{
			if (!this.autoHarvest)
				return;

			this.scanCooldown -= dt;
			if (this.scanCooldown > 0f)
				return;

			this.scanCooldown = SCAN_INTERVAL;

			if (!this.operational.IsOperational)
				return;

			ModOptions cfg = AutoSweeperPlusMod.Options;

			bool armHasChore = this.ArmHasChore;
			if (armHasChore && cfg.RequireIdle)
				return;

			Harvestable candidate = this.FindTarget();
			if (candidate == null || !HarvestClaims.TryClaim(candidate, this))
				return;

			this.target = candidate;
			this.phaseTime = 0f;
			this.rotateFrames = 0;
			this.armTakenOver = !armHasChore && cfg.AnimateArm && ArmVisuals.Enabled;
			this.phase = this.armTakenOver ? Phase.Turning : Phase.Working;
			this.operational.SetActive(true, false);

			if (this.selectable != null && HarvestingStatus != null)
				this.statusGuid = this.selectable.AddStatusItem(
					HarvestingStatus, candidate.GetProperName());
		}

		private void Advance(float dt)
		{
			if (!this.autoHarvest || !this.operational.IsOperational || !this.IsTargetStillValid())
			{
				this.Abort();
				return;
			}

			this.phaseTime += dt;

			if (this.phase == Phase.Turning)
			{
				bool done;

				if (!this.ControlsArm)
				{
					done = true;
				}
				else if (ArmVisuals.TryGetRotationComplete(this.arm, out bool complete))
				{
					done = complete && this.rotateFrames >= 2;
				}
				else
				{
					done = this.phaseTime >= TURN_FALLBACK;
				}

				if (done || this.phaseTime >= TURN_TIMEOUT)
				{
					this.phase = Phase.Working;
					this.phaseTime = 0f;
				}
				return;
			}

			if (this.phase == Phase.Working &&
				this.phaseTime >= AutoSweeperPlusMod.Options.Duration)
			{
				this.Complete();
			}
		}

		internal void DriveArm(float dt)
		{
			if (this.target == null)
				return;

			Vector3 dir = TargetPoint(this.target) - base.transform.GetPosition();
			dir.z = 0f;

			if (dir.sqrMagnitude < 1e-6f)
				dir = Vector3.up;

			dir.Normalize();
			ArmVisuals.RotateArm(this.arm, dir, dt);

			if (this.phase == Phase.Turning)
			{
				this.rotateFrames++;
				ArmVisuals.SetIdleAnim(this.arm);

				if (!this.rotateSoundOn)
				{
					ArmVisuals.StartRotateSound(this.arm);
					this.rotateSoundOn = true;
				}
				return;
			}

			if (this.rotateSoundOn)
			{
				ArmVisuals.StopRotateSound(this.arm);
				this.rotateSoundOn = false;
			}

			ArmVisuals.SetPickupAnim(this.arm);
		}

		// ---------- busca ----------

		private Harvestable FindTarget()
		{
			int selfCell = Grid.PosToCell(this);
			if (!Grid.IsValidCell(selfCell))
				return null;

			Grid.CellToXY(selfCell, out int ax, out int ay);
			int worldId = (int)Grid.WorldIdx[selfCell];

			this.GetSpans(out int width, out int height);

			int tolX = width + 2;
			int tolY = height + 3;

			HarvestMode mode = AutoSweeperPlusMod.Options.Mode;

			Harvestable best = null;
			int bestDist = int.MaxValue;
			int bestCell = int.MaxValue;

			List<Harvestable> plants = Components.Harvestables.Items;
			for (int i = 0; i < plants.Count; i++)
			{
				Harvestable plant = plants[i];
				if (plant == null || !plant.CanBeHarvested)
					continue;

				int cell = Grid.PosToCell(plant);
				if (!Grid.IsValidCell(cell))
					continue;
				if ((int)Grid.WorldIdx[cell] != worldId)
					continue;

				Grid.CellToXY(cell, out int px, out int py);

				int dx = Math.Abs(px - ax);
				if (dx > tolX)
					continue;

				int dy = Math.Abs(py - ay);
				if (dy > tolY)
					continue;

				int dist = dx + dy;
				if (dist > bestDist)
					continue;
				if (dist == bestDist && cell >= bestCell)
					continue;

				if (!ModeAllows(plant, mode))
					continue;
				if (plant.GetWorker() != null)
					continue;
				if (HarvestClaims.IsClaimedByOther(plant, this))
					continue;
				if (!this.IsReachable(plant, cell, width, height))
					continue;

				best = plant;
				bestDist = dist;
				bestCell = cell;
			}

			return best;
		}

		private static bool ModeAllows(Harvestable plant, HarvestMode mode)
		{
			if (mode == HarvestMode.AllRipe)
				return true;

			HarvestDesignatable designatable = plant.harvestDesignatable;
			return designatable != null &&
			       (designatable.MarkedForHarvest || designatable.HarvestWhenReady);
		}

		private bool IsTargetStillValid()
		{
			if (this.target == null || !this.target.CanBeHarvested)
				return false;
			if (this.target.GetWorker() != null)
				return false;
			if (!HarvestClaims.IsClaimedBy(this.target, this))
				return false;

			int targetCell = Grid.PosToCell(this.target);
			int selfCell = Grid.PosToCell(this);

			if (!Grid.IsValidCell(targetCell) || !Grid.IsValidCell(selfCell))
				return false;
			if (Grid.WorldIdx[targetCell] != Grid.WorldIdx[selfCell])
				return false;

			this.GetSpans(out int width, out int height);
			return this.IsReachable(this.target, targetCell, width, height);
		}

		private bool IsReachable(Harvestable plant, int baseCell, int width, int height)
		{
			if (this.CellReachable(baseCell, width, height))
				return true;

			OccupyArea area = SweeperHarvestCache.GetArea(plant);
			if (area == null)
				return false;

			CellOffset[] offsets = area.OccupiedCellsOffsets;
			if (offsets == null)
				return false;

			for (int i = 0; i < offsets.Length; i++)
			{
				int cell = Grid.OffsetCell(baseCell, offsets[i]);
				if (Grid.IsValidCell(cell) && this.CellReachable(cell, width, height))
					return true;
			}

			return false;
		}

		private bool CellReachable(int cell, int width, int height)
		{
			if (!Grid.IsValidCell(cell))
				return false;

			int selfCell = Grid.PosToCell(this);
			if (!Grid.IsValidCell(selfCell))
				return false;
			if (Grid.WorldIdx[cell] != Grid.WorldIdx[selfCell])
				return false;

			Grid.CellToXY(cell, out int x, out int y);
			Grid.CellToXY(selfCell, out int sx, out int sy);

			if (Math.Abs(x - sx) > width)
				return false;
			if (Math.Abs(y - sy) > height)
				return false;

			return this.arm.IsCellReachable(cell);
		}

		private static Vector3 TargetPoint(Harvestable plant)
		{
			return plant.GetTargetPoint();
		}

		// ---------- conclusao ----------

		private void Complete()
		{
			Harvestable plant = this.target;
			if (plant == null)
			{
				this.End();
				return;
			}

			string plantName = plant.GetProperName();
			bool harvested = HarvestAccess.HarvestLikeDuplicant(plant);

			this.End();
			this.scanCooldown = AFTER_HARVEST_COOLDOWN;

			if (harvested
				&& AutoSweeperPlusMod.Options.PopFx
				&& PopFXManager.Instance != null
				&& plant != null)
			{
				PopFXManager.Instance.SpawnFX(
					PopFXManager.Instance.sprite_Plus,
					string.Format(Strings.Get("STRINGS.AUTOSWEEPERPLUS.POPFX.HARVESTED"), plantName),
					plant.transform, 1.5f, false);
			}
		}

		private void Abort()
		{
			if (this.phase != Phase.Idle || this.target != null)
				this.End();
		}

		private void End()
		{
			if (this.target != null)
				HarvestClaims.Release(this.target, this);

			this.target = null;

			if (this.armTakenOver && this.arm != null)
			{
				try
				{
					if (this.rotateSoundOn)
						ArmVisuals.StopRotateSound(this.arm);
					ArmVisuals.SetIdleAnim(this.arm);
				}
				catch
				{
					// animacao ja pode ter sido desligada
				}
			}

			this.rotateSoundOn = false;
			this.armTakenOver = false;
			this.phase = Phase.Idle;
			this.phaseTime = 0f;

			if (this.statusGuid != Guid.Empty && this.selectable != null)
				this.statusGuid = this.selectable.RemoveStatusItem(this.statusGuid, false);
			this.statusGuid = Guid.Empty;

			if (this.operational != null)
				this.operational.SetActive(this.ArmHasChore, false);
		}
	}
}