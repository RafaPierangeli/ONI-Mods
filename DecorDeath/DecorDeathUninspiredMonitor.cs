using System;
using System.Runtime.CompilerServices;
using Klei.AI;
using UnityEngine;

namespace DecorDeath
{
	public sealed class DecorDeathUninspiredMonitor : KMonoBehaviour, ISim1000ms
	{
		protected override void OnSpawn()
		{
			base.OnSpawn();
			this.currentTier = this.GetTier();
			this.ApplyEffects(this.currentTier);
		}

		protected override void OnCleanUp()
		{
			Effects effects = this.effects;
			if (effects != null)
			{
				effects.Remove(DecorDeathEffects.StressDebuffEffect);
			}
			Effects effects2 = this.effects;
			if (effects2 != null)
			{
				effects2.Remove(DecorDeathEffects.StrongDebuffEffect);
			}
			Effects effects3 = this.effects;
			if (effects3 != null)
			{
				effects3.Remove(DecorDeathEffects.ReducedStrongDebuffEffect);
			}
			Effects effects4 = this.effects;
			if (effects4 != null)
			{
				effects4.Remove(DecorDeathEffects.WeakDebuffEffect);
			}
			Effects effects5 = this.effects;
			if (effects5 != null)
			{
				effects5.Remove(DecorDeathEffects.ReducedWeakDebuffEffect);
			}
			base.OnCleanUp();
		}

		public void Sim1000ms(float dt)
		{
			if (this.effects == null)
			{
				return;
			}
			DecorDeathUninspiredMonitor.DebuffTier tier = this.GetTier();
			if (tier == this.currentTier)
			{
				this.ApplyEffects(tier);
				return;
			}
			this.currentTier = tier;
			this.ApplyEffects(tier);
			this.TriggerThought(tier);
		}

		private DecorDeathUninspiredMonitor.DebuffTier GetTier()
		{
			return DecorDeathUninspiredMonitor.GetTierForCell(base.gameObject, Grid.PosToCell(base.gameObject));
		}

		private static DecorDeathUninspiredMonitor.DebuffTier GetTierForCell(GameObject gameObject, int cell)
		{
			if (DecorDeathCustomSettings.IsPoorDecorDisabled())
			{
				return DecorDeathUninspiredMonitor.DebuffTier.None;
			}
			DecorDeathUninspiredMonitor.DebuffTier result;
			if (Grid.IsValidCell(cell))
			{
				float effectiveDecorAtCell = DecorDeathDecor.GetEffectiveDecorAtCell(gameObject, cell, 0f);
				DecorDeathUninspiredMonitor.DebuffTier debuffTier;
				if (effectiveDecorAtCell >= -100f)
				{
					if (effectiveDecorAtCell >= 0f)
					{
						debuffTier = DecorDeathUninspiredMonitor.DebuffTier.None;
					}
					else
					{
						debuffTier = DecorDeathUninspiredMonitor.DebuffTier.Weak;
					}
				}
				else
				{
					debuffTier = DecorDeathUninspiredMonitor.DebuffTier.Strong;
				}
				result = debuffTier;
			}
			else
			{
				result = DecorDeathUninspiredMonitor.DebuffTier.None;
			}
			return result;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000047D4 File Offset: 0x000029D4
		private void ApplyEffects(DecorDeathUninspiredMonitor.DebuffTier tier)
		{
			if (this.effects == null)
			{
				return;
			}
			if (DecorDeathCustomSettings.IsPoorDecorDisabled())
			{
				this.effects.Remove(DecorDeathEffects.StressDebuffEffect);
				this.effects.Remove(DecorDeathEffects.StrongDebuffEffect);
				this.effects.Remove(DecorDeathEffects.ReducedStrongDebuffEffect);
				this.effects.Remove(DecorDeathEffects.WeakDebuffEffect);
				this.effects.Remove(DecorDeathEffects.ReducedWeakDebuffEffect);
				return;
			}
			if (DecorDeathMesmerized.IsImmuneToPoorDecor(base.gameObject) || DecorDeathNewHope.IsImmuneToPoorDecor(base.gameObject) || DecorDeathDazzledMonitor.IsImmuneToPoorDecor(base.gameObject))
			{
				this.effects.Remove(DecorDeathEffects.StressDebuffEffect);
				this.effects.Remove(DecorDeathEffects.StrongDebuffEffect);
				this.effects.Remove(DecorDeathEffects.ReducedStrongDebuffEffect);
				this.effects.Remove(DecorDeathEffects.WeakDebuffEffect);
				this.effects.Remove(DecorDeathEffects.ReducedWeakDebuffEffect);
				return;
			}
			if (tier != DecorDeathUninspiredMonitor.DebuffTier.None && DecorDeathDecor.GetEffectiveDecor(base.gameObject) < -100f)
			{
				this.effects.Add(DecorDeathEffects.StressDebuffEffect, false);
			}
			else
			{
				this.effects.Remove(DecorDeathEffects.StressDebuffEffect);
			}
			if (tier == DecorDeathUninspiredMonitor.DebuffTier.Weak)
			{
				this.effects.Remove(DecorDeathEffects.StrongDebuffEffect);
				this.effects.Remove(DecorDeathEffects.ReducedStrongDebuffEffect);
				this.effects.Add(DecorDeathEffects.GetWeakDebuffEffect(base.gameObject), false);
				return;
			}
			if (tier == DecorDeathUninspiredMonitor.DebuffTier.Strong)
			{
				this.effects.Remove(DecorDeathEffects.WeakDebuffEffect);
				this.effects.Remove(DecorDeathEffects.ReducedWeakDebuffEffect);
				this.effects.Add(DecorDeathEffects.GetStrongDebuffEffect(base.gameObject), false);
				return;
			}
			this.effects.Remove(DecorDeathEffects.StrongDebuffEffect);
			this.effects.Remove(DecorDeathEffects.ReducedStrongDebuffEffect);
			this.effects.Remove(DecorDeathEffects.WeakDebuffEffect);
			this.effects.Remove(DecorDeathEffects.ReducedWeakDebuffEffect);
		}

		private void TriggerThought(DecorDeathUninspiredMonitor.DebuffTier tier)
		{
			if (tier == DecorDeathUninspiredMonitor.DebuffTier.None)
			{
				return;
			}
			ThoughtGraph.Instance smi = base.gameObject.GetSMI<ThoughtGraph.Instance>();
			if (smi == null)
			{
				return;
			}
			smi.AddThought(Db.Get().Thoughts.PoorDecor);
		}

		private DecorDeathUninspiredMonitor.DebuffTier currentTier;

		[MyCmpGet]
		private Effects effects;

		private enum DebuffTier
		{
			None,
			Weak,
			Strong
		}
	}
}
