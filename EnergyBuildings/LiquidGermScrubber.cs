using System;
using KSerialization;
using UnityEngine;

namespace EnergyBuildings
{
	// Token: 0x02000008 RID: 8
	[SerializationConfig(MemberSerialization.OptIn)]
	public class LiquidGermScrubber : StateMachineComponent<LiquidGermScrubber.StatesInstance>, ISim4000ms
	{
		public void Sim4000ms(float dt)
		{
			this.UpdateMeter();
		}

		private void UpdateMeter()
		{
			PrimaryElement primaryElement = base.GetComponent<Storage>().FindPrimaryElement(GermScrubConverter.filterIn);
			if (primaryElement == null)
			{
				this.oreMeter.SetPositionPercent(0f);
				return;
			}
			this.oreMeter.SetPositionPercent(Mathf.Clamp01(primaryElement.Mass / 400f));
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();
			this.deliveryComponents = base.GetComponents<ManualDeliveryKG>();
			base.smi.StartSM();
			this.oreMeter = new MeterController(base.GetComponent<KBatchedAnimController>(), "target", "ore_meter_anim", Meter.Offset.Infront, Grid.SceneLayer.NoLayer, null);
			this.UpdateMeter();
		}

		[MyCmpGet]
		private Operational operational;

		private ManualDeliveryKG[] deliveryComponents;

		private MeterController oreMeter;

		public class StatesInstance : GameStateMachine<LiquidGermScrubber.States, LiquidGermScrubber.StatesInstance, LiquidGermScrubber, object>.GameInstance
		{
			public StatesInstance(LiquidGermScrubber smi) : base(smi)
			{
			}
		}

		public class States : GameStateMachine<LiquidGermScrubber.States, LiquidGermScrubber.StatesInstance, LiquidGermScrubber>
		{
			public override void InitializeStates(out StateMachine.BaseState default_state)
			{
				default_state = this.off;
				this.off.PlayAnim("off").EventTransition(GameHashes.OperationalChanged, this.on, (LiquidGermScrubber.StatesInstance smi) => smi.master.operational.IsOperational);
				this.on.PlayAnim("on").EventTransition(GameHashes.OperationalChanged, this.off, (LiquidGermScrubber.StatesInstance smi) => !smi.master.operational.IsOperational).DefaultState(this.on.waiting);
				this.on.waiting.EventTransition(GameHashes.OnStorageChange, this.on.working_pre, (LiquidGermScrubber.StatesInstance smi) => smi.master.GetComponent<GermScrubConverter>().CanConvertAtAll());
				this.on.working_pre.PlayAnim("working_pre").OnAnimQueueComplete(this.on.working);
				this.on.working.Enter(delegate(LiquidGermScrubber.StatesInstance smi)
				{
					smi.master.operational.SetActive(true, false);
				}).QueueAnim("working_loop", true, null).EventTransition(GameHashes.OnStorageChange, this.on.working_pst, (LiquidGermScrubber.StatesInstance smi) => !smi.master.GetComponent<GermScrubConverter>().CanConvertAtAll()).Exit(delegate(LiquidGermScrubber.StatesInstance smi)
				{
					smi.master.operational.SetActive(false, false);
				});
				this.on.working_pst.PlayAnim("working_pst").OnAnimQueueComplete(this.on.waiting);
			}

			public GameStateMachine<LiquidGermScrubber.States, LiquidGermScrubber.StatesInstance, LiquidGermScrubber, object>.State off;

			public LiquidGermScrubber.States.OnStates on;

			public class OnStates : GameStateMachine<LiquidGermScrubber.States, LiquidGermScrubber.StatesInstance, LiquidGermScrubber, object>.State
			{
				public GameStateMachine<LiquidGermScrubber.States, LiquidGermScrubber.StatesInstance, LiquidGermScrubber, object>.State waiting;

				public GameStateMachine<LiquidGermScrubber.States, LiquidGermScrubber.StatesInstance, LiquidGermScrubber, object>.State working_pre;

				public GameStateMachine<LiquidGermScrubber.States, LiquidGermScrubber.StatesInstance, LiquidGermScrubber, object>.State working;

				public GameStateMachine<LiquidGermScrubber.States, LiquidGermScrubber.StatesInstance, LiquidGermScrubber, object>.State working_pst;
			}
		}
	}
}
