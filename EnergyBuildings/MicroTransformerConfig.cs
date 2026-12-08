using System;
using TUNING;
using UnityEngine;

namespace EnergyBuildings
{
	public class MicroTransformerConfig : IBuildingConfig
	{
		public override BuildingDef CreateBuildingDef()
		{
			BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef("MicroTransformer", 2, 1, "micro_transformer_kanim", 100, 3f, BUILDINGS.CONSTRUCTION_MASS_KG.TIER2, MATERIALS.ALL_METALS, 1600f, BuildLocationRule.Anywhere, BUILDINGS.DECOR.PENALTY.TIER1, NOISE_POLLUTION.NOISY.TIER0, 0.2f);
			buildingDef.RequiresPowerInput = true;
			buildingDef.RequiresPowerOutput = true;
			buildingDef.PowerInputOffset = new CellOffset(0, 0);
			buildingDef.PowerOutputOffset = new CellOffset(1, 0);
			buildingDef.ElectricalArrowOffset = new CellOffset(1, 0);
			buildingDef.ExhaustKilowattsWhenActive = 0f;
			buildingDef.SelfHeatKilowattsWhenActive = 0.5f;
			buildingDef.ViewMode = OverlayModes.Power.ID;
			buildingDef.Entombable = true;
			buildingDef.GeneratorWattageRating = 1000f;
			buildingDef.GeneratorBaseCapacity = 1000f;
			buildingDef.PermittedRotations = PermittedRotations.R360;
			return buildingDef;
		}

		public override void ConfigureBuildingTemplate(GameObject go, Tag prefabTag)
		{
			go.GetComponent<KPrefabID>().AddTag(RoomConstraints.ConstraintTags.IndustrialMachinery, false);
			BuildingDef def = go.GetComponent<Building>().Def;
			Battery battery = go.AddOrGet<Battery>();
			battery.powerSortOrder = 1000;
			battery.capacity = def.GeneratorWattageRating;
			battery.chargeWattage = def.GeneratorWattageRating;
			go.AddComponent<PowerTransformer>().powerDistributionOrder = 9;
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
			UnityEngine.Object.DestroyImmediate(go.GetComponent<EnergyConsumer>());
			go.AddOrGetDef<PoweredActiveController.Def>();
		}

		public const string Id = "MicroTransformer";
	}
}
