using System;
using CommonLib;
using Database;
using HarmonyLib;
using KSerialization;

namespace PowerSensor
{
	public static class PowerSensorPatches
	{
		[HarmonyPatch(typeof(SplashMessageScreen))]
		[HarmonyPatch("OnPrefabInit")]
		public static class SplashMessageScreen_OnPrefabInit_Patch
		{
			public static void Postfix()
			{
				CommonLib.Logger.LogInit(ModInfo.Name, ModInfo.Version);
			}
		}

		[HarmonyPatch(typeof(GeneratedBuildings))]
		[HarmonyPatch("LoadGeneratedBuildings")]
		public static class GeneratedBuildings_LoadGeneratedBuildings_Patch
		{
			public static void Prefix()
			{
				ModUtil.AddBuildingToPlanScreen("Automation", PowerSensorProductionConfig.Id);
			}
		}
		[HarmonyPatch(typeof(Localization), "Initialize")]
		public static class Localization_Initialize_Patch
		{
			public static void Postfix()
			{
				LocalisationUtil.Translate(typeof(STRINGS), true);
			}
		}

		[HarmonyPatch(typeof(Db))]
		[HarmonyPatch("Initialize")]
		public static class Db_Initialize_Patch
{
    public static void Postfix(Db __instance)
    {
        Tech tech = PowerSensorPatches.Db_Initialize_Patch.TechsRef(__instance).TryGet("AdvancedPowerRegulation");
        if (tech != null)
        {
            tech.AddUnlockedItemIDs(new string[]
            {
                PowerSensorProductionConfig.Id
            });
            return;
        }
        CommonLib.Logger.Log(ModInfo.Name, "AdvancedPowerRegulation tech missing. Power production sensor will not be avaliable.");
    }

    private static AccessTools.FieldRef<Db, Techs> TechsRef = AccessTools.FieldRefAccess<Db, Techs>("Techs");
}

		[HarmonyPatch(typeof(Manager))]
		[HarmonyPatch("GetType")]
		[HarmonyPatch(new Type[]
		{
			typeof(string)
		})]
		public static class KSerializationManager_GetType_Patch
		{
		
			public static void Postfix(string type_name, ref Type __result)
			{
				if (type_name == "PowerSensor.PowerSensorProduction")
				{
					__result = typeof(PowerSensorProduction);
				}
			}
		}
	}
}
