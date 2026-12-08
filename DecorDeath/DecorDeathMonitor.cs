using UnityEngine;

namespace DecorDeath
{

	public sealed class DecorDeathMonitor : GameStateMachine<DecorDeathMonitor, DecorDeathMonitor.Instance, IStateMachineTarget, DecorDeathMonitor.Def>
	{
		internal static float GetDamageForCell(GameObject gameObject, int cell)
		{
			if (DecorDeathCustomSettings.IsPoorDecorDisabled() || DecorDeathMesmerized.IsImmuneToPoorDecor(gameObject) || DecorDeathNewHope.IsImmuneToPoorDecor(gameObject) || DecorDeathDazzledMonitor.IsImmuneToPoorDecor(gameObject) || !Grid.IsValidCell(cell))
			{
				return 0f;
			}
			DecorDeathProfile profile = DecorDeathOptions.CurrentProfile;
			if (!profile.DamageEnabled)
			{
				return 0f;
			}
			float decor = DecorDeathDecor.GetEffectiveDecorAtCell(gameObject, cell, 0f);
			return profile.ComputeDamage(decor);
		}

		public State idle;
		public State transitionToSuffering;
		public State suffering;

		public override void InitializeStates(out BaseState default_state)
		{
			base.serializable = StateMachine.SerializeType.ParamsOnly;
			default_state = this.idle;

			State idle = this.idle;
			State transitionToSuffering = this.transitionToSuffering;
			State suffering = this.suffering;

			idle.Transition(transitionToSuffering, IsTakingDamage, UpdateRate.SIM_200ms);

			transitionToSuffering.Transition(idle, Not(IsTakingDamage), UpdateRate.SIM_200ms);
			transitionToSuffering.Transition(suffering, IsTakingDamageTimed, UpdateRate.SIM_200ms);

			suffering.Transition(idle, CanEscape, UpdateRate.SIM_200ms);
			suffering.ToggleStatusItem(DecorDeathStatusItems.NegativeDecorStatusItem, smi => smi);
			suffering.Update(ApplyDamage, UpdateRate.SIM_1000ms, false);
		}

		private static bool IsTakingDamage(DecorDeathMonitor.Instance smi)
		{
			return smi.IsTakingDamage();
		}

		private static bool IsTakingDamageTimed(DecorDeathMonitor.Instance smi)
		{
			return smi.IsTakingDamage() && smi.timeinstate > 1f;
		}

		private static bool CanEscape(DecorDeathMonitor.Instance smi)
		{
			return !smi.IsTakingDamage() && smi.timeinstate > 1f;
		}
		private static void ApplyDamage(DecorDeathMonitor.Instance smi, float dt)
		{
			smi.ApplyDecorDamage();
		}

		public sealed class Def : StateMachine.BaseDef
		{
		}

		public new sealed class Instance : GameStateMachine<DecorDeathMonitor, DecorDeathMonitor.Instance, IStateMachineTarget, DecorDeathMonitor.Def>.GameInstance
		{
			public Instance(IStateMachineTarget master, DecorDeathMonitor.Def def) : base(master, def)
			{
			}

			public float GetCurrentDecor()
			{
				return DecorDeathDecor.GetEffectiveDecor(base.gameObject);
			}

			public float GetCurrentDamage()
			{
				return DecorDeathMonitor.GetDamageForCell(base.gameObject, Grid.PosToCell(base.gameObject));
			}

			public bool IsTakingDamage()
			{
				return this.GetCurrentDamage() > 0f;
			}

			public void ApplyDecorDamage()
			{
				if (this.health == null || Time.time - this.lastDamageTime <= DecorDeathOptions.CurrentProfile.DamageInterval)
				{
					return;
				}
				float currentDamage = this.GetCurrentDamage();
				if (currentDamage <= 0f)
				{
					return;
				}
				this.lastDamageTime = Time.time;
				this.health.Damage(currentDamage);
			}

			private float lastDamageTime;

			[MyCmpGet]
			private Health health;
		}

	}
}

