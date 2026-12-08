using System;
using EnergyBuildings;
using TUNING;
using UnityEngine;

public class SuperHighWattageWireConfig : BaseWireConfig
{
	public override BuildingDef CreateBuildingDef()
	{
        SuperHighWattageHireBalanceProfile wireCurrentProfile = EnergyBuildingsOptions.WireCurrentProfile;
		float[] SUPERHIGH_WIRE_MASS_KG = [
			wireCurrentProfile.CeramicMassKg,
			wireCurrentProfile.HighCondutorMassKg,
			wireCurrentProfile.PlasticMassKg
		];
		string[] SUPERHIGH_WIRE_MATERIALS = [SimHashes.Ceramic.ToString(), WirePatchs.CONDUCTOR, TUNING.MATERIALS.PLASTIC];
		string anim = "super_high_wire_wattage_kanim";
		float construction_time = 3f;
		float insulation = 0.05f;
		EffectorValues none = NOISE_POLLUTION.NONE;
		BuildingDef buildingDef = base.CreateBuildingDef(ID, anim, construction_time, SUPERHIGH_WIRE_MASS_KG, insulation, BUILDINGS.DECOR.PENALTY.TIER3, none);
		buildingDef.MaterialCategory = SUPERHIGH_WIRE_MATERIALS;
		buildingDef.BuildLocationRule = BuildLocationRule.NotInTiles;
		return buildingDef;
	}

	public override void DoPostConfigureComplete(GameObject go)
	{
		base.DoPostConfigureComplete(Wire.WattageRating.Max500, go);
	}

	public override void DoPostConfigureUnderConstruction(GameObject go)
	{
		base.DoPostConfigureUnderConstruction(go);
		go.GetComponent<Constructable>().requiredSkillPerk = Db.Get().SkillPerks.CanPowerTinker.Id;
	}

	public const string ID = "SuperHighWattageWire";
}