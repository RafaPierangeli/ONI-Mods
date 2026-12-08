using System;
using STRINGS;
using TUNING;
using UnityEngine;

namespace TransparentDoor
{
	internal class TinyTransparentDoorConfig : IBuildingConfig
	{
		public override BuildingDef CreateBuildingDef()
		{
			int width = 1;
			int height = 1;
			string anim = "tiny_glass_pressure_door_kanim";
			int hitpoints = 30;
			float construction_time = 30f;
			float[] construction_mass = new float[]
			{
				TUNING.BUILDINGS.CONSTRUCTION_MASS_KG.TIER3[0] / 2f,
				25f,
				TUNING.BUILDINGS.CONSTRUCTION_MASS_KG.TIER3[0] / 2f
			};
			string[] construction_materials = new string[]
			{
				"Glasses",
				"Plastic",
				"RefinedMetal"
			};
			float melting_point = 1600f;
			BuildLocationRule build_location_rule = BuildLocationRule.Tile;
			EffectorValues none = NOISE_POLLUTION.NONE;
			BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(ID, width, height, anim, hitpoints, construction_time, construction_mass, construction_materials, melting_point, build_location_rule, TUNING.BUILDINGS.DECOR.BONUS.TIER1, none, 1f);
			buildingDef.Overheatable = false;
			buildingDef.RequiresPowerInput = true;
			buildingDef.EnergyConsumptionWhenActive = 60f;
			buildingDef.BlockTileIsTransparent = true;
			buildingDef.Floodable = false;
			buildingDef.Entombable = false;
			buildingDef.IsFoundation = true;
			buildingDef.ViewMode = OverlayModes.Power.ID;
			buildingDef.TileLayer = ObjectLayer.FoundationTile;
			buildingDef.AudioCategory = "Metal";
			buildingDef.PermittedRotations = PermittedRotations.R360;
			buildingDef.SceneLayer = Grid.SceneLayer.TileMain;
			buildingDef.ForegroundLayer = Grid.SceneLayer.InteriorWall;
			buildingDef.LogicInputPorts = DoorConfig.CreateSingleInputPortList(new CellOffset(0, 0));
			SoundEventVolumeCache.instance.AddVolume("glassdoor_kanim", "Open_DoorPressure", NOISE_POLLUTION.NONE);
			SoundEventVolumeCache.instance.AddVolume("glassdoor_kanim", "Close_DoorPressure", NOISE_POLLUTION.NONE);
			return buildingDef;
		}

		public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
		{
			SimCellOccupier simCellOccupier = go.AddOrGet<SimCellOccupier>();
			simCellOccupier.doReplaceElement = false;   // NÃO substitui o elemento da célula
			simCellOccupier.setTransparent = true;      // deixa a luz passar
			//simCellOccupier.setGasImpermeable = true;   // segura o gás
			//simCellOccupier.setLiquidImpermeable = true; // segura o líquido
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
			Door door = go.AddOrGet<Door>();
			door.hasComplexUserControls = true;
			door.unpoweredAnimSpeed = 0.65f;
			door.poweredAnimSpeed = 5f;
			door.doorClosingSoundEventName = "MechanizedAirlock_closing";
			door.doorOpeningSoundEventName = "MechanizedAirlock_opening";
			go.AddOrGet<ZoneTile>();
			go.AddOrGet<AccessControl>();
			go.AddOrGet<KBoxCollider2D>();
			Prioritizable.AddRef(go);
			go.AddOrGet<CopyBuildingSettings>().copyGroupTag = GameTags.Door;
			go.AddOrGet<Workable>().workTime = 5f;
			UnityEngine.Object.DestroyImmediate(go.GetComponent<BuildingEnabledButton>());
			go.GetComponent<AccessControl>().controlEnabled = true;
			KBatchedAnimController component = go.GetComponent<KBatchedAnimController>();
			component.initialAnim = "closed";
		}

		public const string ID = "TinyTransparentDoor";

	}
}
