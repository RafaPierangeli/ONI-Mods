using HarmonyLib;
using System.Collections.Generic;

namespace MeteorDefenseLaser
{

    [HarmonyPatch(typeof(Localization), "Initialize")]
		public static class Localization_Initialize_Patch
		{
			public static void Postfix()
			{
				LocalisationUtil.Translate(typeof(STRINGS), true);
			}
		}

    [HarmonyPatch(typeof(GeneratedBuildings))]
[HarmonyPatch("LoadGeneratedBuildings")]
public static class EnergyBuildings_LoadEnergyBuildings_Patch
{
    public static void Prefix()
    {
        ModUtil.AddBuildingToPlanScreen("Automation", MeteorDefenseLaserConfig.ID);  
    }
}   

[HarmonyPatch(typeof(Db))]
[HarmonyPatch("Initialize")]
public static class Db_Initialize_Patch
{
    public static void Postfix()
    {
        
        BuildingUtils.AddBuildingToTech(MeteorDefenseLaserConfig.ID, "SkyDetectors");


    }
}


    [HarmonyPatch(typeof(Comet), "OnSpawn")]
    internal class MeteorDefenseLaser_Comet_OnSpawn
    {
        private static void Prefix(Comet __instance)
        {
            __instance.FindOrAdd<TrackedComet>();
        }
    }

    public static class BuildingUtils
	{
		public static void AddBuildingToTech(string buildingID, string techID)
		{
			Tech tech = Db.Get().Techs.Get(techID);
			bool flag = tech != null;
			if (flag)
			{
				tech.unlockedItemIDs.Add(buildingID);
			}
			else
			{
				Debug.LogWarning("AddBuildingToTech() Failed to Find tech ID: " + techID);
			}
		}
	}
}