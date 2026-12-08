using System;
using STRINGS;
using TUNING;
using UnityEngine;

namespace EnergyBuildings
{
	public class LargeBatteryConfig : BaseBatteryConfig
	{
		public override BuildingDef CreateBuildingDef()
		{
			LargeBatteryBalanceProfile lbCurrentProfile = EnergyBuildingsOptions.LBCurrentProfile;

			float[] construction_mass = new float[]
			{
				lbCurrentProfile.LBMassKg,
			};



			BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef("LargeBattery", 2, 3, "batterylg_kanim", 100, 30f, construction_mass, MATERIALS.REFINED_METALS, 3200f, BuildLocationRule.OnFloor, new EffectorValues
			{
				amount = -20,
				radius = 5
			}, NOISE_POLLUTION.NOISY.TIER3, 0.2f);
			buildingDef.Floodable = true;
			buildingDef.Overheatable = true;
			buildingDef.AudioCategory = "Metal";
			buildingDef.RequiresPowerOutput = true;
			buildingDef.UseWhitePowerOutputConnectorColour = true;
			buildingDef.PowerInputOffset = new CellOffset(0, 0);
			buildingDef.SelfHeatKilowattsWhenActive = lbCurrentProfile.LBSelfHeatKilowatts;
			buildingDef.AudioSize = "large";
			SoundEventVolumeCache.instance.AddVolume("batterylg_kanim", "Battery_rattle", NOISE_POLLUTION.NOISY.TIER3);
			buildingDef.BaseTimeUntilRepair = -1f;
			buildingDef.ViewMode = OverlayModes.Power.ID;
			buildingDef.SceneLayer = Grid.SceneLayer.BuildingFront;
			buildingDef.DefaultAnimState = "off";
			buildingDef.Breakable = true;
			buildingDef.AddSearchTerms(SEARCH_TERMS.POWER);
			return buildingDef;
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
			LargeBatteryBalanceProfile lbCurrentProfile = EnergyBuildingsOptions.LBCurrentProfile;
			Battery battery = go.AddOrGet<Battery>();
			battery.capacity = lbCurrentProfile.LBJoulesCapacity;
			battery.joulesLostPerSecond = lbCurrentProfile.LBJoulesLostPerSecond;
			base.DoPostConfigureComplete(go);
		}

		public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
		{
			base.ConfigureBuildingTemplate(go, prefab_tag);
			go.GetComponent<KPrefabID>().AddTag(RoomConstraints.ConstraintTags.PowerBuilding, false);
		}

		public const string Id = "LargeBattery";

	}
}
