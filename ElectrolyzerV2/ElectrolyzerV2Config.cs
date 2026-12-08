using System;
using System.Collections.Generic;
using STRINGS;
using TUNING;
using UnityEngine;

namespace ElectrolyzerV2
{
	public class ElectrolyzerV2Config : IBuildingConfig
	{
		public override BuildingDef CreateBuildingDef()
		{
			string id = "ElectrolyzerV2";
			int width = 2;
			int height = 2;
			string anim = "electrolyzerV2_kanim";
			int hitpoints = 30;
			float construction_time = 60f;
			float[] tier = TUNING.BUILDINGS.CONSTRUCTION_MASS_KG.TIER3;
			string[] refined_METALS = MATERIALS.REFINED_METALS;
			float melting_point = 800f;
			BuildLocationRule build_location_rule = BuildLocationRule.OnFloor;
			EffectorValues tier2 = NOISE_POLLUTION.NOISY.TIER1;
			BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(id, width, height, anim, hitpoints, construction_time, tier, refined_METALS, melting_point, build_location_rule, TUNING.BUILDINGS.DECOR.PENALTY.TIER1, tier2, 0.2f);
			buildingDef.RequiresPowerInput = true;
			buildingDef.PowerInputOffset = new CellOffset(1, 0);
			buildingDef.EnergyConsumptionWhenActive = 192f;
			buildingDef.ExhaustKilowattsWhenActive = 0.25f;
			buildingDef.SelfHeatKilowattsWhenActive = 1f;
			buildingDef.ViewMode = OverlayModes.Oxygen.ID;
			buildingDef.AudioCategory = "HollowMetal";
			buildingDef.InputConduitType = ConduitType.Liquid;
			buildingDef.OutputConduitType = ConduitType.Liquid;
			buildingDef.UtilityInputOffset = new CellOffset(0, 0);
			buildingDef.UtilityOutputOffset = new CellOffset(1, 0);
			buildingDef.LogicInputPorts = LogicOperationalController.CreateSingleInputPortList(new CellOffset(1, 1));
			return buildingDef;
		}

		public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
		{
			CellOffset cellOffset = new CellOffset(0, 1);
			go.GetComponent<KPrefabID>().AddTag(RoomConstraints.ConstraintTags.IndustrialMachinery, false);
			Electrolyzer electrolyzer = go.AddOrGet<Electrolyzer>();
			electrolyzer.maxMass = 1.8f;
			electrolyzer.hasMeter = true;
			electrolyzer.emissionOffset = cellOffset;
			ConduitConsumer conduitConsumer = go.AddOrGet<ConduitConsumer>();
			conduitConsumer.conduitType = ConduitType.Liquid;
			conduitConsumer.consumptionRate = 3f;
			conduitConsumer.capacityTag = ElementLoader.FindElementByHash(SimHashes.Water).tag;
			conduitConsumer.wrongElementResult = ConduitConsumer.WrongElementResult.Dump;
			Storage storage = go.AddOrGet<Storage>();
			storage.capacityKg = 200f;
			storage.showInUI = true;
			ConduitDispenser conduitDispenser = go.AddOrGet<ConduitDispenser>();
			conduitDispenser.conduitType = ConduitType.Liquid;
			conduitDispenser.invertElementFilter = true;
			conduitDispenser.elementFilter = new SimHashes[]
			{
				SimHashes.Water
			};
			ElementConverter elementConverter = go.AddOrGet<ElementConverter>();
			elementConverter.consumedElements = new ElementConverter.ConsumedElement[]
			{
				new ElementConverter.ConsumedElement(new Tag("Water"), 1f)
			};
			elementConverter.outputElements = new ElementConverter.OutputElement[]
			{
				new ElementConverter.OutputElement(1.1f, SimHashes.Oxygen, 343.15f, false, false, (float)cellOffset.x, (float)cellOffset.y, 1f, byte.MaxValue, 0),
				new ElementConverter.OutputElement(0.055f, SimHashes.Hydrogen, 343.15f, false, false, (float)cellOffset.x, (float)cellOffset.y, 1f, byte.MaxValue, 0),
				new ElementConverter.OutputElement(0.3f, SimHashes.DirtyWater, 0f, false, true, (float)cellOffset.x, (float)cellOffset.y, 1f, byte.MaxValue, 0)
			};
			PassiveElementConsumer passiveElementConsumer = go.AddOrGet<PassiveElementConsumer>();
			passiveElementConsumer.elementToConsume = SimHashes.CarbonDioxide;
			passiveElementConsumer.consumptionRate = 2f;
			passiveElementConsumer.consumptionRadius = 6;
			passiveElementConsumer.showInStatusPanel = true;
			passiveElementConsumer.storeOnConsume = false;
			passiveElementConsumer.capacityKG = 4000f;
			passiveElementConsumer.isRequired = false;
			go.AddOrGet<KBatchedAnimController>().randomiseLoopedOffset = true;
			go.AddOrGet<AnimTileable>();
			Prioritizable.AddRef(go);
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
			go.AddOrGet<LogicOperationalController>();
			go.AddOrGetDef<PoweredActiveController.Def>();
		}

		public static string ID = "ElectrolyzerV2";

		public static string Name = "Electrolyzer V2";

		public static string Description = "A better Electrolyzer for your colony.";

		public static string Effect = string.Concat(new string[]
		{
			"Consumes ",
			UI.FormatAsLink("Water", "Water"),
			" and ",
			UI.FormatAsLink("Carbon Dioxide", "Carbon Dioxide"),
			" to turn into ",
			UI.FormatAsLink("Oxygen", "Oxygen"),
			" Emits a bit of ",
			UI.FormatAsLink("Hydrogen", "Hydrogen"),
			"."
		});

		public const float WATER2OXYGEN_RATIO = 2.5f;

		public const float OXYGEN_TEMPERATURE = 343.15f;

		private static readonly List<Storage.StoredItemModifier> PollutedWaterStorageModifiers = new List<Storage.StoredItemModifier>
		{
			Storage.StoredItemModifier.Hide,
			Storage.StoredItemModifier.Seal
		};
	}
}
