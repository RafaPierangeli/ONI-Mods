using System;
using STRINGS;

namespace IncubatorPlus
{
	public static class MODSTRINGS
	{
		public class INCUBATORSKINS
		{
			public static LocString DESC = "Incubators can maintain the ideal internal conditions for several species of critter egg.";

			public class INCUBATORYELLOW
			{
				
				public static LocString NAME = "Incubator Gold";
				//public static LocString DESCRIPTION = "The incubation room is where life begins.";
			}

			public class INCUBATORYELLOWTARTAR
			{
				public static LocString NAME = "Incubator Tartar";
				//public static LocString DESCRIPTION = "The incubation room is where life begins.";
			}
		}
		public class INCUBATORBUTTON
		{
			public static LocString AUTOREMOVEACTIVENAME = "Set Autoremove Enable";
			public static LocString AUTOREMOVEDISABLENAME = "Set Autoremove Disable";
			public static LocString AUTOREMOVEACTIVETOOLTIP = "Autoremove Baby is Disable \n Click to Enable.";
			public static LocString AUTOREMOVEDISABLETOOLTIP = "Autoremove Baby is Enable \n Click to Disable.";
		}
		public class ROOMS
		{
			public class TYPES
			{
				public class INCUBATORROOM
				{
					public static LocString NAME = "Incubator Room";
					public static LocString DESCRIPTION = "The incubation room is where life begins.";
					public static LocString TOOLTIP = "A room designed to accelerate the incubation rate.";
					public static LocString EFFECT = "Improves +10% of incubation rate.";
				}
			}

			public class CRITERIA
			{
				public class INCUBATORROOM
				{
					public static LocString NAME = "2 Incubators";
					public static LocString DESCRIPTION = "This room requires 2 Incubators.";
				}

			}
		}
		public static class CREATURES
		{
			public static class MODIFIERS
			{
				public static class INCUBATOR_BONUS
				{
					public static LocString NAME = "Powered Incubator";

					public static LocString TOOLTIP = "This egg is currently in a powered Incubator\n\nIncreased " + STRINGS.UI.PRE_KEYWORD + "Incubation Rate" + STRINGS.UI.PST_KEYWORD;
				}

				public static class INCUBATOR_ROOM
				{
					public static LocString NAME = "Incubator Room";

					public static LocString TOOLTIP = "This egg is in the incubation room.\n\nIncreased " + STRINGS.UI.PRE_KEYWORD + "Incubation Rate" + STRINGS.UI.PST_KEYWORD;
				}

				public static class INCUBATOR_WILDNESS
				{
					public static LocString NAME = "Incubator Wildness";

					public static LocString TOOLTIP = "This egg is in the incubation room.\n\nDecrease " + STRINGS.UI.PRE_KEYWORD + "Wildness" + STRINGS.UI.PST_KEYWORD;
				}
			}
		}

		// public static class UI
		// {
		// 	public static class FRONTEND
		// 	{
		// 		public static class REWORKEDINCUBATOR
		// 		{
		// 			public static LocString POWER = "Power";

		// 			public static LocString SELFHEAT = "Self Heat";

		// 			public static LocString EXHAUSTHEAT = "Exhaust Heat";

		// 			public static LocString INCUBATIONRATE = "Incubation Rate";

		// 			public static LocString FETCHAUTOMATION = "Enable Automation";

		// 			public static LocString XPMULTIPIER = "Ranching XP Multiplier";
		// 		}
		// 	}

		// 	public static class TOOLTIPS
		// 	{
		// 		public static class REWORKEDINCUBATOR
		// 		{
		// 			public static LocString POWER = "How much power, in watts, the incubator uses.";

		// 			public static LocString SELFHEAT = "How much heat, in DTU, the incubator generates internally when running.";

		// 			public static LocString EXHAUSTHEAT = "How much heat, in DTU, the incubator emits when running.";

		// 			public static LocString INCUBATIONRATE = "% increase in incubation rate from powered incubator.";

		// 			public static LocString FETCHAUTOMATION = "If enabled, errands to place an egg in the incubator can be disabled via automation.";

		// 			public static LocString AUTOMATIONPRECONDITION = "Disabled by automation";

		// 			public static LocString XPMULTIPIER = "Multiplier for other sources of Ranching XP, to make up for the missing lullabying XP.";
		// 		}
		// 	}
		// }

	}
}
