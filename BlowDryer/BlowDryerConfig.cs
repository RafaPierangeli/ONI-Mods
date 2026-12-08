using System;
using TUNING;
using UnityEngine;


namespace BlowDryer
{
public class BlowDryerConfig : IBuildingConfig
{
	public override BuildingDef CreateBuildingDef()
	{
		string id = "BlowDryer";
		int width = 2;
		int height = 2;
		string anim = "blow_dryer_kanim";
		int hitpoints = 30;
		float construction_time = 30f;
		string[] metals = MATERIALS.ALL_METALS;
		EffectorValues tieR0 = NOISE_POLLUTION.NOISY.TIER0;
		BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(id, width, height, anim, hitpoints, construction_time, BUILDINGS.CONSTRUCTION_MASS_KG.TIER4, metals, 1600f, BuildLocationRule.OnFloor, BUILDINGS.DECOR.BONUS.TIER1, tieR0, 0.2f);
		buildingDef.RequiresPowerInput = true;
		buildingDef.EnergyConsumptionWhenActive = 240f;
		buildingDef.SelfHeatKilowattsWhenActive = 0.5f;
		buildingDef.AudioCategory = "Metal";
		buildingDef.PermittedRotations = PermittedRotations.FlipH;
		return buildingDef;
	}

	public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
	{
		BlowDryer blowDryer = go.AddOrGet<BlowDryer>();
		go.AddOrGet<DirectionControl>();
		BlowDryer.Work work = go.AddOrGet<BlowDryer.Work>();
		 //work.SetOffsets(new CellOffset[] { new CellOffset(-2, 0) });
		work.overrideAnims = new KAnimFile[]
		{
			Assets.GetAnim("anim_interacts_shower_kanim")
		};
		work.workTime = 5f;
		work.trackUses = true;
	}

	public override void DoPostConfigureComplete(GameObject go)
	{
		go.AddOrGet<EnergyConsumer>();
		go.AddOrGet<LoopingSounds>();
	}

	public const string ID = "BlowDryer";

	public const float WORK_TIME = 5f;
}
}