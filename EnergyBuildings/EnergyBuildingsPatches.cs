using System;
using System.Collections.Generic;
using System.Reflection;
using Database;
using DecorLights;
using HarmonyLib;
using Klei.AI;
using KSerialization;
using STRINGS;
using TUNING;
using UnityEngine;
using UnityEngine.UI;

namespace EnergyBuildings
{
	public static class EnergyBuildingsPatches
	{
		
[HarmonyPatch(typeof(GeneratedBuildings))]
[HarmonyPatch("LoadGeneratedBuildings")]
public static class EnergyBuildings_LoadEnergyBuildings_Patch
{
    public static void Prefix()
    {
        var config = ConfigsClass.Configs ?? new EnergyBuildingsOptions();

        if (config.EnableLargeBattery)
            ModUtil.AddBuildingToPlanScreen("Power", LargeBatteryConfig.Id,"batteries","BatteryMedium", ModUtil.BuildingOrdering.After);

        if (config.EnableMicroTransformer)
            ModUtil.AddBuildingToPlanScreen("Power", MicroTransformerConfig.Id,"powercontrol","PowerTransformerSmall", ModUtil.BuildingOrdering.Before);

        if (config.EnableLargeSmartBattery)
            ModUtil.AddBuildingToPlanScreen("Power", BCSmartBatteryConfig.ID,"batteries","BatterySmart", ModUtil.BuildingOrdering.After);

        if (config.EnableWallLamp)
            ModUtil.AddBuildingToPlanScreen("Furniture", WallLampConfig.ID,"lights","CeilingLight", ModUtil.BuildingOrdering.After);

        if (config.EnableSuperHighWattageWire)
            ModUtil.AddBuildingToPlanScreen("Power", SuperHighWattageWireConfig.ID,"wires","WireRefinedBridgeHighWattage", ModUtil.BuildingOrdering.After);

        if (config.EnableSuperHighWattageWireBridge)
            ModUtil.AddBuildingToPlanScreen("Power", SuperHighWattageBridgeConfig.ID,"wires","WireRefinedBridgeHighWattage", ModUtil.BuildingOrdering.After);

        if (config.EnableLiquidScrubber)
            ModUtil.AddBuildingToPlanScreen("Utilities", LiquidGermScrubberConfig.ID,"sanitation","OreScrubber", ModUtil.BuildingOrdering.Before);

        if (config.EnableRibbedFirePole)
            ModUtil.AddBuildingToPlanScreen("Base", RibbedFirePoleConfig.ID,"ladders","FirePole", ModUtil.BuildingOrdering.After);

        if (config.EnablePowerSensor)
            ModUtil.AddBuildingToPlanScreen("Automation", PowerSensorProductionConfig.Id,"sensors","LogicWattageSensor", ModUtil.BuildingOrdering.Before);

        if (config.EnableLavaLamp)
            ModUtil.AddBuildingToPlanScreen("Furniture", LavaLampConfig.Id,"lights","CeilingLight", ModUtil.BuildingOrdering.After);

        if (config.EnableSaltLamp)
            ModUtil.AddBuildingToPlanScreen("Furniture", SaltLampConfig.Id,"lights","CeilingLight", ModUtil.BuildingOrdering.After);

        if (config.EnableCeilingLamp)
            ModUtil.AddBuildingToPlanScreen("Furniture", CeilingLampConfig.Id,"lights","CeilingLight", ModUtil.BuildingOrdering.After);
    }
}

[HarmonyPatch(typeof(Db))]
[HarmonyPatch("Initialize")]
public static class Db_Initialize_Patch
{
    public static void Postfix()
    {
        var config = ConfigsClass.Configs ?? new EnergyBuildingsOptions();

        if (config.EnableLargeBattery)
            BuildingUtils.AddBuildingToTech(LargeBatteryConfig.Id, "Combustion");

        if (config.EnableWallLamp)
            BuildingUtils.AddBuildingToTech(WallLampConfig.ID, "GlassFurnishings");

        if (config.EnableMicroTransformer)
            BuildingUtils.AddBuildingToTech(MicroTransformerConfig.Id, "AdvancedPowerRegulation");

        if (config.EnablePowerSensor)
            BuildingUtils.AddBuildingToTech(PowerSensorProductionConfig.Id, "AdvancedPowerRegulation");

        if (config.EnableLargeSmartBattery)
            BuildingUtils.AddBuildingToTech(BCSmartBatteryConfig.ID, "RenewableEnergy");

        if (config.EnableSuperHighWattageWire)
            BuildingUtils.AddBuildingToTech(SuperHighWattageWireConfig.ID, "RenewableEnergy");

        if (config.EnableSuperHighWattageWireBridge)
            BuildingUtils.AddBuildingToTech(SuperHighWattageBridgeConfig.ID, "RenewableEnergy");

        if (config.EnableLiquidScrubber)
            BuildingUtils.AddBuildingToTech(LiquidGermScrubberConfig.ID, "MedicineII");

        if (config.EnableLavaLamp)
            BuildingUtils.AddBuildingToTech(LavaLampConfig.Id, "GlassFurnishings");

        if (config.EnableSaltLamp)
            BuildingUtils.AddBuildingToTech(SaltLampConfig.Id, "GlassFurnishings");

        if (config.EnableCeilingLamp)
            BuildingUtils.AddBuildingToTech(CeilingLampConfig.Id, "GlassFurnishings");

        if (config.EnableRibbedFirePole)
            BuildingUtils.AddBuildingToTech(RibbedFirePoleConfig.ID, "HighTempForging");
    }
}


		// [HarmonyPatch(typeof(GeneratedBuildings))]
		// [HarmonyPatch("LoadGeneratedBuildings")]
		// public static class EnergyBuildings_LoadEnergyBuildings_Patch
		// {
		// 	public static void Prefix()
		// 	{
        //         ModUtil.AddBuildingToPlanScreen("Power", "LargeBattery");
        //         ModUtil.AddBuildingToPlanScreen("Power", "MicroTransformer");
        //         ModUtil.AddBuildingToPlanScreen("Power", BCSmartBatteryConfig.ID);
		// 		ModUtil.AddBuildingToPlanScreen("Furniture", WallLampConfig.ID);
		// 		ModUtil.AddBuildingToPlanScreen("Power", SuperHighWattageWireConfig.ID);
		// 		ModUtil.AddBuildingToPlanScreen("Power", SuperHighWattageBridgeConfig.ID);
        //         ModUtil.AddBuildingToPlanScreen("Medical", "LiquidScrubber");
		// 		ModUtil.AddBuildingToPlanScreen("Base", RibbedFirePoleConfig.ID);
		// 		ModUtil.AddBuildingToPlanScreen("Automation", PowerSensorProductionConfig.Id);
		// 		ModUtil.AddBuildingToPlanScreen("Furniture", LavaLampConfig.Id);
		// 		ModUtil.AddBuildingToPlanScreen("Furniture", SaltLampConfig.Id);
		// 		ModUtil.AddBuildingToPlanScreen("Furniture", CeilingLampConfig.Id);
		// 	}
		// }

		[HarmonyPatch(typeof(Localization), "Initialize")]
		public static class Localization_Initialize_Patch
		{
			public static void Postfix()
			{
				LocalisationUtil.Translate(typeof(STRINGS), true);
			}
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
				if (type_name == "EnergyBuildings.PowerSensorProduction")
				{
					__result = typeof(PowerSensorProduction);
				}
			}
		}

		[HarmonyPatch(typeof(TubeTraveller), nameof(TubeTraveller.InitModifiers))]
public static class TubeTraveller_InitModifiers_Patch
{
    public static void Postfix(TubeTraveller __instance)
    {
        var config = ConfigsClass.Configs ?? new EnergyBuildingsOptions();

        var novoModificador = new AttributeModifier(
            Db.Get().Attributes.TransitTubeTravelSpeed.Id,
            DUPLICANTSTATS.STANDARD.BaseStats.TRANSIT_TUBE_TRAVEL_SPEED * config.WaxSpeedBoostMultiplier,
            STRINGS.BUILDINGS.PREFABS.TRAVELTUBE.NAME,
            false, false, true);

        AccessTools.Field(typeof(TubeTraveller), "waxSpeedBoostModifier")
            .SetValue(__instance, novoModificador);
    }
}

[HarmonyPatch(typeof(TravelTubeEntranceConfig), nameof(TravelTubeEntranceConfig.ConfigureBuildingTemplate))]
public static class TravelTubeEntranceConfig_WaxCost_Patch
{
    private const float VanillaBoost = 0.25f;

    public static void Postfix(GameObject go)
    {
        var config = ConfigsClass.Configs ?? new EnergyBuildingsOptions();
        float fator = config.WaxSpeedBoostMultiplier / VanillaBoost;

        TravelTubeEntrance entrance = go.GetComponent<TravelTubeEntrance>();
        if (entrance == null) return;

        // Consumo de cera proporcional ao boost
        entrance.waxPerLaunch *= fator;

        // Reservatório maior: 10 kg → 100 kg
        Storage storage = go.GetComponent<Storage>();
        if (storage != null)
        {
            storage.capacityKg = 100f;

            ManualDeliveryKG delivery = go.GetComponent<ManualDeliveryKG>();
            if (delivery != null)
            {
                delivery.capacity = storage.capacityKg;   // teto da entrega acompanha
                delivery.refillMass = entrance.waxPerLaunch; // reposição por visita
            }
        }
		go.AddOrGet<TravelTubeEntrance>().joulesPerLaunch = 400f;
		go.AddOrGet<TravelTubeEntrance>().jouleCapacity = 400000f;
    }
}

[HarmonyPatch(typeof(BipedTransitionLayer), nameof(BipedTransitionLayer.BeginTransition))]
public static class BipedTransitionLayer_BeginTransition_Patch
{
    public static void Postfix(Navigator navigator, Navigator.ActiveTransition transition)
    {
        bool isPoleDescent = (transition.start == NavType.Pole || transition.end == NavType.Pole)
                             && transition.y < 0 && transition.x == 0;
        if (!isPoleDescent)
            return;

        int cell = Grid.PosToCell(navigator);
        GameObject go = Grid.Objects[cell, 1];
        Ladder ladder = go != null ? go.GetComponent<Ladder>() : null;

        if (ladder != null && ladder.isPole)
        {
            float m = ladder.downwardsMovementSpeedMultiplier;
            if (!Mathf.Approximately(m, 1f))
            {
                transition.speed *= m;
                transition.animSpeed *= m;
            }
        }
    }
}

[HarmonyPatch(typeof(FirePoleConfig), nameof(FirePoleConfig.ConfigureBuildingTemplate))]
public static class FirePoleConfig_ConfigureBuildingTemplate_Patch
{
    public static void Postfix(GameObject go, Tag prefab_tag)
    {
        go.GetComponent<Ladder>().downwardsMovementSpeedMultiplier = 1f;
    }
}

[HarmonyPatch(typeof(BatteryUI), "Initialize")] // método privado: patch por nome
public static class BatteryUI_Initialize_Patch
{
    private static readonly FieldInfo mapField =
        AccessTools.Field(typeof(BatteryUI), "sizeMap");

    public static void Prefix(BatteryUI __instance)
    {
        var map = (Dictionary<float, float>)mapField.GetValue(__instance);
        if (map != null && map.Count > 0) return; // já inicializado

        var novo = new Dictionary<float, float>
        {
            { 20000f, 10f }, 
            { 40000f, 25f },
            { 600000f, 25f }
        };
        mapField.SetValue(__instance, novo);
    }
}



    [HarmonyPatch(typeof(BatteryUI), nameof(BatteryUI.SetContent))]
    public static class BatteryUI_SetContent_Patch
    {
        private static readonly FieldInfo bgField =
            AccessTools.Field(typeof(BatteryUI), "batteryBG");
        private static readonly FieldInfo regularSpriteField =
            AccessTools.Field(typeof(BatteryUI), "regularBatteryBG");

        public static void Postfix(BatteryUI __instance, Battery bat)
        {
            if (bat == null) return;

            KPrefabID prefabID = bat.GetComponent<KPrefabID>();
            if (prefabID == null) return;

            if (prefabID.PrefabTag == MicroTransformerConfig.Id)
            {
                __instance.gameObject.SetActive(false);
                return;
            }
        }}

		[HarmonyPatch(typeof(GeneratorConfig), "ConfigureBuildingTemplate")]
		public static class RefuelTurnedOffCoalGenerators_Patch
		{
			private static void Postfix(GameObject go)
			{
				ManualDeliveryKG component = go.GetComponent<ManualDeliveryKG>();
				component.operationalRequirement = Operational.State.None;
			}
		}

		[HarmonyPatch(typeof(WoodGasGeneratorConfig), "DoPostConfigureComplete")]
		public static class RefuelTurnedOffWoodGenerators_Patch
		{
			private static void Postfix(GameObject go)
			{
				ManualDeliveryKG component = go.GetComponent<ManualDeliveryKG>();
				component.operationalRequirement = Operational.State.None;
			}
		}

		[HarmonyPatch(typeof(HydrogenGeneratorConfig), "DoPostConfigureComplete")]
		public static class RefuelTurnedOffHydrogenGenerators_Patch
		{
			private static void Postfix(GameObject go)
			{
				ConduitConsumer component = go.GetComponent<ConduitConsumer>();
				component.OperatingRequirement = Operational.State.None;
				component.alwaysConsume = true;
			}
		}
    




// [HarmonyPatch(typeof(LiquidReservoirConfig), "CreateBuildingDef")]
// 		public static class LiquidReservoirConfig_CreateBuildingDef_Patch
// 		{
// 			public static void Postfix(ref BuildingDef __result)
// 			{
// 				__result.PermittedRotations = PermittedRotations.FlipH;
// 			}
// 		}

// 		[HarmonyPatch(typeof(ElectrolyzerConfig), "CreateBuildingDef")]
// 		public static class ElectrolyzerConfig_CreateBuildingDef_Patch
// 		{
// 			public static void Postfix(ref BuildingDef __result)
// 			{
// 				__result.PermittedRotations = PermittedRotations.FlipH;
// 			}
// 		}

// [HarmonyPatch(typeof(MinionResume), "ResetSkillLevels")]
// 		private class MinionResume_ResetSkillLevels_Patch
// 		{
// 			public static void Postfix(MinionResume __instance)
// 			{
// 				foreach (string skillId in __instance.GrantedSkillIDs)
// 				{
// 					__instance.MasterSkill(skillId);
// 				}
// 			}
// 		}

	}
}
