using System;
using HarmonyLib;

namespace EnergyBuildings
{
	// Token: 0x0200000B RID: 11
	[HarmonyPatch(typeof(PowerTransformerSmallConfig), "CreateBuildingDef")]
	public static class PowerTransformerSmallConfigPatch
	{
		public static void Postfix(ref BuildingDef __result)
		{
			__result.GeneratorWattageRating = 2000f;
			__result.GeneratorBaseCapacity = 2000f;
		}
	}
}