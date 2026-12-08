using System;
using System.Collections.Generic;
using TUNING;
using UnityEngine;

namespace EnergyBuildings
{
	public class LiquidGermScrubberConfig : IBuildingConfig
	{
		public override BuildingDef CreateBuildingDef()
		{
			int width = 3;
			int height = 4;
			string anim = "hexiliquidscrubber_kanim";
			int hitpoints = 100;
			float construction_time = 30f;
			float melting_point = 800f;
			BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef("LiquidScrubber", width, height, anim, hitpoints, construction_time, BUILDINGS.CONSTRUCTION_MASS_KG.TIER4, MATERIALS.ALL_METALS, melting_point, BuildLocationRule.OnFloor, BUILDINGS.DECOR.PENALTY.TIER2, NOISE_POLLUTION.NOISY.TIER3, 0.2f);
			buildingDef.RequiresPowerInput = true;
			buildingDef.EnergyConsumptionWhenActive = 300f;
			buildingDef.ExhaustKilowattsWhenActive = 0f;
			buildingDef.SelfHeatKilowattsWhenActive = 4f;
			buildingDef.InputConduitType = ConduitType.Liquid;
			buildingDef.OutputConduitType = ConduitType.Liquid;
			buildingDef.ViewMode = OverlayModes.LiquidConduits.ID;
			buildingDef.AudioCategory = "HollowMetal";
			buildingDef.PowerInputOffset = new CellOffset(1, 0);
			buildingDef.UtilityInputOffset = new CellOffset(-1, 3);
			buildingDef.UtilityOutputOffset = new CellOffset(-1, 1);
			buildingDef.PermittedRotations = PermittedRotations.FlipH;
			return buildingDef;
		}

		public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
		{
			go.GetComponent<KPrefabID>().AddTag(RoomConstraints.ConstraintTags.IndustrialMachinery, false);
			Storage storage = BuildingTemplates.CreateDefaultStorage(go, false);
			storage.SetDefaultStoredItemModifiers(Storage.StandardSealedStorage);
			storage.storageFilters = new List<Tag>
			{
				new Tag("BleachStone")
			};
			storage.capacityKg = 420f;
			go.AddOrGet<LiquidGermScrubber>();
			Prioritizable.AddRef(go);
			go.AddOrGet<GermScrubConverter>().SetStorage(storage);
			ConduitConsumer conduitConsumer = go.AddOrGet<ConduitConsumer>();
			conduitConsumer.conduitType = ConduitType.Liquid;
			conduitConsumer.consumptionRate = 10f;
			conduitConsumer.capacityKG = 20f;
			conduitConsumer.capacityTag = GameTags.Liquid;
			conduitConsumer.forceAlwaysSatisfied = true;
			conduitConsumer.wrongElementResult = ConduitConsumer.WrongElementResult.Dump;
			ManualDeliveryKG manualDeliveryKG = go.AddComponent<ManualDeliveryKG>();
			manualDeliveryKG.SetStorage(storage);
			manualDeliveryKG.RequestedItemTag = ElementLoader.FindElementByHash(SimHashes.BleachStone).tag;
			manualDeliveryKG.capacity = 400f;
			manualDeliveryKG.refillMass = 100f;
			manualDeliveryKG.choreTypeIDHash = Db.Get().ChoreTypes.FetchCritical.IdHash;
		}

		public override void DoPostConfigurePreview(BuildingDef def, GameObject go)
		{
			GeneratedBuildings.RegisterSingleLogicInputPort(go);
		}

		public override void DoPostConfigureUnderConstruction(GameObject go)
		{
			GeneratedBuildings.RegisterSingleLogicInputPort(go);
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
			GeneratedBuildings.RegisterSingleLogicInputPort(go);
			go.AddOrGet<LogicOperationalController>();
			go.AddOrGetDef<PoweredActiveController.Def>();
		}

		public const string ID = "LiquidScrubber";
	}
}