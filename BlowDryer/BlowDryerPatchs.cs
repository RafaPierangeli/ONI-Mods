
using HarmonyLib;
using System.Collections.Generic;
using Klei.AI;
using UnityEngine;

namespace BlowDryer
{
public static class BlowDryerPatchs
	{
        [HarmonyPatch(typeof(ModifierSet))]
	[HarmonyPatch("Initialize")]
	public static class ModifierSet_Initialize_Patch
	{
		public static void Postfix(ModifierSet __instance)
		{
			List<Effect> effects = Effects.GenerateEffectsList();
			foreach (Effect e in effects)
			{
				__instance.effects.Add(e);
			}
		}
	}

	[HarmonyPatch(typeof(MinionConfig), "CreatePrefab")]
public static class MinionConfig_CreatePrefab_Patch
{
    public static void Postfix(ref GameObject __result)
    {
        __result.AddOrGet<GreatHairSparkle>();
    }
}

	[HarmonyPatch(typeof(SteppedInMonitor), "GetSoaked",
        new[] { typeof(SteppedInMonitor.Instance) })]
    public static class SteppedInMonitor_GetSoaked_Patch
    {
        public static void Postfix(SteppedInMonitor.Instance smi)
        {
            if (smi.effects != null && smi.effects.HasEffect(Effects.GreatHairId))
                smi.effects.Remove(Effects.GreatHairId);
				 var sparkle = smi.GetComponent<GreatHairSparkle>();
        if (sparkle != null) sparkle.StopSparkle();
        }
    }

		[HarmonyPatch(typeof(Db))]
		[HarmonyPatch("Initialize")]
		public static class Db_Initialize_Patch
{
    public static void Postfix()
		{
			BuildingUtils.AddBuildingToTech("BlowDryer", "SanitationSciences");
			BlowDryerAssets.LateLoadAssets();
		}

}


		[HarmonyPatch(typeof(GeneratedBuildings))]
		[HarmonyPatch("LoadGeneratedBuildings")]
		public static class EnergyBuildings_LoadEnergyBuildings_Patch
		{
			public static void Prefix()
			{
                ModUtil.AddBuildingToPlanScreen("Medical", "BlowDryer","wellness","MassageTable",ModUtil.BuildingOrdering.Before);
			}
		}

}
}