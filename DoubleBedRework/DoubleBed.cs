using System;
using System.Collections.Generic;
using Klei.AI;
using UnityEngine;

namespace DoubleBed
{
	internal class DoubleBed :
	Workable,
	IBasicBuilding
	{
		protected override void OnSpawn()
		{
			Components.BasicBuildings.Add(this);

			// Andar de baixo: Sleepable + DefragmentationZone (bionico), ambos no proprio predio
			Sleepable lower = base.GetComponent<Sleepable>();
			this.HookWorkable(lower, 0);
			this.HookWorkable(base.GetComponent<DefragmentationZone>(), 0);

			if (this.sleepables == null || this.sleepables.Length < 2)
			{
				this.sleepables = new Sleepable[2];
			}
			this.sleepables[0] = lower;

			int upperCell = Grid.OffsetCell(Grid.PosToCell(this), 0, 1);
			DoubleBedUpperMarker marker = DoubleBedUpperMarker.Find(upperCell);
			if (marker == null)
			{
				this.CreateUpper(upperCell);
			}
			else if (this.sleepables[1] == null)
			{
				// Caso o locator tenha sido carregado antes deste OnSpawn
				this.RegisterUpper(marker.GetComponent<Sleepable>());
			}

			this.SyncUpperIcon();
			this.ToggleLedder(true);
		}

		private void CreateUpper(int upperCell)
		{
			GameObject prefab = Assets.GetPrefab(DoubleBedUpperLocator.ID);
			if (prefab == null)
			{
				Debug.LogError("[DoubleBed] Prefab " + DoubleBedUpperLocator.ID + " nao encontrado. Andar de cima desativado.");
				return;
			}
			GameObject go = Util.KInstantiate(prefab, null, null);
			go.transform.SetPosition(Grid.CellToPosCBC(upperCell, Grid.SceneLayer.BuildingFront));
			go.SetActive(true);
		}

		// Chamado pelo DoubleBedUpperMarker quando o locator de cima esta ativo
		public void RegisterUpper(Sleepable upper)
		{
			if (upper == null)
			{
				return;
			}
			if (this.sleepables == null || this.sleepables.Length < 2)
			{
				this.sleepables = new Sleepable[2];
			}
			if (this.sleepables[1] == upper)
			{
				return;
			}
			this.sleepables[1] = upper;

			// Sono (duplicante normal) e defragmentacao (bionico) do andar de cima
			this.HookWorkable(upper, 1);
			this.HookWorkable(upper.GetComponent<DefragmentationZone>(), 1);

			this.SyncUpperIcon();
		}

		// Chamado quando o locator de cima e destruido
		public void UnregisterUpper(Sleepable upper)
		{
			if (this.sleepables != null && this.sleepables.Length > 1 && this.sleepables[1] == upper)
			{
				this.sleepables[1] = null;
			}
		}

		// Registra o offset de animacao para qualquer workable da cama (sono ou bionico).
		// SEMPRE Delegate.Combine: o DefragmentationZone ja se auto-hooka no OnSpawn
		// para aplicar BedHealth — usar "=" aqui quebraria a cura vanilla.
		private void HookWorkable(Workable workable, int bedId)
		{
			if (workable == null)
			{
				return;
			}

			workable.OnWorkableEventCB = (Action<Workable, Workable.WorkableEvent>)Delegate.Combine(
				workable.OnWorkableEventCB,
				new Action<Workable, Workable.WorkableEvent>(delegate (Workable w, Workable.WorkableEvent evt)
				{
					this.OnWorkableEvent(w, evt, bedId);
				}));
		}

		// Offset aplicado ao worker conforme andar e tipo de ocupante
		private Vector3 GetOffset(Workable workable, int bedId)
		{
			// Embaixo ja esta correto: o Bed vanilla posiciona o worker
			if (bedId == 0)
			{
				return Vector3.zero;
			}

			// Bionico nao usa Sleepable: quem trabalha e o DefragmentationZone,
			// e a ancora do anim_bionic_kanim difere do anim_sleep_bed_kanim.
			if (!(workable is Sleepable))
			{
				return new Vector3(0f, this.bionicUpperOffsetY, 0f);
			}

			return this.animOffset[1];
		}

		private void OnWorkableEvent(Workable workable, Workable.WorkableEvent workable_event, int bed_id)
		{
			if (workable_event == Workable.WorkableEvent.WorkStarted)
			{
				// Bionico cuida dos proprios efeitos (BedHealth) no DefragmentationZone
				if (workable is Sleepable)
				{
					this.AddEffects(workable.worker);
				}
				this.UpdateOffset(workable.worker, this.GetOffset(workable, bed_id));
				return;
			}

			if (workable_event != Workable.WorkableEvent.WorkStopped)
			{
				return;
			}

			if (workable is Sleepable)
			{
				this.RemoveEffects(workable.worker);
			}

			// Reverte exatamente o mesmo offset aplicado na entrada
			this.UpdateOffset(workable.worker, -this.GetOffset(workable, bed_id));
		}

		public void SyncUpperIcon()
		{
			Sleepable upper = (this.sleepables != null && this.sleepables.Length > 1) ? this.sleepables[1] : null;
			if (upper == null)
			{
				return;
			}

			Building upperBuilding = upper.GetComponent<Building>();
			if (upperBuilding == null)
			{
				return;
			}

			string skinId = this.GetCurrentSkinId();
			SkinDef skin = (skinId != null) ? SkinRegistry.Find(skinId) : null;
			string animFile = (skin != null && !string.IsNullOrEmpty(skin.AnimFile)) ? skin.AnimFile : "doublebed_kanim";

			BuildingDef def = UpperBeds.Get(animFile);
			if (def != null)
			{
				upperBuilding.Def = def;
			}

			// 2) NOME: acompanha o nome da cama de baixo (que ja inclui a skin)
			KSelectable lowerSelectable = this.GetComponent<KSelectable>();
			KSelectable upperSelectable = upper.GetComponent<KSelectable>();
			if (lowerSelectable == null || upperSelectable == null)
			{
				return;
			}

			string wanted = lowerSelectable.GetProperName() + " " + STRINGS.BUILDINGS.PREFABS.DOUBLEBED.UP;
			if (upperSelectable.GetProperName() != wanted)
			{
				upperSelectable.SetName(wanted);
			}

			// 3) Painel de detalhes aberto nele precisa redesenhar o titulo
			if (DetailsScreen.Instance != null && DetailsScreen.Instance.target == upper.gameObject)
			{
				DetailsScreen.Instance.RefreshTitle();
			}
		}

		private string GetCurrentSkinId()
		{
			BuildingFacade facade = this.GetComponent<BuildingFacade>();
			if (facade == null || facade.IsOriginal || facade.CurrentFacade == "DEFAULT_FACADE")
			{
				return null;
			}
			return facade.CurrentFacade;
		}

		protected override void OnCleanUp()
		{
			Components.BasicBuildings.Remove(this);

			int upperCell = Grid.OffsetCell(Grid.PosToCell(this), 0, 1);
			DoubleBedUpperMarker marker = DoubleBedUpperMarker.Find(upperCell);
			if (marker != null)
			{
				Util.KDestroyGameObject(marker.gameObject);
			}

			this.sleepables = null;
			this.ToggleLedder(false);
		}

		private void ToggleLedder(bool flag)
		{
			int i = Grid.PosToCell(this);
			Grid.HasLadder[i] = flag;
		}

		private void UpdateOffset(WorkerBase worker, Vector3 offset)
		{
			if (worker == null || offset == Vector3.zero)
			{
				return;
			}
			KBatchedAnimController anim = worker.GetComponent<KBatchedAnimController>();
			if (anim != null)
			{
				anim.Offset += offset;
			}
		}

		private void AddEffects(WorkerBase worker)
		{
			if (worker == null)
			{
				return;
			}
			if (this.effects != null)
			{
				foreach (string effect_id in this.effects)
				{
					worker.GetComponent<Effects>().Add(effect_id, false);
				}
			}
			Room roomOfGameObject = Game.Instance.roomProber.GetRoomOfGameObject(base.gameObject);
			if (roomOfGameObject == null)
			{
				return;
			}
			RoomType roomType = roomOfGameObject.roomType;
			foreach (KeyValuePair<string, string> keyValuePair in DoubleBed.roomSleepingEffects)
			{
				if (keyValuePair.Key == roomType.Id)
				{
					worker.GetComponent<Effects>().Add(keyValuePair.Value, false);
				}
			}
			roomType.TriggerRoomEffects(base.GetComponent<KPrefabID>(), worker.GetComponent<Effects>());
		}

		private void RemoveEffects(WorkerBase worker)
		{
			if (worker == null)
			{
				return;
			}
			if (this.effects != null)
			{
				foreach (string effect_id in this.effects)
				{
					worker.GetComponent<Effects>().Remove(effect_id);
				}
			}
			foreach (KeyValuePair<string, string> keyValuePair in DoubleBed.roomSleepingEffects)
			{
				worker.GetComponent<Effects>().Remove(keyValuePair.Value);
			}
		}

		public override void CollectDescriptors(GameObject go, List<Descriptor> descriptors)
		{
			if (this.effects == null)
			{
				return;
			}
			if (this.effectDescriptorMemoizers == null || this.effectDescriptorMemoizers.Length < this.effects.Length)
			{
				Array.Resize<Effect.DescriptorMemoizer>(ref this.effectDescriptorMemoizers, this.effects.Length);
			}
			for (int i = 0; i < this.effects.Length; i++)
			{
				string text = this.effects[i];
				if (!string.IsNullOrEmpty(text))
				{
					this.effectDescriptorMemoizers[i].CollectModifierDescriptors(descriptors, text, false);
				}
			}
		}

		public string[] effects;

		public Vector3[] animOffset = new Vector3[]
		{
			new Vector3(0f, 0f, 0f),
			new Vector3(0f, 0.3f, 0f)
		};

		public float bionicUpperOffsetY = 0.3f;

		public Sleepable[] sleepables;

		private static Dictionary<string, string> roomSleepingEffects = new Dictionary<string, string>
		{
			{ "Barracks", "BarracksStamina" },
			{ "Bedroom", "LuxuryBarracksStamina" },
			{ "Private Bedroom", "BedroomStamina" },
			{DoubleCotEffects.MORALE_ID, DoubleCotEffects.STAMINA_ID}
		};

		private Effect.DescriptorMemoizer[] effectDescriptorMemoizers;
	}
}