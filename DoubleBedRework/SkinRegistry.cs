using System;

namespace DoubleBed
{
	public static class SkinRegistry
	{
		public static readonly SkinDef[] All = new SkinDef[]
		{
			new SkinDef("DOUBLEBED_STAR", DoubleBedConfig.ID, STRINGS.BUILDINGS.PREFABS.DOUBLEBEDSTAR.NAME, STRINGS.BUILDINGS.PREFABS.DOUBLEBEDSTAR.DESC, "doublebed_star_kanim"),
			new SkinDef("DOUBLEBED_HATCH", DoubleBedConfig.ID, STRINGS.BUILDINGS.PREFABS.DOUBLEBEDHATCH.NAME, STRINGS.BUILDINGS.PREFABS.DOUBLEBEDHATCH.DESC, "doublebed_hatch_kanim"),
			new SkinDef("DOUBLEBED_SCIENCE", DoubleBedConfig.ID, STRINGS.BUILDINGS.PREFABS.DOUBLEBEDSCIENCE.NAME, STRINGS.BUILDINGS.PREFABS.DOUBLEBEDSCIENCE.DESC, "doublebed_science_kanim"),
			new SkinDef("DOUBLEBED_ROCK", DoubleBedConfig.ID, STRINGS.BUILDINGS.PREFABS.DOUBLEBEDROCK.NAME, STRINGS.BUILDINGS.PREFABS.DOUBLEBEDROCK.DESC, "doublebed_rock_kanim")
			
		};

		public static SkinDef Find(string id)
{
	for (int i = 0; i < SkinRegistry.All.Length; i++)
	{
		if (SkinRegistry.All[i].Id == id)
		{
			return SkinRegistry.All[i];
		}
	}
	return null;
}
	}

	
}