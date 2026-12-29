using STRINGS;

namespace DoubleBed
{
    public class STRINGS
    {
        public class BUILDINGS
		{
			public class PREFABS
			{
				
				public class DOUBLEBED
				{
					public static LocString NAME = UI.FormatAsLink("Double Cot", "DOUBLEBED");

					public static LocString UP = UI.FormatAsLink("Up", "DOUBLEBED");

					public static LocString DESC = "The more the merrier.";

					public static LocString EFFECT = "Provides a place for two Duplicants to sleep. At night, Duplicants will occupy an empty bed, and in the morning, it will remain assigned to them for future cycles.";
				}

				public class DOUBLEBEDSTAR
				{
					public static LocString NAME = UI.FormatAsLink("Double Cot Star", "DOUBLEBED");

					public static LocString DESC = "The more the merrier.";

					public static LocString EFFECT = "Provides a place for two Duplicants to sleep. At night, Duplicants will occupy an empty bed, and in the morning, it will remain assigned to them for future cycles.";
				}

				public class DOUBLEBEDHATCH
				{
					public static LocString NAME = UI.FormatAsLink("Double Cot Hatch", "DOUBLEBED");

					public static LocString DESC = "The more the merrier.";

					public static LocString EFFECT = "Provides a place for two Duplicants to sleep. At night, Duplicants will occupy an empty bed, and in the morning, it will remain assigned to them for future cycles.";
				}

				public class DOUBLEBEDSCIENCE
				{
					public static LocString NAME = UI.FormatAsLink("Double Cot Science", "DOUBLEBED");

					public static LocString DESC = "The more the merrier.";

					public static LocString EFFECT = "Provides a place for two Duplicants to sleep. At night, Duplicants will occupy an empty bed, and in the morning, it will remain assigned to them for future cycles.";
				}

				public class DOUBLEBEDROCK
				{
					public static LocString NAME = UI.FormatAsLink("Double Cot Rock", "DOUBLEBED");

					public static LocString DESC = "The more the merrier.";

					public static LocString EFFECT = "Provides a place for two Duplicants to sleep. At night, Duplicants will occupy an empty bed, and in the morning, it will remain assigned to them for future cycles.";
				}
			}
		}

        public class ROOMS
		{
			public class TYPES
			{
				public class DOUBLECOTROOM
				{
					public static LocString NAME = "Double Cots Room";
					public static LocString DESCRIPTION = "A shared bedroom built around Double Cots.";
					public static LocString TOOLTIP = "Two Double Cots in a tall, decorated room give a better morale and stamina bonus than a plain Barracks.";
					public static LocString EFFECT = "Improves Morale bonus and stamina recovery for Duplicants who sleep here.";
				}
			}

			public class CRITERIA
			{
				public class DOUBLECOT
				{
					public static LocString NAME = "2 Double Cots";
					public static LocString DESCRIPTION = "This room requires 2 Double Cots.";
				}

				public class ONLYDOUBLECOTS
				{
					public static LocString NAME = "Only Double Cots";
					public static LocString DESCRIPTION = "No other bed type is allowed in this room.";
				}
			}
		}

		// ── Efeitos ─────────────────────────────────────────────────────────
		public class DUPLICANTS
		{
			public class MODIFIERS
			{
				public class DOUBLECOTROOMMORALE
				{
					public static LocString NAME = "Double Cots Room";
					public static LocString TOOLTIP = "This Duplicant slept in a well appointed Double Cots Room";
				}

				public class DOUBLEROOMSTAMINA
				{
					public static LocString NAME = "Double Cot Room";
					public static LocString TOOLTIP = "This Duplicant recovered Stamina faster by sleeping in a Double Cots Room";
				}

				public class DOUBLECOTSTAMINA
				{
					public static LocString NAME = "Sleeping in a Double Cot";
					public static LocString TOOLTIP = "This Duplicant recovered Stamina faster by sleeping in a Double Cots";
				}
			}
		}
    }
}