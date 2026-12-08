using System;
using HarmonyLib;
using UnityEngine;

namespace AutoSweeperPlus
{
	[HarmonyPatch(typeof(SolidTransferArmConfig), "DoPostConfigureComplete")]
	public static class SolidTransferArmConfig_DoPostConfigureComplete_Patch
	{
		public static void Postfix(GameObject go)
		{
			go.AddOrGet<SweeperArmRange>();
			go.AddOrGet<SweeperHarvester>();
		}
	}

	[HarmonyPatch(typeof(Db), "Initialize")]
	public static class Db_Initialize_Patch
	{
		public static void Postfix()
		{
			try
			{
				SweeperHarvester.HarvestingStatus = new StatusItem(
					"SweeperHarvesting",
					STRINGS.BUILDING.STATUSITEMS.SWEEPERHARVESTING.NAME,
					STRINGS.BUILDING.STATUSITEMS.SWEEPERHARVESTING.TOOLTIP,
					"",
					StatusItem.IconType.Info,
					NotificationType.Neutral,
					false,
					OverlayModes.None.ID,
					129022,
					true,
					new Func<string, object, string>(ResolvePlant));
			}
			catch (Exception e)
			{
				SweeperHarvester.HarvestingStatus = null;
				AutoSweeperPlusMod.Warn("StatusItem falhou (colheita segue normal): " + e.Message);
			}
		}

		private static string ResolvePlant(string text, object data)
		{
			return text.Replace("{Plant}", (data as string) ?? "");
		}
	}
}