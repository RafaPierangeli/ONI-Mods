using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace AutoSweeperPlus
{
	internal static class PlantHuskBonus
	{
		internal static bool Available { get; private set; }

		private const string PLANT_FIBER_ID = "PlantFiber";

		private static Action<PlantFiberProducer> spawnFiber;
		private static bool inHarvest;
		private static bool spawnedDuringHarvest;
		private static bool warned;

		internal static void Install(Harmony harmony)
		{
			try
			{
				MethodInfo method = typeof(PlantFiberProducer).GetMethod(
					"SpawnPlantFiber",
					BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
					null, Type.EmptyTypes, null);

				if (method == null)
				{
					AutoSweeperPlusMod.Warn(
						"PlantFiberProducer.SpawnPlantFiber nao encontrado; bonus de fibra desligado.");
					return;
				}

				spawnFiber = (Action<PlantFiberProducer>)Delegate.CreateDelegate(
					typeof(Action<PlantFiberProducer>), method);

				harmony.Patch(method, null,
					new HarmonyMethod(typeof(PlantHuskBonus), nameof(SpawnPlantFiber_Postfix)));

				Available = true;
			}
			catch (Exception e)
			{
				Available = false;
				AutoSweeperPlusMod.Warn("Patch de fibra falhou: " + e.Message);
			}
		}

		private static void SpawnPlantFiber_Postfix()
		{
			if (inHarvest)
				spawnedDuringHarvest = true;
		}

		internal static void BeginHarvest()
		{
			inHarvest = true;
			spawnedDuringHarvest = false;
		}

		internal static void EndHarvest(Harvestable plant, bool harvested)
		{
			bool alreadySpawned = spawnedDuringHarvest;
			inHarvest = false;
			spawnedDuringHarvest = false;

			if (!harvested || alreadySpawned || !Available || plant == null)
				return;
			if (!AutoSweeperPlusMod.Options.SalvagePlantHusk)
				return;

			PlantFiberProducer producer = plant.GetComponent<PlantFiberProducer>();
			if (producer == null || producer.amount <= 0f)
				return;

			try
			{
				spawnFiber(producer);
			}
			catch (Exception e)
			{
				if (!warned)
				{
					warned = true;
					AutoSweeperPlusMod.Warn("SpawnPlantFiber falhou, gerando manualmente: " + e.Message);
				}
				SpawnManually(producer);
			}
		}

		private static void SpawnManually(PlantFiberProducer producer)
		{
			try
			{
				GameObject prefab = Assets.TryGetPrefab(new Tag(PLANT_FIBER_ID));
				if (prefab == null)
					return;

				Vector3 position = producer.transform.GetPosition();
				position.z = Grid.GetLayerZ(Grid.SceneLayer.Ore);

				GameObject go = Util.KInstantiate(prefab, position);
				go.SetActive(true);

				PrimaryElement element = go.GetComponent<PrimaryElement>();
				if (element != null)
				{
					element.Mass = producer.amount;
					PrimaryElement source = producer.GetComponent<PrimaryElement>();
					if (source != null)
						element.Temperature = source.Temperature;
				}
			}
			catch (Exception e)
			{
				AutoSweeperPlusMod.Warn("Geracao manual de fibra falhou: " + e.Message);
			}
		}
	}
}