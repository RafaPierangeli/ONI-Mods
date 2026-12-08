using System;
using System.Collections.Generic;
using STRINGS;
using TUNING;
using UnityEngine;

namespace EnergyBuildings
{
	public class BCSmartBatteryConfig : BaseBatteryConfig
	{
		public override BuildingDef CreateBuildingDef()
		{
			EnergyBuildingsBalanceProfile currentProfile = EnergyBuildingsOptions.CurrentProfile;
			float[] construction_mass = new float[]
			{
				currentProfile.SteelMassKg,
				currentProfile.PlasticMassKg,
				currentProfile.GlassMassKg
			};
			string[] construction_materials = new string[]
			{
				SimHashes.Steel.ToString(),
				"Plastic",
				"Glasses"
			};
			EffectorValues tier = NOISE_POLLUTION.NOISY.TIER1;
			BuildingDef buildingDef = base.CreateBuildingDef(ID, 2, 2, 30, "bcsmartbattery_kanim", 60f, construction_mass, construction_materials, 800f, 0f, currentProfile.SelfHeatKilowatts, TUNING.BUILDINGS.DECOR.PENALTY.TIER2, tier);
			buildingDef.LogicOutputPorts = new List<LogicPorts.Port>
			{
				LogicPorts.Port.OutputPort(BatterySmart.PORT_ID, new CellOffset(0, 0), STRINGS.BUILDINGS.PREFABS.LARGESMARTBATTERY.LOGIC_PORT, STRINGS.BUILDINGS.PREFABS.LARGESMARTBATTERY.LOGIC_PORT_ACTIVE, STRINGS.BUILDINGS.PREFABS.LARGESMARTBATTERY.LOGIC_PORT_INACTIVE, true, false)
			};
			return buildingDef;
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
			EnergyBuildingsBalanceProfile currentProfile = EnergyBuildingsOptions.CurrentProfile;
			BatterySmart batterySmart = go.AddOrGet<BatterySmart>();
			batterySmart.capacity = currentProfile.JoulesCapacity;
			batterySmart.joulesLostPerSecond = currentProfile.JoulesLostPerSecond;
			batterySmart.powerSortOrder = 1000;
			base.DoPostConfigureComplete(go);
		}

		public const string ID = "LargeSmartBattery";


		private const string Anim = "bcsmartbattery_kanim";

		private const int Width = 2;

		private const int Height = 2;

		private const int Hitpoints = 30;

		private const float ConstructionTime = 60f;

		private const float MeltingPoint = 800f;

		private const float ExhaustTemperatureActive = 0f;

		private const float CapacityJoules = 100000f;

		private const int PowerSortOrder = 1000;
	}
}
