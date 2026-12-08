using System;

namespace IncubatorPlus
{
	public sealed class SkinDef
	{
		public SkinDef(string id, string prefabId, LocString name, LocString description, string animFile)
		{
			this.Id = id;
			this.PrefabId = prefabId;
			this.Name = name;
			this.Description = description;
			this.AnimFile = animFile;
		}

		public readonly string Id;

		public readonly string PrefabId;

		public readonly LocString Name;

		public readonly LocString Description;

		public readonly string AnimFile;
	}
}