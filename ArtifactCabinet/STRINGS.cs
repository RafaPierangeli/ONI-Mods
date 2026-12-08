using STRINGS;

namespace ArtifactCabinet
{
	public class STRINGS
	{
		public class MISC
		{
			public class TAGS
			{
				public static LocString MISCPICKUPABLE = "Artifacts";
				public static LocString MISCPICKABLE = "Artifacts";
				public static LocString MISCPICK = "Artifacts";
			}
		}
		public class BUILDINGS
		{
			public class PREFABS
			{
				public class ARTIFACTCABINET
				{
					public static LocString NAME = UI.FormatAsLink("Artifact Cabinet", "ARTIFACTCABINET");
					public static LocString DESC = "Stores artifacts.";
					public static LocString EFFECT =
						"A handy cabinet for storing trinkets from space. Increases decor for each item stored.";
				}
			}
		}
	}
}