using System;
using HarmonyLib;

namespace TransparentDoor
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
			BuildingUtils.AddBuildingToTech(BiggestTransparentBunkerDoorConfig.ID, "HighPressureForging");
			BuildingUtils.AddBuildingToTech(BiggerTransparentBunkerDoor6Config.ID, "HighPressureForging");
			BuildingUtils.AddBuildingToTech(BigTransparentBunkerDoorConfig.ID, "HighPressureForging");
			BuildingUtils.AddBuildingToTech(TransparentBunkerDoorConfig.ID, "HighPressureForging");
			BuildingUtils.AddBuildingToTech(SmallTransparentBunkerDoorConfig.ID, "HighPressureForging");
			BuildingUtils.AddBuildingToTech(TinyTransparentBunkerDoorConfig.ID, "HighPressureForging");
			BuildingUtils.AddBuildingToTech(TinyTransparentDoorConfig.ID, "HighPressureForging");
			BuildingUtils.AddBuildingToTech(TransparentDoorConfig.ID, "HighPressureForging");
			BuildingUtils.AddBuildingToTech(BigTransparentDoorConfig.ID, "HighPressureForging");
			BuildingUtils.AddBuildingToTech(TransparentDoorPneumaticConfig.ID, "HighPressureForging");
		}

}

		[HarmonyPatch(typeof(GeneratedBuildings))]
		[HarmonyPatch("LoadGeneratedBuildings")]
		public static class EnergyBuildings_LoadEnergyBuildings_Patch
		{
			public static void Prefix()
			{
                ModUtil.AddBuildingToPlanScreen("base", BiggestTransparentBunkerDoorConfig.ID,"doors","BunkerDoor", ModUtil.BuildingOrdering.After);
				ModUtil.AddBuildingToPlanScreen("base", BiggerTransparentBunkerDoor6Config.ID,"doors","BunkerDoor", ModUtil.BuildingOrdering.After);
				ModUtil.AddBuildingToPlanScreen("base", BigTransparentBunkerDoorConfig.ID,"doors","BunkerDoor", ModUtil.BuildingOrdering.After);
				ModUtil.AddBuildingToPlanScreen("base", TransparentBunkerDoorConfig.ID,"doors","BunkerDoor", ModUtil.BuildingOrdering.After);
				ModUtil.AddBuildingToPlanScreen("base", SmallTransparentBunkerDoorConfig.ID,"doors","BunkerDoor", ModUtil.BuildingOrdering.After);
				ModUtil.AddBuildingToPlanScreen("base", TinyTransparentBunkerDoorConfig.ID,"doors","BunkerDoor", ModUtil.BuildingOrdering.After);
				ModUtil.AddBuildingToPlanScreen("base", TinyTransparentDoorConfig.ID,"doors","PressureDoor", ModUtil.BuildingOrdering.After);
				ModUtil.AddBuildingToPlanScreen("base", TransparentDoorConfig.ID,"doors","PressureDoor", ModUtil.BuildingOrdering.After);
				ModUtil.AddBuildingToPlanScreen("base", BigTransparentDoorConfig.ID,"doors","PressureDoor", ModUtil.BuildingOrdering.After);
				ModUtil.AddBuildingToPlanScreen("base", TransparentDoorPneumaticConfig.ID,"doors","Door", ModUtil.BuildingOrdering.After);
			}
		}

}