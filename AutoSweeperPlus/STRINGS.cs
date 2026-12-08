namespace AutoSweeperPlus
{
	public class STRINGS
	{
		public class UI
		{
			public class UISIDESCREENS
			{

				public class SWEEPERRANGE
				{
					public static LocString SIDESCREEN_TITLE = "Range Control";
					public static LocString WIDTH_TITLE = "Width";
					public static LocString HEIGHT_TITLE = "Height";
					public static LocString UNITS = "tiles";

					public static LocString WIDTH_TOOLTIP =
						"Horizontal reach.\nCurrent range: {0} wide x {1} tall.";

					public static LocString HEIGHT_TOOLTIP =
						"Vertical reach.\nCurrent range: {0} wide x {1} tall.";
				}
			}

			public class USERMENUACTIONS
			{
				public class SWEEPERHARVEST
				{
					public static LocString ENABLE = "Enable auto-harvest";
					public static LocString DISABLE = "Disable auto-harvest";
					public static LocString TOOLTIP_ENABLE = "This Auto-Sweeper does not harvest ripe plants.\nClick to enable";
					public static LocString TOOLTIP_DISABLE = "This Auto-Sweeper is harvesting ripe plants.\nClick to disable";
				}
			}
		}

		public class BUILDING
		{
			public class STATUSITEMS
			{
				public class SWEEPERHARVESTING
				{
					public static LocString NAME = "Harvesting {Plant}";
					public static LocString TOOLTIP = "This arm is harvesting {Plant}.";
				}
			}
		}

		public class AUTOSWEEPERPLUS
		{
			public class POPFX
			{
				public static LocString HARVESTED = "Harvested: {0}";
			}

			public class OPTIONS
			{
				public class DEFAULTENABLED
				{
					public static LocString NAME = "Auto-harvest enabled on new arms";
					public static LocString TOOLTIP = "Newly built sweepers start with auto-harvest on.";
				}

				public class MODE
				{
					public static LocString NAME = "Harvest mode";
					public static LocString TOOLTIP = "Which plants the arm is allowed to harvest.";
				}

				public class MODE_FOLLOW
				{
					public static LocString NAME = "Follow plant settings";
					public static LocString TOOLTIP = "Only plants marked for harvest or set to harvest when ready.";
				}

				public class MODE_ALL
				{
					public static LocString NAME = "All ripe plants";
					public static LocString TOOLTIP = "Any ripe plant in range.";
				}

				public class DEFAULTRANGE
				{
					public static LocString NAME = "Default arm range";
					public static LocString TOOLTIP = "Range applied to newly built sweepers (1 to 10). Existing arms keep their own value.";
				}

				public class DURATION
				{
					public static LocString NAME = "Harvest time (s)";
					public static LocString TOOLTIP = "How long the arm takes to harvest one plant.";
				}

				public class REQUIREIDLE
				{
					public static LocString NAME = "Require idle arm";
					public static LocString TOOLTIP = "Only harvest when the arm has no delivery chore pending.";
				}

				public class ANIMATEARM
				{
					public static LocString NAME = "Animate arm";
					public static LocString TOOLTIP = "Rotate the arm toward the plant while harvesting.";
				}

				public class POPFX
				{
					public static LocString NAME = "Show harvest popup";
					public static LocString TOOLTIP = "Show a floating text when a plant is harvested.";
				}

				public class SALVAGEHUSK
				{
					public static LocString NAME = "Salvage plant fiber";
					public static LocString TOOLTIP = "Also drop plant fiber from plants that would normally lose it.";
				}

				public class USERMENU
				{
					public static LocString NAME = "Show user menu button";
					public static LocString TOOLTIP = "Add an enable/disable button to the building's user menu.";
				}
			}
		}
	}
}