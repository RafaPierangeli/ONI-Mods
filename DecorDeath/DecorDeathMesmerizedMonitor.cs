using System;
using System.Runtime.CompilerServices;

namespace DecorDeath
{
	// Token: 0x0200000F RID: 15
	public sealed class DecorDeathMesmerizedMonitor : KMonoBehaviour, ISim1000ms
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
			if (this.selectable == null)
			{
				return;
			}
			if (DecorDeathCustomSettings.IsPoorDecorDisabled())
			{
				this.visibleWorldId = -1;
				this.ClearStatus();
				return;
			}
			DecorDeathMesmerized.WorldBuff worldBuff;
			if (!DecorDeathMesmerized.TryGetActiveBuff(base.gameObject, out worldBuff))
			{
				this.visibleWorldId = -1;
				this.ClearStatus();
				return;
			}
			if (this.statusGuid != Guid.Empty && this.visibleWorldId == worldBuff.WorldId)
			{
				return;
			}
			this.visibleWorldId = worldBuff.WorldId;
			DecorDeathMesmerizedStatusData data = new DecorDeathMesmerizedStatusData(worldBuff.WorldId);
			this.statusGuid = ((this.statusGuid == Guid.Empty) ? this.selectable.AddStatusItem(DecorDeathStatusItems.MesmerizedStatusItem, data) : this.selectable.ReplaceStatusItem(this.statusGuid, DecorDeathStatusItems.MesmerizedStatusItem, data));
		}

		private void ClearStatus()
		{
			if (this.selectable == null || this.statusGuid == Guid.Empty)
			{
				return;
			}
			this.statusGuid = this.selectable.RemoveStatusItem(this.statusGuid, false);
		}

		private int visibleWorldId = -1;

		private Guid statusGuid = Guid.Empty;

		[MyCmpGet]
		private KSelectable selectable;
	}
}
