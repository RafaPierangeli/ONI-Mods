using System.Collections.Generic;
using TUNING;
using UnityEngine;

namespace TransparentDoor
{
	internal class TransparentDoorPneumaticConfig : IBuildingConfig
	{
		public override BuildingDef CreateBuildingDef()
		{
			int width = 1;
			int height = 2;
			string anim = "glass_door_internal_kanim";
			int hitpoints = 30;
			float construction_time = 10f;
			float[] construction_mass = new float[]
			{
				TUNING.BUILDINGS.CONSTRUCTION_MASS_KG.TIER3[0],
				50f,
				TUNING.BUILDINGS.CONSTRUCTION_MASS_KG.TIER3[0]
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
			//buildingDef.BlockTileIsTransparent = true;
			buildingDef.Entombable = true;
			buildingDef.Floodable = false;
			buildingDef.IsFoundation = false;
			buildingDef.AudioCategory = "Metal";
			buildingDef.PermittedRotations = PermittedRotations.R90;
			buildingDef.ForegroundLayer = Grid.SceneLayer.InteriorWall;
			buildingDef.LogicInputPorts = DoorConfig.CreateSingleInputPortList(new CellOffset(0, 0));
			SoundEventVolumeCache.instance.AddVolume("glassdoor_kanim", "Open_DoorInternal", NOISE_POLLUTION.NONE);
			SoundEventVolumeCache.instance.AddVolume("glassdoor_kanim", "Close_DoorInternal", NOISE_POLLUTION.NONE);
			return buildingDef;
		}

		public static List<LogicPorts.Port> CreateSingleInputPortList(CellOffset offset)
	{
		return new List<LogicPorts.Port>
		{
			LogicPorts.Port.InputPort(Door.OPEN_CLOSE_PORT_ID, offset, STRINGS.BUILDINGS.PREFABS.DOOR.LOGIC_OPEN, STRINGS.BUILDINGS.PREFABS.DOOR.LOGIC_OPEN_ACTIVE, STRINGS.BUILDINGS.PREFABS.DOOR.LOGIC_OPEN_INACTIVE, false, false)
		};
	}

		public override void DoPostConfigureComplete(GameObject go)
		{
			Door door = go.AddOrGet<Door>();
			door.unpoweredAnimSpeed = 1f;
			door.doorType = Door.DoorType.Internal;
			door.doorClosingSoundEventName = "Open_DoorInternal";
			door.doorOpeningSoundEventName = "Close_DoorInternal";
			go.AddOrGet<AccessControl>().controlEnabled = true;
			go.AddOrGet<CopyBuildingSettings>().copyGroupTag = GameTags.Door;
			go.AddOrGet<Workable>().workTime = 3f;
			go.GetComponent<KBatchedAnimController>().initialAnim = "closed";
			go.AddOrGet<ZoneTile>();
			go.AddOrGet<KBoxCollider2D>();
			Prioritizable.AddRef(go);
			UnityEngine.Object.DestroyImmediate(go.GetComponent<BuildingEnabledButton>());
			
		}

		public override void DoPostConfigureUnderConstruction(GameObject go)
	{
		go.AddTag(GameTags.NoCreatureIdling);
	}

		public const string ID = "TransparentPneumaticDoor";

	
	}
}
