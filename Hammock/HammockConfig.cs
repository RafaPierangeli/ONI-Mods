using System;
using TUNING;
using UnityEngine;

namespace Hammock
{
	public class HammockConfig : IBuildingConfig
	{
		public override BuildingDef CreateBuildingDef()
		{
			
			int width = 4;
			int height = 2;
			string anim = "HammockBed_kanim";
			int hitpoints = 10;
			float construction_time = 10f;
			float[] tier = new float[]
			{
				BUILDINGS.CONSTRUCTION_MASS_KG.TIER3[0], 
				2f
				};
			string[] plastics = ["plastic", "BuildingFiber"];
			float melting_point = 1600f;
			BuildLocationRule build_location_rule = BuildLocationRule.OnFloor;
			EffectorValues none = NOISE_POLLUTION.NONE;
			BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(ID, width, height, anim, hitpoints, construction_time, tier, plastics, melting_point, build_location_rule, BUILDINGS.DECOR.BONUS.TIER3, none, 0.2f);
			buildingDef.Overheatable = false;
			buildingDef.AudioCategory = "Metal";
			return buildingDef;
		}

		public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
		{
			go.AddOrGet<LoopingSounds>();
			go.GetComponent<KPrefabID>().AddTag(RoomConstraints.ConstraintTags.BedType, false);
			go.GetComponent<KPrefabID>().AddTag(RoomConstraints.ConstraintTags.LuxuryBedType, false);
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
			go.GetComponent<KAnimControllerBase>().initialAnim = "off";
			Bed bed = go.AddOrGet<Bed>();
			bed.effects = new string[]
			{
				"LuxuryBedStamina",
				"BedHealth"
			};
			bed.workLayer = Grid.SceneLayer.BuildingFront;
			Sleepable sleepable = go.AddOrGet<Sleepable>();
			sleepable.overrideAnims = new KAnimFile[]
			{
				Assets.GetAnim("anim_sleep_bed_kanim")
			};
			sleepable.workLayer = Grid.SceneLayer.BuildingFront;
			if (DlcManager.IsContentSubscribed("DLC3_ID"))
		{
			DefragmentationZone defragmentationZone = go.AddOrGet<DefragmentationZone>();
			defragmentationZone.overrideAnims = new KAnimFile[]
			{
				Assets.GetAnim("anim_bionic_kanim")
			};
			defragmentationZone.workLayer = Grid.SceneLayer.BuildingFront;
		}
			go.AddOrGet<Ownable>().slotID = Db.Get().AssignableSlots.Bed.Id;
			go.AddOrGetDef<RocketUsageRestriction.Def>();
		}

        public const string ID = "HammockBed";
	}
}
