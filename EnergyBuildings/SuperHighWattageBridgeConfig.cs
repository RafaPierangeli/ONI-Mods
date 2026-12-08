using System;
using STRINGS;
using TUNING;
using UnityEngine;

namespace EnergyBuildings
{
public class SuperHighWattageBridgeConfig : WireBridgeHighWattageConfig
{
	protected override string GetID()
	{
		return "SuperHighWattageBridge";
	}

	public override BuildingDef CreateBuildingDef()
	{

		SuperHighWattageHireBalanceProfile wireCurrentProfile = EnergyBuildingsOptions.WireCurrentProfile;
		float[] SUPERHIGH_WIRE_MASS_KG = [
			wireCurrentProfile.CeramicMassKg,
			wireCurrentProfile.HighCondutorMassKg,
			wireCurrentProfile.PlasticMassKg
		];

		string[] SUPERHIGH_WIRE_MATERIALS = [SimHashes.Ceramic.ToString(), WirePatchs.CONDUCTOR, TUNING.MATERIALS.PLASTIC];

		BuildingDef buildingDef = base.CreateBuildingDef();
		buildingDef.AnimFiles = new KAnimFile[]
		{
			Assets.GetAnim("SuperHighWattageBridge_kanim")
		};
		buildingDef.Mass = SUPERHIGH_WIRE_MASS_KG;
		buildingDef.MaterialCategory = SUPERHIGH_WIRE_MATERIALS;
		buildingDef.SceneLayer = Grid.SceneLayer.WireBridges;
		buildingDef.ForegroundLayer = Grid.SceneLayer.TileMain;
		GeneratedBuildings.RegisterWithOverlay(OverlayScreen.WireIDs, "SuperHighWattageBridge");
		buildingDef.AddSearchTerms(SEARCH_TERMS.POWER);
		buildingDef.AddSearchTerms(SEARCH_TERMS.WIRE);
		return buildingDef;
	}

	protected override WireUtilityNetworkLink AddNetworkLink(GameObject go)
	{
		WireUtilityNetworkLink wireUtilityNetworkLink = base.AddNetworkLink(go);
		wireUtilityNetworkLink.maxWattageRating = Wire.WattageRating.Max500;
		return wireUtilityNetworkLink;
	}

	public override void DoPostConfigureUnderConstruction(GameObject go)
	{
		base.DoPostConfigureUnderConstruction(go);
		go.GetComponent<Constructable>().requiredSkillPerk = Db.Get().SkillPerks.CanPowerTinker.Id;
	}

	public new const string ID = "SuperHighWattageBridge";
}
}
