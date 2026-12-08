using System;
using System.Runtime.CompilerServices;

namespace DecorDeath
{
	[SkipSaveFileSerialization]
	internal sealed class DecorDeathNotificationMonitor : KMonoBehaviour, ISim1000ms
	{
		protected override void OnPrefabInit()
		{
			base.OnPrefabInit();
			this.notifier = base.gameObject.AddOrGet<Notifier>();
			this.notifier.AutoClickFocus = false;
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();
			this.RefreshNow();
		}

		protected override void OnCleanUp()
		{
			if (this.notifier != null)
			{
				Notification notification = this.notification;
				if (((notification != null) ? notification.Notifier : null) == this.notifier)
				{
					this.notifier.Remove(this.notification);
				}
			}
			base.OnCleanUp();
		}

		public void Sim1000ms(float dt)
		{
			this.RefreshNow();
		}

		public void RefreshNow()
		{
			if (this.notifier == null || NotificationManager.Instance == null || KScreenManager.Instance == null)
			{
				return;
			}
			if (!DecorDeathNotification.IsAvailable)
			{
				return;
			}
			if (this.notification == null)
			{
				this.notification = DecorDeathNotification.CreateNotification();
			}
			float num;
			if (DecorDeathNotification.TryGetVisibleRemainingTime(out num))
			{
				if (this.notification.Notifier == null)
				{
					this.notifier.Add(this.notification, "");
				}
				return;
			}
			if (this.notification.Notifier == this.notifier)
			{
				this.notifier.Remove(this.notification);
			}
		}

		private Notification notification;

		private Notifier notifier;
	}
}
