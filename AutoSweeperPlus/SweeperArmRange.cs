// using System;
// using HarmonyLib;
// using KSerialization;
// using UnityEngine;

// namespace AutoSweeperPlus
// {
// 	public class SweeperArmRange : KMonoBehaviour, IIntSliderControl
// 	{
// 		// vanilla: 120 W a alcance 4
// 		private const float VANILLA_WATTS = 120f;
// 		private const int VANILLA_RANGE = 4;

// 		private static AccessTools.FieldRef<EnergyConsumer, float> baseWattsRef;
// 		private static AccessTools.FieldRef<EnergyConsumer, float> wattsRef;
// 		private static bool warnedPower;

// 		[Serialize]
// 		public int range;

// 		[MyCmpReq]
// 		public SolidTransferArm solidTransferArm;

// 		[MyCmpReq]
// 		public RangeVisualizer rangeVisualizer;

// 		protected override void OnPrefabInit()
// 		{
// 			base.OnPrefabInit();
// 			base.Subscribe(-905833192, new Action<object>(this.OnCopySettings));
// 		}

// 		protected override void OnSpawn()
// 		{
// 			base.OnSpawn();

// 			if (this.range < 1)
// 			{
// 				int fallback = AutoSweeperPlusMod.Options.DefaultRange;
// 				this.range = fallback >= 1 ? fallback : VANILLA_RANGE;
// 			}

// 			this.UpdateRange();
// 		}

// 		private void OnCopySettings(object data)
// 		{
// 			GameObject go = data as GameObject;
// 			if (go == null)
// 				return;

// 			SweeperArmRange other = go.GetComponent<SweeperArmRange>();
// 			if (other == null)
// 				return;

// 			this.range = other.range;
// 			this.UpdateRange();
// 		}

// 		private void UpdateRange()
// 		{
// 			this.range = Mathf.Clamp(this.range, 1, 10);

// 			this.solidTransferArm.pickupRange = this.range;

// 			try
// 			{
// 				ChoreConsumer consumer = Traverse.Create(this.solidTransferArm)
// 					.Field<ChoreConsumer>("choreConsumer").Value;
// 				if (consumer != null)
// 					consumer.SetReach(this.range);
// 			}
// 			catch
// 			{
// 				// campo ausente nesta versao: o pickupRange ja cobre a colheita
// 			}

// 			this.rangeVisualizer.RangeMin.x = -this.range;
// 			this.rangeVisualizer.RangeMin.y = -this.range;
// 			this.rangeVisualizer.RangeMax.x = this.range;
// 			this.rangeVisualizer.RangeMax.y = this.range;

// 			this.ApplyPower(this.range);
// 		}

// 		internal static float WattsForRange(int range)
// 		{
// 			return VANILLA_WATTS * Mathf.Max(1, range) / VANILLA_RANGE;
// 		}

// 		private void ApplyPower(int newRange)
// 		{
// 			EnergyConsumer consumer = this.GetComponent<EnergyConsumer>();
// 			if (consumer == null)
// 				return;

// 			EnsureRefs();

// 			float watts = WattsForRange(newRange);
// 			bool applied = false;

// 			try
// 			{
// 				if (baseWattsRef != null)
// 				{
// 					baseWattsRef(consumer) = watts;
// 					applied = true;
// 				}
// 				if (wattsRef != null)
// 				{
// 					wattsRef(consumer) = watts;
// 					applied = true;
// 				}
// 			}
// 			catch (Exception e)
// 			{
// 				if (!warnedPower)
// 				{
// 					warnedPower = true;
// 					AutoSweeperPlusMod.Warn("Falha ao ajustar consumo: " + e.Message);
// 				}
// 			}

// 			if (!applied && !warnedPower)
// 			{
// 				warnedPower = true;
// 				AutoSweeperPlusMod.Warn(
// 					"EnergyConsumer sem campos conhecidos; consumo fica em 120 W.");
// 			}
// 		}

// 		private static void EnsureRefs()
// 		{
// 			if (baseWattsRef != null || wattsRef != null)
// 				return;

// 			try
// 			{
// 				baseWattsRef = AccessTools.FieldRefAccess<EnergyConsumer, float>(
// 					"<BaseWattageRating>k__BackingField");
// 			}
// 			catch
// 			{
// 				baseWattsRef = null;
// 			}

// 			try
// 			{
// 				wattsRef = AccessTools.FieldRefAccess<EnergyConsumer, float>(
// 					"<WattageRating>k__BackingField");
// 			}
// 			catch
// 			{
// 				wattsRef = null;
// 			}
// 		}

// 		// ---------- slider ----------

// 		public int SliderDecimalPlaces(int index) => 0;
// 		public float GetSliderMin(int index) => 1f;
// 		public float GetSliderMax(int index) => 10f;
// 		public float GetSliderValue(int index) => this.range;
// 		public string SliderUnits => "";
// 		public string SliderTitleKey => "STRINGS.UI.UISIDESCREENS.SWEEPERRANGE.TITLE";
// 		public string GetSliderTooltipKey(int index) =>
// 			"STRINGS.UI.UISIDESCREENS.SWEEPERRANGE.SLIDERTOOLTIP";
// 		public string GetSliderTooltip(int index) => Strings.Get(this.GetSliderTooltipKey(index));

// 		public void SetSliderValue(float percent, int index)
// 		{
// 			int newRange = Convert.ToInt32(percent);
// 			if (newRange == this.range)
// 				return;

// 			this.range = newRange;
// 			this.UpdateRange();
// 		}
// 	}
// }

//v2 - works
// using System;
// using KSerialization;
// using UnityEngine;
// using HarmonyLib;

// namespace AutoSweeperPlus
// {
// 	public class SweeperArmRange : KMonoBehaviour, IIntSliderControl
// 	{
// 		// vanilla: 120 W em alcance 4
// 		private const float VANILLA_WATTS = 120f;
// 		private const int VANILLA_RANGE = 4;
// 		private const int MAX_RANGE = 10;

// 		[Serialize]
// 		public int range;

// 		[MyCmpReq]
// 		public SolidTransferArm solidTransferArm;

// 		[MyCmpReq]
// 		public RangeVisualizer rangeVisualizer;

// 		[MyCmpGet]
// 		public EnergyConsumer energyConsumer;

// 		protected override void OnSpawn()
// 		{
// 			base.OnSpawn();

// 			if (this.range < 1)
// 			{
// 				int fallback = AutoSweeperPlusMod.Options.DefaultRange;
// 				this.range = fallback >= 1 ? fallback : VANILLA_RANGE;
// 			}

// 			this.UpdateRange();
// 		}

// 		private void OnCopySettings(object data)
// 		{
// 			GameObject go = data as GameObject;
// 			if (go == null)
// 				return;

// 			SweeperArmRange other = go.GetComponent<SweeperArmRange>();
// 			if (other == null)
// 				return;

// 			this.range = other.range;
// 			this.UpdateRange();
// 		}

// 		internal static float WattsForRange(int range)
// 		{
// 			return VANILLA_WATTS * Mathf.Max(1, range) / VANILLA_RANGE;
// 		}

// 		private void UpdateRange()
// 		{
// 			this.range = Mathf.Clamp(this.range, 1, MAX_RANGE);

// 			this.solidTransferArm.pickupRange = this.range;

// 			try
// 			{
// 				ChoreConsumer consumer = Traverse.Create(this.solidTransferArm)
// 					.Field<ChoreConsumer>("choreConsumer").Value;
// 				if (consumer != null)
// 					consumer.SetReach(this.range);
// 			}
// 			catch
// 			{
// 				// campo ausente nesta versao: pickupRange ja cobre a colheita
// 			}

// 			this.rangeVisualizer.RangeMin.x = -this.range;
// 			this.rangeVisualizer.RangeMin.y = -this.range;
// 			this.rangeVisualizer.RangeMax.x = this.range;
// 			this.rangeVisualizer.RangeMax.y = this.range;

// 			if (this.energyConsumer != null)
// 				this.energyConsumer.BaseWattageRating = WattsForRange(this.range);
// 		}

// 		// ---------- slider ----------

// 		public int SliderDecimalPlaces(int index) => 0;
// 		public float GetSliderMin(int index) => 1f;
// 		public float GetSliderMax(int index) => MAX_RANGE;
// 		public float GetSliderValue(int index) => this.range;
// 		public string SliderUnits => "";
// 		public string SliderTitleKey => "STRINGS.UI.UISIDESCREENS.SWEEPERRANGE.TITLE";

// 		public string GetSliderTooltipKey(int index) =>
// 			"STRINGS.UI.UISIDESCREENS.SWEEPERRANGE.SLIDERTOOLTIP";

// 		public string GetSliderTooltip(int index)
// 		{
// 			return string.Format(
// 				Strings.Get(this.GetSliderTooltipKey(index)),
// 				Mathf.RoundToInt(WattsForRange(this.range)));
// 		}

// 		public void SetSliderValue(float percent, int index)
// 		{
// 			int newRange = Convert.ToInt32(percent);
// 			if (newRange == this.range)
// 				return;

// 			this.range = newRange;
// 			this.UpdateRange();

// 			if (Game.Instance != null)
// 				Game.Instance.userMenu.Refresh(base.gameObject);
// 		}
// 	}
// }

//v3 - in testes

using System;
using KSerialization;
using UnityEngine;
using HarmonyLib;

namespace AutoSweeperPlus
{
	public class SweeperArmRange : KMonoBehaviour, IMultiSliderControl
	{
		internal const float VANILLA_WATTS = 120f;
		internal const int VANILLA_SPAN = 4;
		internal const int MAX_SPAN = 10;
		internal const int MIN_SPAN = 1;
		private const float MIN_WATTS = 30f;

		/// <summary>Energia proporcional a area varrida (largura x altura).</summary>
		internal static float WattsFor(int width, int height)
		{
			float area = Mathf.Max(1, width) * Mathf.Max(1, height);
			float vanillaArea = VANILLA_SPAN * VANILLA_SPAN;
			return Mathf.Max(MIN_WATTS, VANILLA_WATTS * area / vanillaArea);
		}

		[Serialize]
		public int rangeWidth;

		[Serialize]
		public int rangeHeight;

		[MyCmpReq]
		public SolidTransferArm solidTransferArm;

		[MyCmpReq]
		public RangeVisualizer rangeVisualizer;

		[MyCmpGet]
		public EnergyConsumer energyConsumer;

		private ISliderControl[] sliderControlsCache;
		private int copySettingsHandle = -1;

		private static readonly Action<object, object> OnCopySettingsDelegate =
			delegate(object component, object data)
			{
				((SweeperArmRange)component).OnCopySettings(data);
			};

		// ---------- IMultiSliderControl ----------

		public string SidescreenTitleKey =>
			"STRINGS.UI.UISIDESCREENS.SWEEPERRANGE.SIDESCREEN_TITLE";

		public bool SidescreenEnabled()
		{
			return true;
		}

		public ISliderControl[] sliderControls
		{
			get
			{
				if (this.sliderControlsCache == null)
				{
					this.sliderControlsCache = new ISliderControl[]
					{
						new WidthSlider(this),
						new HeightSlider(this)
					};
				}
				return this.sliderControlsCache;
			}
		}

		// ---------- ciclo de vida ----------

		protected override void OnSpawn()
		{
			base.OnSpawn();

			this.copySettingsHandle = base.Subscribe(-905833192, OnCopySettingsDelegate, this);

			if (this.rangeWidth < MIN_SPAN || this.rangeHeight < MIN_SPAN)
			{
				int fallback = Mathf.Clamp(
					AutoSweeperPlusMod.Options.DefaultRange, MIN_SPAN, MAX_SPAN);

				if (this.rangeWidth < MIN_SPAN)
					this.rangeWidth = fallback;
				if (this.rangeHeight < MIN_SPAN)
					this.rangeHeight = fallback;
			}

			this.ApplyRange();
		}

		protected override void OnCleanUp()
		{
			if (this.copySettingsHandle != -1)
				base.Unsubscribe(ref this.copySettingsHandle);

			base.OnCleanUp();
		}

		private void OnCopySettings(object data)
		{
			GameObject go = data as GameObject;
			if (go == null)
				return;

			SweeperArmRange other = go.GetComponent<SweeperArmRange>();
			if (other == null)
				return;

			this.rangeWidth = other.rangeWidth;
			this.rangeHeight = other.rangeHeight;
			this.ApplyRange();
		}

		internal void SetWidth(int value)
		{
			this.rangeWidth = Mathf.Clamp(value, MIN_SPAN, MAX_SPAN);
			this.ApplyRange();
		}

		internal void SetHeight(int value)
		{
			this.rangeHeight = Mathf.Clamp(value, MIN_SPAN, MAX_SPAN);
			this.ApplyRange();
		}

		internal void ApplyRange()
		{
			this.rangeWidth = Mathf.Clamp(this.rangeWidth, MIN_SPAN, MAX_SPAN);
			this.rangeHeight = Mathf.Clamp(this.rangeHeight, MIN_SPAN, MAX_SPAN);

			// O vanilla so conhece um quadrado (reachableCells do SolidTransferArm).
			// Usamos o maior lado para nao bloquear o que a caixa assimetrica permite.
			int span = Mathf.Max(this.rangeWidth, this.rangeHeight);
			this.solidTransferArm.pickupRange = span;

			try
			{
				ChoreConsumer consumer = Traverse.Create(this.solidTransferArm)
					.Field<ChoreConsumer>("choreConsumer").Value;
				if (consumer != null)
					consumer.SetReach(span);
			}
			catch
			{
				// campo ausente nesta versao: pickupRange ja cobre a colheita
			}

			this.rangeVisualizer.RangeMin.x = -this.rangeWidth;
			this.rangeVisualizer.RangeMax.x = this.rangeWidth;
			this.rangeVisualizer.RangeMin.y = -this.rangeHeight;
			this.rangeVisualizer.RangeMax.y = this.rangeHeight;

			if (this.energyConsumer != null)
				this.energyConsumer.BaseWattageRating =
					WattsFor(this.rangeWidth, this.rangeHeight);
		}

		// ---------- sliders ----------

		private sealed class WidthSlider : ISliderControl
		{
			private readonly SweeperArmRange owner;

			internal WidthSlider(SweeperArmRange owner)
			{
				this.owner = owner;
			}

			public string SliderTitleKey =>
				"STRINGS.UI.UISIDESCREENS.SWEEPERRANGE.WIDTH_TITLE";

			public string SliderUnits =>
				Strings.Get("STRINGS.UI.UISIDESCREENS.SWEEPERRANGE.UNITS");

			public int SliderDecimalPlaces(int index) => 0;
			public float GetSliderMin(int index) => MIN_SPAN;
			public float GetSliderMax(int index) => MAX_SPAN;
			public float GetSliderValue(int index) => this.owner.rangeWidth;

			public void SetSliderValue(float percent, int index)
			{
				int newWidth = Mathf.RoundToInt(percent);
				if (newWidth == this.owner.rangeWidth)
					return;
				this.owner.SetWidth(newWidth);
			}

			public string GetSliderTooltipKey(int index) =>
				"STRINGS.UI.UISIDESCREENS.SWEEPERRANGE.WIDTH_TOOLTIP";

			public string GetSliderTooltip(int index)
			{
				return string.Format(
					Strings.Get(this.GetSliderTooltipKey(index)),
					this.owner.rangeWidth,
					this.owner.rangeHeight,
					Mathf.RoundToInt(WattsFor(this.owner.rangeWidth, this.owner.rangeHeight)));
			}
		}

		private sealed class HeightSlider : ISliderControl
		{
			private readonly SweeperArmRange owner;

			internal HeightSlider(SweeperArmRange owner)
			{
				this.owner = owner;
			}

			public string SliderTitleKey =>
				"STRINGS.UI.UISIDESCREENS.SWEEPERRANGE.HEIGHT_TITLE";

			public string SliderUnits =>
				Strings.Get("STRINGS.UI.UISIDESCREENS.SWEEPERRANGE.UNITS");

			public int SliderDecimalPlaces(int index) => 0;
			public float GetSliderMin(int index) => MIN_SPAN;
			public float GetSliderMax(int index) => MAX_SPAN;
			public float GetSliderValue(int index) => this.owner.rangeHeight;

			public void SetSliderValue(float percent, int index)
			{
				int newHeight = Mathf.RoundToInt(percent);
				if (newHeight == this.owner.rangeHeight)
					return;
				this.owner.SetHeight(newHeight);
			}

			public string GetSliderTooltipKey(int index) =>
				"STRINGS.UI.UISIDESCREENS.SWEEPERRANGE.HEIGHT_TOOLTIP";

			public string GetSliderTooltip(int index)
			{
				return string.Format(
					Strings.Get(this.GetSliderTooltipKey(index)),
					this.owner.rangeWidth,
					this.owner.rangeHeight,
					Mathf.RoundToInt(WattsFor(this.owner.rangeWidth, this.owner.rangeHeight)));
			}
		}
	}
}