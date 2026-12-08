using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using STRINGS;

namespace DecorDeath
{

	internal static class DecorDeathStatusItems
	{

		public static StatusItem NegativeDecorStatusItem { get; private set; } = null;

		public static StatusItem MesmerizedStatusItem { get; private set; } = null;

		public static StatusItem NewHopeStatusItem { get; private set; } = null;

		public static StatusItem DazzledStatusItem { get; private set; } = null;

		public static void Initialize()
		{
			if (DecorDeathStatusItems.NegativeDecorStatusItem != null && DecorDeathStatusItems.MesmerizedStatusItem != null && DecorDeathStatusItems.NewHopeStatusItem != null && DecorDeathStatusItems.DazzledStatusItem != null)
			{
				return;
			}
			DecorDeathStatusItems.InitializeNegativeDecorStatusItem();
			DecorDeathStatusItems.InitializeMesmerizedStatusItem();
			DecorDeathStatusItems.InitializeNewHopeStatusItem();
			DecorDeathStatusItems.InitializeDazzledStatusItem();
		}

		private static void InitializeNegativeDecorStatusItem()
		{
			if (DecorDeathStatusItems.NegativeDecorStatusItem != null)
			{
				return;
			}
			StatusItem statusItem = new StatusItem("DecorDeath", STRINGS.DECOR_DEATH.STATUS.DECORDEATH.NAME, STRINGS.DECOR_DEATH.STATUS.DECORDEATH.TOOLTIP, "", StatusItem.IconType.Exclamation, NotificationType.DuplicantThreatening, true, OverlayModes.None.ID, 129022, true, null);
			statusItem.resolveTooltipCallback = (tooltip, data) => DecorDeathStatusItems.BuildTooltip(tooltip, (DecorDeathMonitor.Instance)data);
			DecorDeathStatusItems.NegativeDecorStatusItem = statusItem;
			DecorDeathStatusItems.NegativeDecorStatusItem.AddNotification(null, STRINGS.DECOR_DEATH.STATUS.DECORDEATH.NAME, STRINGS.DECOR_DEATH.STATUS.DECORDEATH.NOTIFICATIONTOOLTIP);
		}

		private static void InitializeMesmerizedStatusItem()
		{
			if (DecorDeathStatusItems.MesmerizedStatusItem != null)
			{
				return;
			}
			StatusItem statusItem = new StatusItem("DecorDeathMesmerized", STRINGS.DECOR_DEATH.STATUS.MESMERIZED.NAME, STRINGS.DECOR_DEATH.STATUS.MESMERIZED.TOOLTIP, "", StatusItem.IconType.Info, NotificationType.Neutral, false, OverlayModes.None.ID, 129022, true, null);
			statusItem.resolveStringCallback = (string _, object data) => BuildMesmerizedName((DecorDeathMesmerizedStatusData)data);
			statusItem.resolveTooltipCallback = ((string _, object data) => DecorDeathStatusItems.BuildMesmerizedTooltip((DecorDeathMesmerizedStatusData)data));
			DecorDeathStatusItems.MesmerizedStatusItem = statusItem;
		}

		private static void InitializeNewHopeStatusItem()
		{
			if (DecorDeathStatusItems.NewHopeStatusItem != null)
			{
				return;
			}
			StatusItem statusItem = new StatusItem("DecorDeathNewHope", DUPLICANTS.MODIFIERS.ANEWHOPE.NAME, DUPLICANTS.MODIFIERS.ANEWHOPE.TOOLTIP, "", StatusItem.IconType.Info, NotificationType.Neutral, false, OverlayModes.None.ID, 129022, true, null);
			statusItem.resolveTooltipCallback = (string _, object _) => DecorDeathNewHope.BuildFallbackTooltip();
			DecorDeathStatusItems.NewHopeStatusItem = statusItem;
			DecorDeathStatusItems.NewHopeStatusItem.resolveTooltipCallback_shouldStillCallIfDataIsNull = true;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000042D8 File Offset: 0x000024D8
		private static void InitializeDazzledStatusItem()
		{
			if (DecorDeathStatusItems.DazzledStatusItem != null)
			{
				return;
			}
			StatusItem statusItem = new StatusItem("DecorDeathDazzled", STRINGS.DECOR_DEATH.STATUS.DAZZLED.NAME, STRINGS.DECOR_DEATH.STATUS.DAZZLED.TOOLTIP, "", StatusItem.IconType.Info, NotificationType.Neutral, false, OverlayModes.None.ID, 129022, true, null);
			statusItem.resolveTooltipCallback = (string _, object data) => BuildDazzledTooltip((DecorDeathDazzledMonitor)data);
			DecorDeathStatusItems.DazzledStatusItem = statusItem;
		}

		private static string BuildTooltip(string tooltip, DecorDeathMonitor.Instance monitor)
		{
			float currentDecor = monitor.GetCurrentDecor();
			float num = -monitor.GetCurrentDamage();
			return string.Concat(new string[]
			{
				"Current environmental ",
				STRINGS.DECOR_DEATH.STATUS.DECORKEYWORD,
				" is perilously low: <b>",
				GameUtil.GetFormattedDecor(currentDecor, false),
				"</b> [<b>",
				num.ToString("0", CultureInfo.InvariantCulture),
				"</b>]"
			});
		}

		private static string BuildMesmerizedName(DecorDeathMesmerizedStatusData data)
		{
			DecorDeathMesmerized.WorldBuff worldBuff;
			if (!DecorDeathMesmerized.TryGetActiveBuff(data.WorldId, out worldBuff))
			{
				return STRINGS.DECOR_DEATH.STATUS.MESMERIZED.NAME;
			}
			return string.Format(
        STRINGS.DECOR_DEATH.STATUS.MESMERIZED.NAME_WITH_WORLD,
        worldBuff.WorldName);
			//return STRINGS.DECOR_DEATH.STATUS.MESMERIZED.NAME_WITH_WORLD + worldBuff.WorldName;
		}

		private static string BuildMesmerizedTooltip(DecorDeathMesmerizedStatusData data)
		{
			DecorDeathMesmerized.WorldBuff worldBuff;
			if (!DecorDeathMesmerized.TryGetActiveBuff(data.WorldId, out worldBuff))
			{
				return STRINGS.DECOR_DEATH.STATUS.MESMERIZED.TOOLTIP;
			}
			return string.Format(STRINGS.DECOR_DEATH.STATUS.MESMERIZED.TOOLTIP_WITH_WORLD, new object[]
			{
				worldBuff.WorldName,
				DUPLICANTS.MODIFIERS.EFFECT_HEADER,
				STRINGS.DECOR_DEATH.STATUS.DECORHAZARDIMMUNITYTEXT,
				DUPLICANTS.MODIFIERS.TIME_REMAINING.Replace("{0}", GameUtil.GetFormattedCycles(worldBuff.RemainingTime, "F1", false))
			});
		}

		private static string BuildDazzledTooltip(DecorDeathDazzledMonitor monitor)
		{
			string decorDescriptorName = DecorDeathStatusItems.GetDecorDescriptorName(monitor.CurrentDecor);
			return string.Format(STRINGS.DECOR_DEATH.STATUS.DAZZLED.NAME_WITH_WORLD, new object[]
			{
				STRINGS.DECOR_DEATH.STATUS.DAZZLED.TOOLTIP,
				DUPLICANTS.MODIFIERS.EFFECT_HEADER,
				STRINGS.DECOR_DEATH.STATUS.DECORHAZARDIMMUNITYTEXT,
				decorDescriptorName,
				STRINGS.DECOR_DEATH.STATUS.DECORKEYWORD,
				monitor.GetRateDescription(),
				DUPLICANTS.MODIFIERS.TIME_REMAINING.Replace("{0}", GameUtil.GetFormattedTime(monitor.BufferedSeconds, "F0"))
			});
		}

		private static string GetDecorDescriptorName(float decor)
		{
			foreach (ValueTuple<float, string> valueTuple in DecorDeathStatusItems.DecorDescriptors)
			{
				float item = valueTuple.Item1;
				string item2 = valueTuple.Item2;
				if (decor < item)
				{
					return DecorDeathStatusItems.ExtractDecorDescriptor(item2);
				}
			}
			return DecorDeathStatusItems.ExtractDecorDescriptor(DUPLICANTS.MODIFIERS.DECOR5.NAME);
		}

		private static string ExtractDecorDescriptor(string localizedName)
		{
			int num = localizedName.LastIndexOf(':');
			if (num < 0)
			{
				return localizedName.Trim();
			}
			return localizedName.Substring(num + 1).Trim();
		}

		// Token: 0x04000067 RID: 103
		//private static readonly string DecorKeyword = UI.PRE_KEYWORD + "Decoração" + UI.PST_KEYWORD;


		private static readonly ValueTuple<float, string>[] DecorDescriptors = new ValueTuple<float, string>[]
		{
			new ValueTuple<float, string>(-60f, DUPLICANTS.MODIFIERS.DECORMINUS1.NAME),
			new ValueTuple<float, string>(0f, DUPLICANTS.MODIFIERS.DECOR0.NAME),
			new ValueTuple<float, string>(10f, DUPLICANTS.MODIFIERS.DECOR1.NAME),
			new ValueTuple<float, string>(40f, DUPLICANTS.MODIFIERS.DECOR2.NAME),
			new ValueTuple<float, string>(60f, DUPLICANTS.MODIFIERS.DECOR3.NAME),
			new ValueTuple<float, string>(100f, DUPLICANTS.MODIFIERS.DECOR4.NAME),
			new ValueTuple<float, string>(float.MaxValue, DUPLICANTS.MODIFIERS.DECOR5.NAME)
		};

		// Token: 0x04000069 RID: 105
		//private const string StatusName = "Decoração Insuportável";

		// Token: 0x0400006A RID: 106
		//private static readonly string StatusTooltip = "Ambiental atual " + DecorDeathStatusItems.DecorKeyword + " está perigosamente baixo";

		// Token: 0x0400006B RID: 107
		//private const string NotificationName = "Decoração Insuportável";

		// Token: 0x0400006C RID: 108
		//private static readonly string NotificationTooltip = "Atroz " + DecorDeathStatusItems.DecorKeyword + " está ferindo estes Duplicantes:";

		// Token: 0x0400006D RID: 109
		//private const string MesmerizedFallbackName = "Fascinado(a)";

		// Token: 0x0400006E RID: 110
		//private const string MesmerizedFallbackTooltip = "Este Duplicante está fascinado pelas vistas de um mundo recém-visitado.";

		// Token: 0x0400006F RID: 111
		private const string DazzledName = "Deslumbrado(a)";

		// Token: 0x04000070 RID: 112
		//private static readonly string DazzledTooltip = "Este duplicante ficou completamente cego(a) pela beleza. " + DecorDeathStatusItems.DecorKeyword;

		// Token: 0x04000071 RID: 113
		//public static readonly string DecorHazardImmunityText = "Imune a " + DecorDeathStatusItems.DecorKeyword + " horrorosa";
	}
}
