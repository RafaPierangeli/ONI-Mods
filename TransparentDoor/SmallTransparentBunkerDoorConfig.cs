using System;
using System.Reflection;
using STRINGS;
using TUNING;
using UnityEngine;

namespace TransparentDoor
{
	internal class SmallTransparentBunkerDoorConfig : IBuildingConfig
	{
		public static object GetInstanceAttr(Type type, object instance, string fieldName)
		{
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			return type.GetField(fieldName, bindingAttr).GetValue(instance);
		}

		public override BuildingDef CreateBuildingDef()
		{
			int width = 3;
			int height = 1;
			string anim = "glassdoor_bunker_1x3_kanim";
			int hitpoints = 1000;
			float construction_time = 90f;
			float[] construction_mass = new float[]
			{
				TUNING.BUILDINGS.CONSTRUCTION_MASS_KG.TIER3[0] * 0.75f,
				30f,
				300f
			};
			string[] construction_materials = new string[]
			{
				"Glasses",
				"Plastic",
				SimHashes.Steel.ToString()
			};
			float melting_point = 1600f;
			BuildLocationRule build_location_rule = BuildLocationRule.Tile;
			EffectorValues none = NOISE_POLLUTION.NONE;
			BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(ID, width, height, anim, hitpoints, construction_time, construction_mass, construction_materials, melting_point, build_location_rule, TUNING.BUILDINGS.DECOR.NONE, none, 1f);
			buildingDef.RequiresPowerInput = true;
			buildingDef.EnergyConsumptionWhenActive = 60f;
			buildingDef.OverheatTemperature = 1273.15f;
			buildingDef.Entombable = false;
			buildingDef.IsFoundation = true;
			buildingDef.AudioCategory = "Metal";
			buildingDef.BlockTileIsTransparent = true;
			buildingDef.PermittedRotations = PermittedRotations.R360;
			buildingDef.SceneLayer = Grid.SceneLayer.TileMain;
			buildingDef.ForegroundLayer = Grid.SceneLayer.InteriorWall;
			buildingDef.TileLayer = ObjectLayer.FoundationTile;
			buildingDef.ViewMode = OverlayModes.Power.ID;
            buildingDef.PowerInputOffset = new CellOffset(-1, 0);
			buildingDef.LogicInputPorts = DoorConfig.CreateSingleInputPortList(new CellOffset(-1, 0));
			SoundEventVolumeCache.instance.AddVolume("door_internal_kanim", "Open_DoorInternal", NOISE_POLLUTION.NOISY.TIER2);
			SoundEventVolumeCache.instance.AddVolume("door_internal_kanim", "Close_DoorInternal", NOISE_POLLUTION.NOISY.TIER2);
			return buildingDef;
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
			Door door = go.AddOrGet<Door>();
			door.unpoweredAnimSpeed = 0.01f;
			door.poweredAnimSpeed = 0.3f;
			door.hasComplexUserControls = true;
			door.allowAutoControl = false;
			door.doorOpeningSoundEventName = "BunkerDoor_opening";
			door.doorClosingSoundEventName = "BunkerDoor_closing";
			door.verticalOrientation = Orientation.R90;
			go.AddOrGet<Workable>().workTime = 1.5f;
			KBatchedAnimController component = go.GetComponent<KBatchedAnimController>();
			component.initialAnim = "closed";
			component.visibilityType = KAnimControllerBase.VisibilityType.OffscreenUpdate;
			// component.animWidth = 0.75f;
			// component.animHeight = 1f;
			go.AddOrGet<ZoneTile>();
			go.AddOrGet<KBoxCollider2D>();
			Prioritizable.AddRef(go);
			UnityEngine.Object.DestroyImmediate(go.GetComponent<BuildingEnabledButton>());
			go.GetComponent<KPrefabID>().AddTag(GameTags.Bunker, false);
		}

		// public override void DoPostConfigurePreview(BuildingDef def, GameObject go)
		// {
		// 	KBatchedAnimController component = go.GetComponent<KBatchedAnimController>();
		// 	component.animWidth = 0.75f;
		// 	component.animHeight = 1f;
		// }

		// public override void DoPostConfigureUnderConstruction(GameObject go)
		// {
		// 	KBatchedAnimController component = go.GetComponent<KBatchedAnimController>();
		// 	component.animWidth = 0.75f;
		// 	component.animHeight = 1f;
		// }

		public const string ID = "SmallTransparentBunkerDoor";

	}
}
