using System;
using HarmonyLib;

namespace CritterProofDoors
{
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

	[HarmonyPatch(typeof(Db))]
		[HarmonyPatch("Initialize")]
		public static class Db_Initialize_Patch
{
    public static void Postfix()
		{
			BuildingUtils.AddBuildingToTech(CritterProofDoorConfig.ID, "Ranching");
			BuildingUtils.AddBuildingToTech(CritterProofPressureDoorConfig.ID, "AnimalControl");
			BuildingUtils.AddBuildingToTech(CritterProofManualPressureDoorConfig.ID, "AnimalControl");
		}

}

		[HarmonyPatch(typeof(GeneratedBuildings))]
		[HarmonyPatch("LoadGeneratedBuildings")]
		public static class EnergyBuildings_LoadEnergyBuildings_Patch
		{
			public static void Prefix()
			{
                ModUtil.AddBuildingToPlanScreen("base", CritterProofDoorConfig.ID);
				ModUtil.AddBuildingToPlanScreen("base", CritterProofPressureDoorConfig.ID);
				ModUtil.AddBuildingToPlanScreen("base", CritterProofManualPressureDoorConfig.ID);
			}
		}

}