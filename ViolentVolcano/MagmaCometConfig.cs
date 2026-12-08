using System;
using UnityEngine;

namespace ViolentVolcano
{
	public class MagmaCometConfig : IEntityConfig
	{
		public string[] GetDlcIds()
		{
			return null;
		}

		public GameObject CreatePrefab()
		{
			GameObject gameObject = EntityTemplates.CreateEntity(MagmaCometConfig.ID, STRINGS.UI.SPACEDESTINATIONS.COMETS.MAGMACOMET.NAME, true);
			gameObject.AddOrGet<SaveLoadRoot>();
			gameObject.AddOrGet<LoopingSounds>();
			Comet comet = gameObject.AddOrGet<Comet>();
			comet.massRange = new Vector2(this.mass - 5f, this.mass + 5f);
			comet.EXHAUST_ELEMENT = SimHashes.Magma;
			comet.EXHAUST_RATE = this.mass * 0.6f;
			comet.temperatureRange = new Vector2(1650f, 1750f);
			comet.entityDamage = 2;
			comet.totalTileDamage = 0.8f;
			comet.splashRadius = 0;
			comet.impactSound = "Meteor_Medium_Impact";
			comet.flyingSoundID = 1;
			comet.explosionEffectHash = SpawnFXHashes.MeteorImpactDust;
			comet.addTiles = 1;
			comet.spawnVelocity = new Vector2(5f, 8f);
			PrimaryElement primaryElement = gameObject.AddOrGet<PrimaryElement>();
			//primaryElement.SetElement(ViolentVolcanoMod.Config.TileMaterial, true);
			primaryElement.SetElement(TileMaterials.ToHash(ViolentVolcanoMod.Config.TileMaterialChoice), true);
			primaryElement.Temperature = (comet.temperatureRange.x + comet.temperatureRange.y) / 2f;
			KBatchedAnimController kbatchedAnimController = gameObject.AddOrGet<KBatchedAnimController>();
			kbatchedAnimController.AnimFiles = new KAnimFile[]
			{
				Assets.GetAnim("meteor_rock_kanim")
			};
			kbatchedAnimController.isMovable = true;
			kbatchedAnimController.initialAnim = "fall_loop";
			kbatchedAnimController.initialMode = KAnim.PlayMode.Loop;
			kbatchedAnimController.visibilityType = KAnimControllerBase.VisibilityType.OffscreenUpdate;
			gameObject.AddOrGet<KCircleCollider2D>().radius = 0.5f;
			gameObject.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
			gameObject.AddTag(GameTags.Comet);
			return gameObject;
		}

		public void OnPrefabInit(GameObject go)
		{
		}

		public void OnSpawn(GameObject go)
		{
		}

		public static string ID = "MagmaComet";

		public float mass = 10f;
	}
}
