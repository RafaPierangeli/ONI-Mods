using System;
using System.Collections.Generic;
using STRINGS;
using TUNING;
using UnityEngine;

namespace PowerSensor
{
	// Token: 0x02000003 RID: 3
	internal class PowerSensorProductionConfig : IBuildingConfig
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002418 File Offset: 0x00000618
		public override BuildingDef CreateBuildingDef()
		{
			BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(PowerSensorProductionConfig.Id, 1, 1, "wattage_sensor_kanim", 30, 30f, TUNING.BUILDINGS.CONSTRUCTION_MASS_KG.TIER1, MATERIALS.REFINED_METALS, 1600f, BuildLocationRule.Anywhere, TUNING.BUILDINGS.DECOR.PENALTY.TIER0, NOISE_POLLUTION.NONE, 0.2f);
			buildingDef.RequiresPowerOutput = true;
			buildingDef.UseWhitePowerOutputConnectorColour = true;
			buildingDef.EnergyConsumptionWhenActive = 0f;
			buildingDef.Overheatable = false;
			buildingDef.Floodable = false;
			buildingDef.Entombable = false;
			buildingDef.ViewMode = OverlayModes.Logic.ID;
			buildingDef.AudioCategory = "Metal";
			buildingDef.SceneLayer = Grid.SceneLayer.Building;
			List<LogicPorts.Port> list = new List<LogicPorts.Port>();
			LogicPorts.Port item = LogicPorts.Port.OutputPort(LogicSwitch.PORT_ID, new CellOffset(0, 0), PowerSensorProductionConfig.LOGIC_PORT, PowerSensorProductionConfig.LOGIC_PORT_ACTIVE, PowerSensorProductionConfig.LOGIC_PORT_INACTIVE, true, false);
			list.Add(item);
			buildingDef.LogicOutputPorts = list;
			SoundEventVolumeCache.instance.AddVolume("wattage_sensor_kanim", "PowerSwitch_on", NOISE_POLLUTION.NOISY.TIER3);
			SoundEventVolumeCache.instance.AddVolume("wattage_sensor_kanim", "PowerSwitch_off", NOISE_POLLUTION.NOISY.TIER3);
			GeneratedBuildings.RegisterWithOverlay(OverlayModes.Logic.HighlightItemIDs, PowerSensorProductionConfig.Id);
			return buildingDef;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002072 File Offset: 0x00000272
		public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
		{
			base.ConfigureBuildingTemplate(go, prefab_tag);
			GeneratedBuildings.MakeBuildingAlwaysOperational(go);
		}

		public override void DoPostConfigurePreview(BuildingDef def, GameObject go)
		{
		}

		public override void DoPostConfigureUnderConstruction(GameObject go)
		{
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
			PowerSensorProduction powerSensorProduction = go.AddOrGet<PowerSensorProduction>();
			powerSensorProduction.ActivateAboveThreshold = true;
			powerSensorProduction.manuallyControlled = false;
			go.GetComponent<KPrefabID>().AddTag(GameTags.OverlayInFrontOfConduits, false);
		}

		// Token: 0x04000003 RID: 3
		public static string Id = "PowerSensorProduction";

		// Token: 0x04000004 RID: 4
		public const string DisplayName = "Power Production Sensor";

		// Token: 0x04000005 RID: 5
		public const string Description = "Measures the power produced on the connected circuit.";

		// Token: 0x04000006 RID: 6
		public static string Effect = string.Concat(new string[]
		{
			"Becomes ",
			UI.FormatAsLink("Active", "LOGIC"),
			" or on ",
			UI.FormatAsLink("Standby", "LOGIC"),
			" depending on the power produced."
		});

		// Token: 0x04000007 RID: 7
		public static string LOGIC_PORT = "Produced " + UI.FormatAsLink("Wattage", "POWER");

		// Token: 0x04000008 RID: 8
		public static string LOGIC_PORT_ACTIVE = string.Concat(new string[]
		{
			"Sends a ",
			UI.FormatAsAutomationState("Green Signal", UI.AutomationState.Active),
			" if current ",
			UI.FormatAsLink("Wattage", "POWER"),
			" is within the selected range"
		});

		// Token: 0x04000009 RID: 9
		public static string LOGIC_PORT_INACTIVE = "Otherwise, sends a " + UI.FormatAsAutomationState("Red Signal", UI.AutomationState.Standby);
	}
}
