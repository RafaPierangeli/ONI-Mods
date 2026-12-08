using System.Runtime.CompilerServices;

namespace AutoSweeperPlus
{
	internal static class SweeperHarvestCache
	{
		private sealed class Holder
		{
			public OccupyArea area;
		}

		private static readonly ConditionalWeakTable<Harvestable, Holder> areas =
			new ConditionalWeakTable<Harvestable, Holder>();

		internal static OccupyArea GetArea(Harvestable plant)
		{
			if (plant == null)
				return null;

			if (areas.TryGetValue(plant, out Holder holder))
				return holder.area;

			holder = new Holder { area = plant.GetComponent<OccupyArea>() };
			areas.Add(plant, holder);
			return holder.area;
		}
	}
}