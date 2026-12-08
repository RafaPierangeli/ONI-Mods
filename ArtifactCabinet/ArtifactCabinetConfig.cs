using System.Collections.Generic;
using TUNING;
using UnityEngine;

namespace ArtifactCabinet
{
	public class ArtifactCabinetConfig : IBuildingConfig
	{
		public const string ID = "ArtifactCabinet";

		public override BuildingDef CreateBuildingDef()
		{
			BuildingDef def = BuildingTemplates.CreateBuildingDef(
				id: ID,
				width: 2,
				height: 3,
				anim: "artifact_cabinet_kanim",
				hitpoints: 100,
				construction_time: 120f,
				construction_mass: BUILDINGS.CONSTRUCTION_MASS_KG.TIER4,
				construction_materials: MATERIALS.RAW_MINERALS,
				melting_point: 1600f,
				build_location_rule: BuildLocationRule.OnFloor,
				decor: BUILDINGS.DECOR.BONUS.TIER4,
				noise: NOISE_POLLUTION.NONE);

			def.AudioCategory = "Metal";
			def.Floodable = false;
			return def;
		}

		public override void DoPostConfigureComplete(GameObject go)
		{

			Storage storage = go.AddOrGet<Storage>();
			storage.capacityKg = 2500f;
			storage.showInUI = true;
			storage.showDescriptor = true;
			storage.allowItemRemoval = true;
			storage.storageFullMargin = STORAGE.STORAGE_LOCKER_FILLED_MARGIN;
			storage.showCapacityStatusItem = true;
			storage.showCapacityAsMainStatus = true;
			storage.fetchCategory = Storage.FetchCategory.GeneralStorage;

			storage.storageFilters = new List<Tag> { GameTags.MiscPickupable };

			go.AddOrGet<CopyBuildingSettings>().copyGroupTag = GameTags.StorageLocker;
			go.AddOrGet<TreeFilterable>();
			go.AddOrGet<ArtifactCabinet>();
			go.AddOrGet<DropAllWorkable>();
			go.AddOrGet<UserNameable>();
			go.AddOrGetDef<StorageController.Def>();
			Prioritizable.AddRef(go);
		}
	}
}