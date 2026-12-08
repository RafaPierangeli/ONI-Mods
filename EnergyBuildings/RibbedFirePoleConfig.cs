using System;
using TUNING;
using UnityEngine;

namespace EnergyBuildings
{
public class RibbedFirePoleConfig : IBuildingConfig
{
	public override BuildingDef CreateBuildingDef()
	{
		int width = 1;
		int height = 1;
		string anim = "ribbed_firepole_kanim";
		int hitpoints = 10;
		float construction_time = 15f;
        float[] construction_mass = new float[]
			{
				25f,
				25f,
                5f
			};
			string[] construction_materials = new string[]
			{
				"Steel",
				"Plastic",
                "MilkFat"
			};
		float melting_point = 1600f;
		BuildLocationRule build_location_rule = BuildLocationRule.Anywhere;
		EffectorValues none = NOISE_POLLUTION.NONE;
		BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(ID, width, height, anim, hitpoints, construction_time, construction_mass, construction_materials, melting_point, build_location_rule, BUILDINGS.DECOR.BONUS.TIER1, none, 0.2f);
		BuildingTemplates.CreateLadderDef(buildingDef);
		buildingDef.Floodable = false;
		buildingDef.Overheatable = false;
		buildingDef.Entombable = false;
		buildingDef.AudioCategory = "Metal";
		buildingDef.AudioSize = "small";
		buildingDef.BaseTimeUntilRepair = -1f;
		buildingDef.DragBuild = true;
		return buildingDef;
	}

	public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
	{
		GeneratedBuildings.MakeBuildingAlwaysOperational(go);
		Ladder ladder = go.AddOrGet<Ladder>();
		ladder.isPole = true;
		ladder.upwardsMovementSpeedMultiplier = 1.25f;
		ladder.downwardsMovementSpeedMultiplier = 2f;
		go.AddOrGet<AnimTileable>();
	}

	public override void DoPostConfigureComplete(GameObject go)
	{
	}

	public const string ID = "RibbedFirePole";
}
}