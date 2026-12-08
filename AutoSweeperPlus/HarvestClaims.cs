using System.Runtime.CompilerServices;

namespace AutoSweeperPlus
{
	internal static class HarvestClaims
	{
		private static readonly ConditionalWeakTable<Harvestable, SweeperHarvester> claims =
			new ConditionalWeakTable<Harvestable, SweeperHarvester>();

		internal static bool TryClaim(Harvestable plant, SweeperHarvester owner)
		{
			if (plant == null || owner == null)
				return false;

			if (claims.TryGetValue(plant, out SweeperHarvester existing)
				&& existing != null && existing != owner)
				return false;

			Release(plant, owner);
			claims.Add(plant, owner);
			return true;
		}

		internal static bool IsClaimedBy(Harvestable plant, SweeperHarvester owner)
		{
			return plant != null
				&& claims.TryGetValue(plant, out SweeperHarvester o)
				&& o == owner;
		}

		internal static bool IsClaimedByOther(Harvestable plant, SweeperHarvester owner)
		{
			return plant != null
				&& claims.TryGetValue(plant, out SweeperHarvester o)
				&& o != null && o != owner;
		}

		internal static void Release(Harvestable plant, SweeperHarvester owner)
		{
			if (plant == null)
				return;

			if (claims.TryGetValue(plant, out SweeperHarvester o) && (o == owner || o == null))
				claims.Remove(plant);
		}
	}
}