using System;
using Database;
using HarmonyLib;

namespace Hammock
{
	[HarmonyPatch(typeof(BuildingFacades), MethodType.Constructor, new Type[]
	{
		typeof(ResourceSet)
	})]
	public static class R006GG1L2
	{
		public static void Postfix(BuildingFacades __instance)
		{
			__instance.Add("R006GG1L2", STRINGS.BUILDINGS.PREFABS.R006GG1L2.NAME, STRINGS.BUILDINGS.PREFABS.R006GG1L2.DESC, PermitRarity.Universal, HammockConfig.ID, "HammockBed2_kanim", null, null, null);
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


		[HarmonyPatch(typeof(LuxuryBedConfig), "CreateBuildingDef")]
	public class LuxuryBedPatch
	{
		public static void Postfix(ref BuildingDef __result)
		{
			__result.Mass = new float[]
			{
				300f,
				2f
			};
			__result.MaterialCategory = new string[]
			{
				"Plastic",
				"BuildingFiber"
			};
		}
	}


}