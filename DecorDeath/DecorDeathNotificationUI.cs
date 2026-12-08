using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace DecorDeath
{
	internal sealed class DecorDeathNotificationUI : KMonoBehaviour, ISim200ms
	{
		public void CopyFrom(LargeImpactorNotificationUI original)
		{
			this.healthbar = original.healthbar;
			this.clock = original.clock;
			this.toggle = original.toggle;
			this.hitEffects = original.hitEffects;
			this.cyclesLabelEffects = original.cyclesLabelEffects;
			this.numberOfCyclesLabel = original.numberOfCyclesLabel;
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();
			if (this.toggle != null)
			{
				this.toggle.onValueChanged.RemoveAllListeners();
				this.toggle.gameObject.SetActive(false);
			}
			if (this.hitEffects != null)
			{
				this.hitEffects.enabled = false;
				if (this.hitEffects.heartIcon != null)
				{
					this.hitEffects.heartIcon.gameObject.SetActive(false);
				}
			}
			this.cyclesLabelEffects.InitializeCycleLabelFocusMonitor();
			this.RefreshValues();
		}

		protected override void OnCmpEnable()
		{
			base.OnCmpEnable();
			if (base.isSpawned)
			{
				this.cyclesLabelEffects.InitializeCycleLabelFocusMonitor();
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002538 File Offset: 0x00000738
		protected override void OnCmpDisable()
		{
			base.OnCmpDisable();
			this.cyclesLabelEffects.AbortCycleLabelFocusMonitor();
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000254B File Offset: 0x0000074B
		protected override void OnCleanUp()
		{
			this.cyclesLabelEffects.AbortCycleLabelFocusMonitor();
			base.OnCleanUp();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000255E File Offset: 0x0000075E
		public void Sim200ms(float dt)
		{
			this.RefreshValues();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003EC8 File Offset: 0x000020C8
		private void RefreshValues()
		{
			float num;
			if (!DecorDeathNotification.TryGetVisibleRemainingTime(out num))
			{
				this.healthbar.fillAmount = 0f;
				this.clock.SetLargeImpactorTime(0f);
				this.numberOfCyclesLabel.SetText("0");
				return;
			}
			float num2 = Mathf.Clamp01(num / DecorDeathNotification.GetVisibleDurationSeconds());
			this.healthbar.fillAmount = num2;
			this.clock.SetLargeImpactorTime(num2);
			this.numberOfCyclesLabel.SetText(GameUtil.GetFormattedCycles(num, "F1", false)
            //.Split(' ', StringSplitOptions.None)[0]
            );
		}

		public Image healthbar;

		public LargeImpactorNotificationUI_Clock clock;

		public KToggleSlider toggle;

		public LargeImpactorUINotificationHitEffects hitEffects;

		// Token: 0x0400005D RID: 93
		public LargeImpactorNotificationUI_CycleLabelEffects cyclesLabelEffects;

		// Token: 0x0400005E RID: 94
		public LocText numberOfCyclesLabel;
	}
}
