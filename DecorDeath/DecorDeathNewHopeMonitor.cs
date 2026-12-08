using System;
using System.Runtime.CompilerServices;
using Klei.AI;

namespace DecorDeath
{
	internal sealed class DecorDeathNewHopeMonitor : KMonoBehaviour, ISim1000ms
	{
		protected override void OnSpawn()
		{
			base.OnSpawn();
			this.Sim1000ms(0f);
		}

		protected override void OnCleanUp()
		{
			this.ClearStatus();
			base.OnCleanUp();
		}

		public void Sim1000ms(float dt)
		{
			float num;
			if (this.selectable == null || !DecorDeathCustomSettings.HasGracePeriod() || !DecorDeathTimer.TryGetRemainingTime(out num) || DecorDeathNewHope.HasVanillaNewHope(this.effects))
			{
				this.ClearStatus();
				return;
			}
			if (this.statusGuid != Guid.Empty)
			{
				return;
			}
			this.statusGuid = this.selectable.AddStatusItem(DecorDeathStatusItems.NewHopeStatusItem, this);
		}

		private void ClearStatus()
		{
			if (this.selectable == null || this.statusGuid == Guid.Empty)
			{
				return;
			}
			this.statusGuid = this.selectable.RemoveStatusItem(this.statusGuid, false);
		}

		private Guid statusGuid = Guid.Empty;

		[MyCmpGet]
		private KSelectable selectable;

		[MyCmpGet]
		private Effects effects;
	}
}
