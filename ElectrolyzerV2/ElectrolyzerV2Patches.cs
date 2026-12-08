using System;
using HarmonyLib;
using STRINGS;

namespace ElectrolyzerV2
{
	public class ElectrolyzerV2Patches
	{
		public static void AddBuildingToTechnology(string techId, string buildingId)
		{
			Db.Get().Techs.Get(techId).unlockedItemIDs.Add(buildingId);
		}

		public static void RegStrings(string id, string name, string description, string effect)
		{
			Strings.Add(new string[]
			{
				"STRINGS.BUILDINGS.PREFABS." + id.ToUpperInvariant() + ".NAME",
				UI.FormatAsLink(name, id)
			});
			Strings.Add(new string[]
			{
				"STRINGS.BUILDINGS.PREFABS." + id.ToUpperInvariant() + ".DESC",
				description
			});
			Strings.Add(new string[]
			{
				"STRINGS.BUILDINGS.PREFABS." + id.ToUpperInvariant() + ".EFFECT",
				effect
			});
		}

		public static class Mod_OnLoad
		{
			public static void OnLoad()
			{
			}
		}

		[HarmonyPatch(typeof(GeneratedBuildings))]
		[HarmonyPatch("LoadGeneratedBuildings")]
		public static class GeneratedBuildings_LoadGeneratedBuildings_Patch
		{
			public static void Prefix()
			{
				ElectrolyzerV2Patches.RegStrings(ElectrolyzerV2Config.ID, ElectrolyzerV2Config.Name, ElectrolyzerV2Config.Description, ElectrolyzerV2Config.Effect);
				ModUtil.AddBuildingToPlanScreen("HVAC", ElectrolyzerV2Config.ID);
			}
		}

		[HarmonyPatch(typeof(Db))]
		[HarmonyPatch("Initialize")]
		public static class Db_Initialize_Patch
		{
			public static void Prefix()
			{
			}

			public static void Postfix()
			{
				ElectrolyzerV2Patches.AddBuildingToTechnology("ImprovedGasPiping", ElectrolyzerV2Config.ID);
			}
		}
	}
}
