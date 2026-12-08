using System;
using System.Collections.Generic;
using Klei.AI;
using KSerialization;
using PeterHan.PLib.Options;
using STRINGS;
using UnityEngine;

namespace EnergyBuildings
{
	[SerializationConfig(MemberSerialization.OptIn)]
	public class GermScrubConverter : StateMachineComponent<GermScrubConverter.StatesInstance>
	{
		public void SetStorage(Storage storage)
		{
			this.storage = storage;
		}

		public bool CanConvertAtAll()
		{
			float num = 0f;
			float num2 = 0f;
			foreach (GameObject gameObject in this.storage.items)
			{
				PrimaryElement component = gameObject.GetComponent<PrimaryElement>();
				if (component.ElementID == SimHashes.BleachStone)
				{
					num += component.Mass;
				}
				else if (component.Element.IsLiquid)
				{
					num2 += component.Mass;
				}
			}
			return num > 0.1f && num2 > 0.1f && Conduit.GetFlowManager(ConduitType.Liquid).HasConduit(this.outCell);
		}

		private float GetSpeedMultiplier()
		{
			return this.machinerySpeedAttribute.GetTotalValue();
		}

		private void ConvertMass()
		{
			float num = 0f;
			List<GameObject> items = this.storage.items;
			foreach (GameObject gameObject in items)
			{
				PrimaryElement component = gameObject.GetComponent<PrimaryElement>();
				if (component.ElementID == SimHashes.BleachStone)
				{
					num += component.Mass;
				}
			}
			if (num <= 0f)
			{
				return;
			}
			float num2 = Mathf.Min((float)SingletonOptions<EnergyBuildingsOptions>.Instance.GermsPerKg * SingletonOptions<EnergyBuildingsOptions>.Instance.MaxKgPerSec, (float)((int)(num * (float)SingletonOptions<EnergyBuildingsOptions>.Instance.GermsPerKg)));
			float num3 = 0f;
			ConduitFlow flowManager = Conduit.GetFlowManager(ConduitType.Liquid);
			if (!flowManager.HasConduit(this.inCell) || !flowManager.HasConduit(this.outCell))
			{
				return;
			}
			foreach (GameObject gameObject2 in items)
			{
				PrimaryElement component = gameObject2.GetComponent<PrimaryElement>();
				if (component.Element.IsLiquid)
				{
					float num4 = Mathf.Min(10f, component.Mass);
					float num5 = (float)component.DiseaseCount / component.Mass * num4;
					if (component.DiseaseIdx == 255)
					{
						num5 = 0f;
					}
					if (num5 > num2)
					{
						num4 = num4 * num2 / num5;
						num5 = num2;
					}
					float num6 = flowManager.AddElement(this.outCell, component.ElementID, num4, component.Temperature, byte.MaxValue, 0);
					if (num6 < num4)
					{
						num5 = num5 * num6 / num4;
						num4 = num6;
					}
					component.Mass -= num4;
					component.ModifyDiseaseCount(-(int)num5, "");
					num3 = num5;
					Game.Instance.accumulators.Accumulate(this.fluidProcessedLastTick, num4);
					if (num4 > 0f)
					{
						break;
					}
				}
			}
			if (num3 > 0f)
			{
				float amount = num3 / (float)SingletonOptions<EnergyBuildingsOptions>.Instance.GermsPerKg;
				this.storage.ConsumeIgnoringDisease(ElementLoader.FindElementByHash(GermScrubConverter.filterIn).tag, amount);
				Game.Instance.accumulators.Accumulate(this.filterConsumedLastTick, amount);
			}
			this.storage.Trigger(-1697596308, base.gameObject);
		}

		protected override void OnPrefabInit()
		{
			base.OnPrefabInit();
			this.machinerySpeedAttribute = base.gameObject.GetAttributes().Add(Db.Get().Attributes.MachinerySpeed);
			if (GermScrubConverter.GermScrubConverterInput == null)
			{
				Tag inElem = ElementLoader.FindElementByHash(GermScrubConverter.filterIn).tag;
				GermScrubConverter.GermScrubConverterInput = new StatusItem("ElementConverterInput", "BUILDING", string.Empty, StatusItem.IconType.Info, NotificationType.Neutral, true, OverlayModes.None.ID, true, 129022).SetResolveStringCallback(delegate(string str, object data)
				{
					str = str.Replace("{ElementTypes}", inElem.ProperName());
					str = str.Replace("{FlowRate}", GameUtil.GetFormattedByTag(inElem, Game.Instance.accumulators.GetAverageRate((HandleVector<int>.Handle)data), GameUtil.TimeSlice.PerSecond));
					return str;
				});
			}
			if (GermScrubConverter.GermScrubConverterMisc == null)
			{
				GermScrubConverter.GermScrubConverterMisc = new StatusItem("PumpingLiquidOrGas", "BUILDING", string.Empty, StatusItem.IconType.Info, NotificationType.Neutral, true, OverlayModes.None.ID, true, 129022).SetResolveStringCallback(delegate(string str, object data)
				{
					str = str.Replace("{FlowRate}", GameUtil.GetFormattedByTag(GameTags.Liquid, Game.Instance.accumulators.GetAverageRate((HandleVector<int>.Handle)data), GameUtil.TimeSlice.PerSecond));
					return str;
				});
			}
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();
			Building component = base.GetComponent<Building>();
			this.inCell = component.GetUtilityInputCell();
			this.outCell = component.GetUtilityOutputCell();
			this.filterConsumedLastTick = Game.Instance.accumulators.Add("ElementsConsumed", this);
			this.fluidProcessedLastTick = Game.Instance.accumulators.Add("OutputElements", this);
			base.smi.StartSM();
		}

		protected override void OnCleanUp()
		{
			base.OnCleanUp();
			Game.Instance.accumulators.Remove(this.filterConsumedLastTick);
			Game.Instance.accumulators.Remove(this.fluidProcessedLastTick);
		}

		public List<Descriptor> GetDescriptors(BuildingDef def)
		{
			List<Descriptor> list = new List<Descriptor>();
			string arg = ElementLoader.FindElementByHash(GermScrubConverter.filterIn).tag.ProperName();
			string text = string.Format(UI.BUILDINGEFFECTS.ELEMENTCONSUMED, arg, GameUtil.GetFormattedMass(0.25f, GameUtil.TimeSlice.PerSecond, GameUtil.MetricMassFormat.UseThreshold, true, "{0:0.##}"));
			list.Add(new Descriptor(text, text, Descriptor.DescriptorType.Requirement, false));
			list.Add(new Descriptor("All Diseases: -2500/s", "All Diseases: -2500/s", Descriptor.DescriptorType.Effect, false));
			return list;
		}

		public static SimHashes filterIn = SimHashes.BleachStone;

		[MyCmpGet]
		private Operational operational;

		[MyCmpReq]
		private Storage storage;

		public bool showDescriptors = true;

		public Action<float> onConvertMass;

		private AttributeInstance machinerySpeedAttribute;

		private const float BASE_INTERVAL = 1f;

		protected static StatusItem GermScrubConverterInput;

		protected static StatusItem GermScrubConverterOutput;

		protected static StatusItem GermScrubConverterMisc;

		[SerializeField]
		private HandleVector<int>.Handle filterConsumedLastTick;

		// Token: 0x04000013 RID: 19
		[SerializeField]
		private HandleVector<int>.Handle fluidProcessedLastTick;

		private int inCell;

		private int outCell;

		public class StatesInstance : GameStateMachine<GermScrubConverter.States, GermScrubConverter.StatesInstance, GermScrubConverter, object>.GameInstance
		{
			public StatesInstance(GermScrubConverter smi) : base(smi)
			{
			}

			public void AddStatusItems()
			{
				this.statusItemEntries.Add(base.master.GetComponent<KSelectable>().AddStatusItem(GermScrubConverter.GermScrubConverterInput, base.master.filterConsumedLastTick));
				this.statusItemEntries.Add(base.master.GetComponent<KSelectable>().AddStatusItem(GermScrubConverter.GermScrubConverterMisc, base.master.fluidProcessedLastTick));
			}

			public void RemoveStatusItems()
			{
				foreach (Guid guid in this.statusItemEntries)
				{
					base.master.GetComponent<KSelectable>().RemoveStatusItem(guid, false);
				}
				this.statusItemEntries.Clear();
			}

			// Token: 0x0400016D RID: 365
			private List<Guid> statusItemEntries = new List<Guid>();
		}

		// Token: 0x0200004F RID: 79
		public class States : GameStateMachine<GermScrubConverter.States, GermScrubConverter.StatesInstance, GermScrubConverter>
		{
			// Token: 0x0600035B RID: 859 RVA: 0x0000FC18 File Offset: 0x0000DE18
			public override void InitializeStates(out StateMachine.BaseState default_state)
			{
				default_state = this.disabled;
				this.disabled.EventTransition(GameHashes.ActiveChanged, this.converting, (GermScrubConverter.StatesInstance smi) => smi.master.operational == null || smi.master.operational.IsActive);
				this.converting.Enter("AddStatusItems", delegate(GermScrubConverter.StatesInstance smi)
				{
					smi.AddStatusItems();
				}).Exit("RemoveStatusItems", delegate(GermScrubConverter.StatesInstance smi)
				{
					smi.RemoveStatusItems();
				}).EventTransition(GameHashes.ActiveChanged, this.disabled, (GermScrubConverter.StatesInstance smi) => smi.master.operational != null && !smi.master.operational.IsActive).Update("ConvertMass", delegate(GermScrubConverter.StatesInstance smi, float dt)
				{
					smi.master.ConvertMass();
				}, UpdateRate.SIM_1000ms, true);
			}

			// Token: 0x0400016E RID: 366
			public GameStateMachine<GermScrubConverter.States, GermScrubConverter.StatesInstance, GermScrubConverter, object>.State disabled;

			// Token: 0x0400016F RID: 367
			public GameStateMachine<GermScrubConverter.States, GermScrubConverter.StatesInstance, GermScrubConverter, object>.State converting;
		}
	}
}
