using System;
using HarmonyLib;

namespace AutoSweeperPlus
{
	internal static class HarvestAccess
	{
		private static AccessTools.FieldRef<Harvestable, WorkerBase> completedByRef;
		private static Action<Harvestable, WorkerBase> completedBySetter;
		private static bool warned;

		static HarvestAccess()
		{
			try
			{
				completedByRef = AccessTools.FieldRefAccess<Harvestable, WorkerBase>(
					"<completed_by>k__BackingField");
			}
			catch
			{
				completedByRef = null;
			}

			if (completedByRef == null)
			{
				try
				{
					var setter = AccessTools.PropertySetter(typeof(Harvestable), "completed_by");
					if (setter != null)
						completedBySetter = (Action<Harvestable, WorkerBase>)Delegate.CreateDelegate(
							typeof(Action<Harvestable, WorkerBase>), setter);
				}
				catch
				{
					completedBySetter = null;
				}
			}
		}

		internal static bool HarvestLikeDuplicant(Harvestable plant)
		{
			if (plant == null || !plant.CanBeHarvested)
				return false;

			HarvestDesignatable designatable = plant.harvestDesignatable;
			bool hadHarvestWhenReady = designatable != null && designatable.HarvestWhenReady;

			WorkerBase previous = plant.completed_by;
			bool harvested = false;

			try
			{
				if (plant.HasChore())
					plant.ForceCancelHarvest(null);

				SetCompletedBy(plant, null);
				PlantHuskBonus.BeginHarvest();
				plant.Harvest();   // j? zera completed_by no final
				harvested = true;
			}
			catch (Exception e)
			{
				SetCompletedBy(plant, previous);
				AutoSweeperPlusMod.Warn("Falha ao colher " + plant.GetProperName() + ": " + e);
			}
			finally
			{
				PlantHuskBonus.EndHarvest(plant, harvested);

				if (hadHarvestWhenReady && designatable != null && !designatable.HarvestWhenReady)
					designatable.SetHarvestWhenReady(true);
			}

			return harvested;
		}

		private static void SetCompletedBy(Harvestable plant, WorkerBase worker)
		{
			if (completedByRef != null)
			{
				completedByRef(plant) = worker;
				return;
			}
			if (completedBySetter != null)
			{
				completedBySetter(plant, worker);
				return;
			}
			if (!warned)
			{
				warned = true;
				AutoSweeperPlusMod.Warn(
					"completed_by inacessivel; a taxa de semente pode herdar o ultimo colhedor.");
			}
		}
	}
}