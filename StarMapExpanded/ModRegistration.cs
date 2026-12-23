using System;
using System.Collections.Generic;
using HarmonyLib;
using STRINGS;

namespace StarMapExpanded
{

    [HarmonyPatch(typeof(GeneratedBuildings), nameof(GeneratedBuildings.LoadGeneratedBuildings))]
    internal static class GeneratedBuildings_OrbitAnchor_Register
    {
        private static void Prefix(List<Type> types)
        {
            if (types == null) return;

            if (!types.Contains(typeof(OrbitAnchorModuleConfig)))
                types.Add(typeof(OrbitAnchorModuleConfig));

            Strings.Add("STRINGS.BUILDINGS.PREFABS.STARMAPEXPANDEDORBITANCHOR.NAME",
                        "Orbit Anchor Module");
            Strings.Add("STRINGS.BUILDINGS.PREFABS.STARMAPEXPANDEDORBITANCHOR.EFFECT",
                        "Keeps the rocket stationary while it drills or harvests.");
            Strings.Add("STRINGS.BUILDINGS.PREFABS.STARMAPEXPANDEDORBITANCHOR.DESC",
                        "A clamp that locks the rocket to one hex while work is in progress.");
        }

        private static void Postfix()
        {
            RocketModuleRegistration.Register(OrbitAnchorModuleConfig.ID, "ResearchModule");
        }
    }

    [HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
		public static class Db_Initialize_Patch
		{
			private static void Postfix()
			{
                CustomImages.LoadImages();
                BuildingUtils.AddBuildingToTech(OrbitAnchorModuleConfig.ID, "Jetpacks");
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