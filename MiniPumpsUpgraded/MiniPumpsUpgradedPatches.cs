using System;
using HarmonyLib;
using TUNING;

namespace MiniPumpsUpgraded
{
	[HarmonyPatch(typeof(GasMiniPumpConfig), "CreateBuildingDef")]
	internal class GasMiniPumpConfig_CreateBuildingDef
	{
		private static void Postfix(GasMiniPumpConfig __instance, ref BuildingDef __result)
		{
			bool flag = __result != null;
			if (flag)
			{
				__result.EnergyConsumptionWhenActive = 30f;
				__result.MaterialCategory = new string[]
				{
					"RefinedMetal",
                    "Plastic"

				};
				__result.Mass = new float[]
				{
					BUILDINGS.CONSTRUCTION_MASS_KG.TIER2[0],
					BUILDINGS.CONSTRUCTION_MASS_KG.TIER2[0]
				};
			}
		}
	}
	[HarmonyPatch(typeof(LiquidMiniPumpConfig), "CreateBuildingDef")]
	internal class LiquidMiniPumpConfig_CreateBuildingDef
	{
		private static void Postfix(LiquidMiniPumpConfig __instance, ref BuildingDef __result)
		{
			bool flag = __result != null;
			if (flag)
			{
				__result.EnergyConsumptionWhenActive = 30f;
				__result.MaterialCategory = new string[]
				{
					"RefinedMetal",
                    "Plastic"
				};
				__result.Mass = new float[]
				{
					BUILDINGS.CONSTRUCTION_MASS_KG.TIER2[0],
					BUILDINGS.CONSTRUCTION_MASS_KG.TIER2[0]
				};
			}
		}
	}
}