using System;
using System.Runtime.CompilerServices;
using KSerialization;
using UnityEngine;

namespace DecorDeath
{
	[SerializationConfig(MemberSerialization.OptIn)]
	public sealed class DecorDeathDazzledMonitor : KMonoBehaviour, ISaveLoadable, ISim1000ms
	{
		public float BufferedSeconds
		{
			get
			{
				return this.bufferedSeconds;
			}
		}

		public float CurrentDecor
		{
			get
			{
				return DecorDeathDecor.GetEffectiveDecor(base.gameObject);
			}
		}

		public bool HasProtection
		{
			get
			{
				return this.bufferedSeconds > 0f;
			}
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();
			this.Sim1000ms(0f);
		}

		protected override void OnCleanUp()
		{
			this.ClearStatusItem();
			base.OnCleanUp();
		}

		public void Sim1000ms(float dt)
		{
			if (DecorDeathCustomSettings.IsPoorDecorDisabled())
			{
				this.bufferedSeconds = 0f;
				this.ClearStatusItem();
				return;
			}
			float currentDecor = this.CurrentDecor;
			float accumulationCap = DecorDeathDazzledMonitor.GetAccumulationCap(currentDecor);
			if (accumulationCap > 0f && this.bufferedSeconds < accumulationCap)
			{
				this.bufferedSeconds = Math.Min(this.bufferedSeconds + dt, accumulationCap);
			}
			else if (currentDecor < 0f && this.bufferedSeconds > 0f)
			{
				this.bufferedSeconds = Math.Max(this.bufferedSeconds - dt, 0f);
			}
			this.UpdateStatusItem();
		}

		public string GetRateDescription()
		{
			float currentDecor = this.CurrentDecor;
			float accumulationCap = DecorDeathDazzledMonitor.GetAccumulationCap(currentDecor);
			float num = currentDecor;
			float num2 = accumulationCap;
			float num3 = this.bufferedSeconds;
			string result;
			if (num2 > 0f && this.bufferedSeconds < accumulationCap)
			{
				result = "building";
			}
			else
			{
				if (num >= 30f)
				{
					if (num3 > 0f)
					{
						return "maintaining";
					}
				}
				else if (num3 > 0f)
				{
					return "decreasing";
				}
				result = "not affecting";
			}
			return result;
		}

		public static bool IsImmuneToPoorDecor(GameObject gameObject)
		{
			if (!DecorDeathCustomSettings.IsPoorDecorDisabled())
			{
				DecorDeathDazzledMonitor component = gameObject.GetComponent<DecorDeathDazzledMonitor>();
				return ((component != null) ? new bool?(component.HasProtection) : null) ?? false;
			}
			return false;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002D88 File Offset: 0x00000F88
		private static float GetAccumulationCap(float decor)
		{
			float result;
			if (decor < 100f)
			{
				if (decor < 60f)
				{
					if (decor < 40f)
					{
						if (decor < 10f)
						{
							result = 0f;
						}
						else
						{
							result = 9f;
						}
					}
					else
					{
						result = 12f;
					}
				}
				else
				{
					result = 15f;
				}
			}
			else
			{
				result = 25f;
			}
			return result;
		}

		private void UpdateStatusItem()
		{
			if (this.selectable == null)
			{
				return;
			}
			if (!this.HasProtection)
			{
				this.ClearStatusItem();
				return;
			}
			if (this.statusGuid != Guid.Empty)
			{
				return;
			}
			this.statusGuid = this.selectable.AddStatusItem(DecorDeathStatusItems.DazzledStatusItem, this);
		}

		private void ClearStatusItem()
		{
			if (this.selectable == null || this.statusGuid == Guid.Empty)
			{
				return;
			}
			this.statusGuid = this.selectable.RemoveStatusItem(this.statusGuid, false);
		}

		[Serialize]
		private float bufferedSeconds;

		private Guid statusGuid = Guid.Empty;

		[MyCmpGet]
		private KSelectable selectable;
	}
}
