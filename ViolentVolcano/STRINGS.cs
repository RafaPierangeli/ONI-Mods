using System;

namespace ViolentVolcano
{
	public class STRINGS
	{
		public class UI
		{

			public class NOTIFICATION
			{
				public static LocString TITLE = "Violent Eruption in {0}";
				public static LocString TOOLTIP = "{0} is in a violent eruption.\nClick to go to the volcano.";
				public static LocString TOOLTIP_PLAIN = "A volcano is in a violent eruption.";
				public static LocString FALLBACK_NAME = "Volcano";
			}

			public class SPACEDESTINATIONS
			{
				public class COMETS
				{
					public class MAGMACOMET
					{
						public static LocString NAME = "Volcano Burst";
					}
				}
			}
		}

		public class MODMENU

		{
			public class CATEGORY
			{
				public static LocString VIOLENTERUPTIONTITLE = "Violent Eruptions";

				public static LocString COMETSTITLE = "Comets";
			}

			public class VIOLENTCHANCE
			{
				public static LocString TITLE = "Chance of violent eruption (%)";

				public static LocString DESC = "0 = never violent, 100 = always violent. Rolled once per eruption.";
			}

			public class VIOLENTMAGMA
			{
				public static LocString TITLE = "Extra magma on violent eruption (%)";

				public static LocString DESC = "Magma increase on the volcano's own emitter. 100 = double.";
			}

			public class VIOLENTGAS
			{
				public static LocString TITLE = "Rock gas on violent eruption (%)";

				public static LocString DESC = "Fraction of the volcano's output released as rock gas. 0 = disabled.";
			}

			public class VIOLENTNOTIFICATION
			{
				public static LocString TITLE = "Notify violent eruption";

				public static LocString DESC = "Shows a clickable alert when an eruption turns violent.";
			}

			public class SUPPRESSNOTIFICATIONWHENBLOCKED
			{
				public static LocString TITLE = "Suppress notification when blocked";

				public static LocString DESC = "Does not show a notification if the volcano is blocked or pressurized.";
			}

			public class COMETSWHENBLOCKED
			{
				public static LocString TITLE = "Comets when blocked";

				public static LocString DESC = "If true, comets will still be launched even if the volcano is blocked or pressurized.";
			}
		

			public class COMETTILE
			{
				public static LocString TITLE = "Emit natural tiles";

				public static LocString DESC = "Natural tiles will be created on meteor impact";
			}

			public class COMETMATERIAL
			{
				public static LocString TITLE = "Meteor and tile material";

				public static LocString DESC = "Element of the meteor body and of the tile created on impact.\nThe tile inherits the meteor's temperature: materials that melt below it come back as magma.";
			}

			public class COMETNUMBER
			{
				public static LocString TITLE = "Meteors per second";

				public static LocString DESC = "How many comets are launched per second during a violent eruption.";
			}

			public class COMETTEMP
			{
				public static LocString TITLE = "Extra meteor temperature (°C)";

				public static LocString DESC = "Added to the magma temperature, with ±20 variation.\nCapped below magma vaporization (2356.85 °C).";
			}

			public class COMETDAMAGE
			{
				public static LocString TITLE = "Meteor damage (%)";

				public static LocString DESC = "100 = original damage. 0 = harmless meteors. 500 = five times.";
			}

			public class COMETMASS
			{
				public static LocString TITLE = "Meteor base mass (kg)";

				public static LocString DESC = "Average mass of each meteor.\nThe actual value varies between -20% and +20% of this number, and also sets the mass of the tile created.";
			}
		}


	}
}