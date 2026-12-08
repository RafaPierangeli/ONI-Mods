using System;
using TUNING;
using UnityEngine;

namespace EnergyBuildings
{
	internal class WallLampConfig : IBuildingConfig
	{
		public override BuildingDef CreateBuildingDef()
		{
			float[] construction_mass = new float[]
			{
				40f,
				10f
			};
			string[] construction_materials = new string[]
			{
				"RefinedMetal",
				"Glasses"
			};
			EffectorValues none = NOISE_POLLUTION.NONE;
			EffectorValues tier = BUILDINGS.DECOR.BONUS.TIER0;
			EffectorValues noise = none;
			BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(ID, 1, 1, "walllamp_kanim", 10, 10f, construction_mass, construction_materials, 800f, BuildLocationRule.NotInTiles, tier, noise, 0.2f);
			buildingDef.RequiresPowerInput = true;
			buildingDef.EnergyConsumptionWhenActive = 10f;
			buildingDef.SelfHeatKilowattsWhenActive = 0.5f;
			buildingDef.ViewMode = OverlayModes.Light.ID;
			buildingDef.AudioCategory = "Metal";
			buildingDef.AudioSize = "small";
			buildingDef.Floodable = false;
			return buildingDef;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00008D14 File Offset: 0x00006F14
		public override void DoPostConfigurePreview(BuildingDef def, GameObject go)
		{
			LightShapePreview lightShapePreview = go.AddComponent<LightShapePreview>();
			lightShapePreview.lux = 1800;
			lightShapePreview.radius = 4f;
			lightShapePreview.shape = global::LightShape.Circle;
			lightShapePreview.offset = new CellOffset((int)def.BuildingComplete.GetComponent<Light2D>().Offset.x, (int)def.BuildingComplete.GetComponent<Light2D>().Offset.y);
		}

		public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
		{
			BuildingConfigManager.Instance.IgnoreDefaultKComponent(typeof(RequiresFoundation), prefab_tag);
			go.GetComponent<KPrefabID>().AddTag(GameTags.LightSource, false);
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
			go.AddOrGet<EnergyConsumer>();
			go.AddOrGet<LoopingSounds>();
			Light2D light2D = go.AddOrGet<Light2D>();
			light2D.overlayColour = LIGHT2D.FLOORLAMP_OVERLAYCOLOR;
			light2D.Offset = new Vector2(0f, 0.5f);
			light2D.Color = LIGHT2D.FLOORLAMP_COLOR;
			light2D.Range = 4f;
			light2D.Angle = 0f;
			light2D.Direction = LIGHT2D.FLOORLAMP_DIRECTION;
			light2D.Lux = 1800;
			light2D.shape = global::LightShape.Circle;
			light2D.drawOverlay = true;
			go.AddOrGetDef<LightController.Def>();
		}

		// Token: 0x040000CE RID: 206
		public const string ID = "WallLamp";
	}
}
