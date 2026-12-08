using System;
using System.Collections.Generic;
using Klei.AI;
using PeterHan.PLib.Options;
using STRINGS;
using UnityEngine;

namespace BlowDryer
{

	public class BlowDryer : StateMachineComponent<BlowDryer.SMInstance>

	{
		protected override void OnPrefabInit()
		{
			base.OnPrefabInit();
			base.gameObject.FindOrAddComponent<Workable>();
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();
			base.smi.StartSM();
			DirectionControl component = base.GetComponent<DirectionControl>();
			component.onDirectionChanged = (Action<WorkableReactable.AllowedDirection>)Delegate.Combine(component.onDirectionChanged, new Action<WorkableReactable.AllowedDirection>(this.OnDirectionChanged));
			this.OnDirectionChanged(base.GetComponent<DirectionControl>().allowedDirection);
		}

		protected override void OnCleanUp()
		{
			base.OnCleanUp();
		}

		private void OnDirectionChanged(WorkableReactable.AllowedDirection allowed_direction)
		{
			bool flag = this.reactable == null;
			if (!flag)
			{
				this.reactable.allowedDirection = allowed_direction;
			}
		}

		private WorkableReactable reactable;

		private class DryHandsReactable : WorkableReactable
		{
			public DryHandsReactable(Workable workable, ChoreType chore_type, WorkableReactable.AllowedDirection allowed_direction = WorkableReactable.AllowedDirection.Any) : base(workable, "DryHands", chore_type, allowed_direction)
			{
			}

			public override bool InternalCanBegin(GameObject new_reactor, Navigator.ActiveTransition transition)
			{
				bool flag = base.InternalCanBegin(new_reactor, transition);
				if (flag)
				{
					PrimaryElement component = new_reactor.GetComponent<PrimaryElement>();
					bool flag2 = component != null;
					if (flag2)
					{
						bool flag3 = component.GetComponent<Klei.AI.Effects>().HasEffect("WetFeet") || component.GetComponent<Klei.AI.Effects>().HasEffect("SoakingWet");
						if (flag3)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		public class SMInstance : GameStateMachine<BlowDryer.States, BlowDryer.SMInstance, BlowDryer, object>.GameInstance
		{
			public SMInstance(BlowDryer master) : base(master)
			{
			}

			public bool IsReady()
			{
				return base.GetComponent<EnergyConsumer>().IsPowered;
			}

			public void OnCompleteWork(WorkerBase worker)
			{
			}
		}

		public class States : GameStateMachine<BlowDryer.States, BlowDryer.SMInstance, BlowDryer>
		{
			public override void InitializeStates(out StateMachine.BaseState default_state)
			{
				default_state = this.notready;
				this.root.Update(new Action<BlowDryer.SMInstance, float>(this.UpdateStatusItems), UpdateRate.SIM_33ms, false);
				this.notoperational.PlayAnim("off").TagTransition(GameTags.Operational, this.notready, false);
				this.notready.PlayAnim("off").EventTransition(GameHashes.PowerStatusChanged, this.ready, (BlowDryer.SMInstance smi) => smi.IsReady()).TagTransition(GameTags.Operational, this.notoperational, true);
				this.ready.DefaultState(this.ready.free).ToggleReactable((BlowDryer.SMInstance smi) => smi.master.reactable = new BlowDryer.DryHandsReactable(smi.master.GetComponent<BlowDryer.Work>(), Db.Get().ChoreTypes.WashHands, smi.master.GetComponent<DirectionControl>().allowedDirection)).TagTransition(GameTags.Operational, this.notoperational, true);
				this.ready.free.PlayAnim("on").WorkableStartTransition((BlowDryer.SMInstance smi) => smi.GetComponent<BlowDryer.Work>(), this.ready.occupied);
				this.ready.occupied.PlayAnim("working_pre").QueueAnim("working_loop", true, null).WorkableStopTransition((BlowDryer.SMInstance smi) => smi.GetComponent<BlowDryer.Work>(), this.notready);
			}

			private void UpdateStatusItems(BlowDryer.SMInstance smi, float dt)
			{
				bool flag = !smi.IsReady();
				if (flag)
				{
					smi.master.GetComponent<KSelectable>().AddStatusItem(Db.Get().BuildingStatusItems.NeedPower, this);
				}
				else
				{
					smi.master.GetComponent<KSelectable>().RemoveStatusItem(Db.Get().BuildingStatusItems.NeedPower, false);
				}
			}

			public GameStateMachine<BlowDryer.States, BlowDryer.SMInstance, BlowDryer, object>.State notready;

			public BlowDryer.States.ReadyStates ready;

			public GameStateMachine<BlowDryer.States, BlowDryer.SMInstance, BlowDryer, object>.State notoperational;

			public class ReadyStates : GameStateMachine<BlowDryer.States, BlowDryer.SMInstance, BlowDryer, object>.State
			{
				public GameStateMachine<BlowDryer.States, BlowDryer.SMInstance, BlowDryer, object>.State free;

				public GameStateMachine<BlowDryer.States, BlowDryer.SMInstance, BlowDryer, object>.State occupied;
			}
		}

		public class Work : Workable, IGameObjectEffectDescriptor
		{
			protected override void OnPrefabInit()
			{
				base.OnPrefabInit();
				this.resetProgressOnStop = true;
				BlowDryerMod.options = POptions.ReadSettings<BlowDryerOptions>() ?? new BlowDryerOptions();
				bool wait = BlowDryerMod.options.Wait;
				if (wait)
				{
					base.gameObject.AddComponent<BlowDryerCheckpoint>();
				}
				else
				{
					bool flag = base.gameObject.GetComponent<BlowDryerCheckpoint>();
					if (flag)
					{
						UnityEngine.Object.Destroy(base.gameObject.GetComponent<BlowDryerCheckpoint>());
					}
				}
			}

			protected override void OnStartWork(WorkerBase worker)
			{
				base.OnStartWork(worker);
				this.originalTemp = worker.gameObject.GetComponent<PrimaryElement>().Temperature;
				this.desiredTemp = worker.gameObject.GetComponent<PrimaryElement>().Temperature + 0.1f;
				base.GetComponent<Operational>().SetActive(true, false);
			}

			protected override bool OnWorkTick(WorkerBase worker, float dt)
			{
				base.OnWorkTick(worker, dt);
				bool done = false;
				PrimaryElement component3 = worker.gameObject.GetComponent<PrimaryElement>();
				component3.Temperature += 0.005f;
				bool flag = component3.Temperature >= this.desiredTemp;
				if (flag)
				{
					done = true;
				}
				return done;
			}

			protected override void OnCompleteWork(WorkerBase worker)
			{
				worker.GetComponent<Klei.AI.Effects>().Remove("WetFeet");
				worker.GetComponent<Klei.AI.Effects>().Remove("SoakingWet");
				bool flag = !worker.GetComponent<Klei.AI.Effects>().HasEffect("GreatHair");
				if (flag)
				{
					worker.GetComponent<Klei.AI.Effects>().Add(Effects.CreateGreatHair(), true);
				}
				var sparkle = worker.GetComponent<GreatHairSparkle>();
				if (sparkle != null) sparkle.BeginSparkle();
				base.GetComponent<Operational>().SetActive(false, false);
				base.OnCompleteWork(worker);
			}

			private float desiredTemp;

			private float originalTemp;
		}
	}
}
