using TUNING;
using UnityEngine;

namespace DoubleBed
{
	internal class DoubleBedConfig : IBuildingConfig
	{
		public override BuildingDef CreateBuildingDef()
		{
			float[] tier = BUILDINGS.CONSTRUCTION_MASS_KG.TIER4;
			string[] raw_MINERALS = MATERIALS.RAW_MINERALS;
			EffectorValues none = BUILDINGS.DECOR.NONE;
			EffectorValues none2 = NOISE_POLLUTION.NONE;
			BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(DoubleBedConfig.ID, 2, 3, "doublebed_kanim", 10, 10f, tier, raw_MINERALS, 1600f, BuildLocationRule.OnFloor, BUILDINGS.DECOR.BONUS.TIER1, none2, 0.2f);
			buildingDef.Overheatable = false;
			buildingDef.AudioCategory = "Metal";
			return buildingDef;
		}

		public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
		{
			go.AddOrGet<LoopingSounds>();
			go.GetComponent<KPrefabID>().AddTag(RoomConstraints.ConstraintTags.BedType, false);
			go.GetComponent<KPrefabID>().AddTag(DoubleCotConstraints.DoubleCotBed, false);
		}


		public override void DoPostConfigureComplete(GameObject go)
	{
		go.GetComponent<KAnimControllerBase>().initialAnim = "working_loop";
		//go.AddOrGet<Ownable>().tintWhenUnassigned = false;
		DoubleBed bed = go.AddOrGet<DoubleBed>();
		bed.effects = new string[]
		{
			DoubleCotEffects.BED_STAMINA_ID,
			"BedHealth"
		};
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

		//go.AddOrGetDef<RocketUsageRestriction.Def>();
	}

		public static string ID = "DoubleBed";

	}
}
