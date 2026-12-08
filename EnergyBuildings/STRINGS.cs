using System;
using STRINGS;

namespace EnergyBuildings
{
    public class STRINGS
    {
        public class BUILDINGS
        {

                        public static class STATUSITEMS
    {
        public static class POWERSENSORPRODUCTION_STATUS
        {
            public static LocString NAME = "Battery: {JoulesAvailable} / {JoulesCapacity}\nGenerating: {WattsGenerated}";

            public static LocString TOOLTIP = "Battery: {JoulesAvailable} / {JoulesCapacity}\nGenerating: {WattsGenerated}";
        }
    }

            public class PREFABS
            {
                public class CEILINGLIGHT
			{
				public static LocString NAME = UI.FormatAsLink("Ceiling Light", "CEILINGLIGHT");

				public static LocString DESC = "Light reduces Duplicant stress and is required to grow certain plants.";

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
            public class LAVALAMP
			{
				public static LocString NAME = UI.FormatAsLink("Lava Lamp", "LAVALAMP");

				public static LocString DESC = "It's not real lava, is it?";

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
            public class SALTLAMP
			{
				public static LocString NAME = UI.FormatAsLink("Salt Lamp", "SALTLAMP");

				public static LocString DESC = "Fake salt. Not edible. Do not lick.";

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

                        public class CEILINGLAMP
			{
				public static LocString NAME = UI.FormatAsLink("Ceiling Lamp", "SALTLAMP");

				public static LocString DESC = "Light reduces Duplicant stress and is required to grow certain plants.";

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

                public class LARGEBATTERY
                {
        public static LocString NAME = "Huge Battery";

        public static LocString DESC = "You know what they say, All Toasters, toast, Toast!";

        public static LocString EFFECT = "Stores a large amount of power. 80 kilojoules to be exact.";

        public static LocString ABOVE = "Sensor will be on if the power produced is above {0}";

        public static LocString BELOW = "Sensor will be on if the power produced is below {0}";
    }


                public class SUPERHIGHWATTAGEWIRE
                {
        public static LocString NAME = "Super High Wattage Wire";

        public static LocString DESC = string.Concat("This one goes up to more power");

        public static LocString EFFECT = string.Concat("Carries even more ", UI.FormatAsLink("Wattage", "POWER"), " than a ", UI.FormatAsLink("Heavi-Watt Conductive Wire", "WIREREFINEDHIGHWATTAGE"), " without overloading.\n\nCannot be run through wall and floor tile.");

    }

                public class SUPERHIGHWATTAGEBRIDGE
                {
        public static LocString NAME = "Super High Wattage Bridge";

        public static LocString DESC = "Joint plates can run SuperHigh-Watt wires through walls without leaking gas or liquid.";

        public static LocString EFFECT = string.Concat("Carries even more ", UI.FormatAsLink("Wattage", "POWER"), " than a ", UI.FormatAsLink("Heavi-Watt Conductive Wire", "WIREREFINEDHIGHWATTAGE"), " without overloading.\n\nCan be run through wall and floor tile.");

    }

                public class WALLLAMP
                {
        public static LocString NAME = UI.FormatAsLink("Wall Lamp", "WALLLAMP");

        public static LocString DESC = "The light helps imitate the Duplicants' natural aboveground habitat.\nSort of. Maybe.";

        public static LocString EFFECT = string.Concat(new string[]
					{
						"Improves ",
						UI.FormatAsLink("Decor", "DECOR"),
						" and reduces ",
						UI.FormatAsLink("Stress", "STRESS"),
						" by providing ",
						UI.FormatAsLink("light", "LIGHT"),
						"."
					});
    }

    public class MICROTRANSFORMER
                {
        public static LocString NAME = "Micro Transformer";

        public static LocString DESC = string.Concat(new string[]
							{
								"Connect ",
								UI.FormatAsLink("Batteries", "BATTERY"),
								" on the large side to act as a valve and prevent ",
								UI.FormatAsLink("Wires", "WIRE"),
								" from drawing more than 1000W and suffering overload damage."
							});

        public static LocString EFFECT = "Limits " + UI.FormatAsLink("Power", "POWER") + " flowing through the Transformer to 1000 W.";

        public static LocString ABOVE = "Sensor will be on if the power produced is above {0}";

        public static LocString BELOW = "Sensor will be on if the power produced is below {0}";
    }

    public class LIQUIDSCRUBBER
                {
        public static LocString NAME = UI.FormatAsLink("Liquid Germ Scrubber", "LIQUIDSCRUBBER");

        public static LocString DESC = string.Concat(new string[]
							{
								"Removes ",
								UI.FormatAsLink("Germs", "ELEMENTS_LIQUID"),
								"from liquids, with consuming",
								UI.FormatAsLink("Bleach Stone", "BLEACHSTONE"),
								" per second."
							});

        public static LocString EFFECT = string.Format("Removes germs from piped in {0}.\n\nConsumes {1}.", UI.FormatAsLink("liquids", "ELEMENTS_LIQUID"), UI.FormatAsLink("Bleach Stone", "BLEACHSTONE"));

    }

    public class LARGESMARTBATTERY
                {
        public static LocString NAME = "Large Smart Battery";

        public static LocString DESC = "Smart batteries send a " + UI.FormatAsAutomationState("Green Signal", UI.AutomationState.Active) + " when they require charging.";

        public static LocString EFFECT = string.Concat(new string[]
				{
					"Stores ",
					UI.FormatAsLink("Power", "POWER"),
					" from generators, then provides that power to buildings.\n\nSends a ",
					UI.FormatAsAutomationState("Green Signal", UI.AutomationState.Active),
					" or ",
					UI.FormatAsAutomationState("Red Signal", UI.AutomationState.Standby),
					" based on the configuration of the Logic Activation Parameters.\n\nVery slightly loses charge over time."
				});

        public static LocString LOGIC_PORT = "Charge Parameters";

        public static LocString LOGIC_PORT_ACTIVE = "Sends a " + UI.FormatAsAutomationState("Green Signal", UI.AutomationState.Active) + " when battery is less than <b>Low Threshold</b> charged, until <b>High Threshold</b> is reached again";

        public static LocString LOGIC_PORT_INACTIVE = "Sends a " + UI.FormatAsAutomationState("Red Signal", UI.AutomationState.Standby) + " when the battery is more than <b>High Threshold</b> charged, until <b>Low Threshold</b> is reached again";

        public static LocString ACTIVATE_TOOLTIP = "Sends a " + UI.FormatAsAutomationState("Green Signal", UI.AutomationState.Active) + " when battery is less than <b>{0}%</b> charged, until it is <b>{1}% (High Threshold)</b> charged";

        public static LocString DEACTIVATE_TOOLTIP = "Sends a " + UI.FormatAsAutomationState("Red Signal", UI.AutomationState.Standby) + " when battery is <b>{0}%</b> charged, until it is less than <b>{1}% (Low Threshold)</b> charged";

        public static LocString SIDESCREEN_TITLE = "Logic Activation Parameters";

        public static LocString SIDESCREEN_ACTIVATE = "Low Threshold:";

        public static LocString SIDESCREEN_DEACTIVATE = "High Threshold:";
                }

    public class RIBBEDFIREPOLE
                {
        public static LocString NAME = "Ribbed Fire Pole";

        public static LocString DESC = "A slippery fire pole with drilled climing notches.";

        public static LocString EFFECT = "All the perks in one. Fast climbing and sliding.";

        public static LocString LOGIC_PORT = "Charge Parameters";

        public static LocString LOGIC_PORT_ACTIVE = "Sends a " + UI.FormatAsAutomationState("Green Signal", UI.AutomationState.Active) + " when battery is less than <b>Low Threshold</b> charged, until <b>High Threshold</b> is reached again";

        public static LocString LOGIC_PORT_INACTIVE = "Sends a " + UI.FormatAsAutomationState("Red Signal", UI.AutomationState.Standby) + " when the battery is more than <b>High Threshold</b> charged, until <b>Low Threshold</b> is reached again";

        public static LocString ACTIVATE_TOOLTIP = "Sends a " + UI.FormatAsAutomationState("Green Signal", UI.AutomationState.Active) + " when battery is less than <b>{0}%</b> charged, until it is <b>{1}% (High Threshold)</b> charged";

        public static LocString DEACTIVATE_TOOLTIP = "Sends a " + UI.FormatAsAutomationState("Red Signal", UI.AutomationState.Standby) + " when battery is <b>{0}%</b> charged, until it is less than <b>{1}% (Low Threshold)</b> charged";

        public static LocString SIDESCREEN_TITLE = "Logic Activation Parameters";

        public static LocString SIDESCREEN_ACTIVATE = "Low Threshold:";

        public static LocString SIDESCREEN_DEACTIVATE = "High Threshold:";
                }


public class POWERSENSORPRODUCTION
                {
        public static LocString NAME = "Power Production Sensor";

        public static LocString DESC = "Measures the power produced on the connected circuit.";

        public static LocString EFFECT = "Becomes Active or on Standby depending on the power produced.";

        public static LocString ABOVE = "Sensor will be on if the power produced is above {0}";

        public static LocString BELOW = "Sensor will be on if the power produced is below {0}";
    }
        
        public class TRAVELTUBE
			{
				public static LocString NAME = UI.FormatAsLink("Transit Tube", "TRAVELTUBE");
            }
            }

        }



        public static class MISC
        {
            public static class TAGS
            {
                public static LocString CONDUCTOR = "Conductor";

                public static LocString HIGHCONDUCTOR = "High Conductor metals";

                public static LocString HIGHCONDUCTOR_DESC = string.Concat(new string[]
	{
		"High Conductor metals are purified forms of metal often used in Super higher-tier electronics due to their tendency to be able to withstand higher temperatures when they are made into wires.\n\nMetal ore can be refined in either the ",
		UI.FormatAsLink("Rock Crusher", "ROCKCRUSHER"),
		" or the ",
		UI.FormatAsLink("Metal Refinery", "METALREFINERY"),
		"."
	});

                public static LocString MILKFAT = "Brackwax";
                public static LocString TEMPCONDUCTORSOLID= "Extreme Conductor";
            }
            public static LocString CONDUCTOR = "Conductor";
        }

        public class MENUCONFIGS
        {
            public class ENABLEBUILDINGS
{
    public static LocString LARGEBATTERY_TITLE = "Enable Large Battery";

    public static LocString LARGESMARTBATTERY_TITLE = "Enable Large Smart Battery";

    public static LocString SUPERHIGHWATTAGEWIRE_TITLE = "Enable Super High Wattage Wire";

    public static LocString SUPERHIGHWATTAGEWIREBRIDGE_TITLE = "Enable Super High Wattage Wire Bridge";

    public static LocString POWERSENSOR_TITLE = "Enable Power Sensor";

    public static LocString MICROTRANSFORMER_TITLE = "Enable Micro Transformer";

    public static LocString LIQUIDSCRUBBER_TITLE = "Enable Liquid Scrubber";

    public static LocString RIBBEDFIREPOLE_TITLE = "Enable Ribbed Fire Pole";

    public static LocString LAVALAMP_TITLE = "Enable Lava Lamp";

    public static LocString SALTLAMP_TITLE = "Enable Salt Lamp";

    public static LocString WALLLAMP_TITLE = "Enable Wall Lamp";

    public static LocString CEILINGLAMP_TITLE = "Enable Ceiling Lamp";
}

            public class LARGESMARTBATTERY
            {
                public static LocString STEEL_TITLE = "Steel materials Amount";

                public static LocString STEEL_TOOLTIP = "Steel materials Amount to build this battery.";

                public static LocString PLASTIC_TITLE = "Plastic materials Amount";

                public static LocString PLASTIC_TOOLTIP = "Plastic materials Amount to build this battery.";

                public static LocString GLASS_TITLE = "Glass materials Amount";

                public static LocString GLASS_TOOLTIP = "Glass materials Amount to build this battery.";

                public static LocString JOULESCAPACITY_TITLE = "Joules Battery Capacity";

                public static LocString JOULESCAPACITY_TOOLTIP = "Joules Capacity Amount to this battery.";

                public static LocString JOULES_TITLE = "Joules Lost Amount";

                public static LocString JOULES_TOOLTIP = "Joules Lost Amount per second to this battery.";

                public static LocString SELFHEAT_TITLE = "Self Heat Amount";

                public static LocString SELFHEAT_TOOLTIP = "SelfHeat per second as emaned to this battery.";
            }

            public class LARGEBATTERY
            {
                public static LocString STEEL_TITLE = "Refined materials Amount";

                public static LocString STEEL_TOOLTIP = "Refined materials Amount to build this battery.";

                public static LocString JOULESCAPACITY_TITLE = "Joules Battery Capacity";

                public static LocString JOULESCAPACITY_TOOLTIP = "Joules Capacity Amount to this battery.";

                public static LocString JOULES_TITLE = "Joules Lost Amount";

                public static LocString JOULES_TOOLTIP = "Joules Lost Amount per second to this battery.";

                public static LocString SELFHEAT_TITLE = "Self Heat Amount";

                public static LocString SELFHEAT_TOOLTIP = "SelfHeat per second as emaned to this battery.";
            }

            public class SUPERHIGHWATTAGEWIRE
            {
                public static LocString CERAMIC_TITLE = "Ceramic materials Amount";

                public static LocString CERAMIC_TOOLTIP = "Ceramic materials Amount to build this battery.";

                public static LocString PLASTIC_TITLE = "Plastic materials Amount";

                public static LocString PLASTIC_TOOLTIP = "Plastic materials Amount to build this battery.";

                public static LocString HIGHCONDUCTOR_TITLE = "High Conductor materials Amount";

                public static LocString HIGHCONDUCTOR_TOOLTIP = "High Conductor materials Amount to build this wire.";

                public static LocString WATTSCAPACITY_TITLE = "watts Wire Capacity";

                public static LocString WATTSCAPACITY_TOOLTIP = "Watts Capacity Amount to this wire in Kw.";
            }
        

                    public class TRAVELTUBE
            {
                public static LocString WAXBOOST_TITLE = "Brackwax Velocity up";

                public static LocString WAXBOOST_TOOLTIP = "Brackwax, speed up travel tube";

            }
        

        public class LIQUIDSCRUBBER
            {
                public static LocString GERMS_TITLE = "Germs Per KG of Bleach Stone";

                public static LocString GERMS_TOOLTIP = "The number of germs each KG of Bleach Stone kills";
            }
        
        }
    }
}