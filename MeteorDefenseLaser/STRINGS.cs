using System;
using STRINGS;

namespace MeteorDefenseLaser
{
    public class STRINGS
    {
        public class BUILDINGS
        {

                        public static class STATUSITEMS
    {
        public static class LASERSTOREDCHARGE
        {
            public static LocString NAME = "Power available: {0} of {1}.";

            public static LocString TOOLTIP = "This building can store enough power to fire the laser for 3 seconds.";
        }
        public static class LASERKILLS
        {
            public static LocString NAME = "Destroyed count: {0}";

            public static LocString TOOLTIP = "Number of meteors destroyed.";
        }
    }

            public class PREFABS
            {
                public class METEORDEFENSELASER
			{
				public static LocString NAME = UI.FormatAsLink("Meteor Defense Laser", "METEORDEFENSELASER");

				public static LocString DESC = "Blasts incoming meteors into smithereens. Requires significant power.";

				public static LocString EFFECT = string.Concat(new string[]
				{
					"Provides ",
					UI.FormatAsLink("Light", "LIGHT"),
					" when ",
					UI.FormatAsLink("Powered", "POWER"),
					".\n\nIncreases Duplicant workspeed within light radius."
				}
                );
            }
        }

    }
}
}