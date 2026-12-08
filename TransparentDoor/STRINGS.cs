using System;
using STRINGS;

namespace TransparentDoor
{
    public class STRINGS
    {
        public class BUILDINGS
        {

            public class PREFABS
            {
                public class DOOR
                {
                    public static LocString LOGIC_OPEN = "Open/Close";

                    public static LocString LOGIC_OPEN_ACTIVE = UI.FormatAsAutomationState("Green Signal", UI.AutomationState.Active) + ": Open";

                    public static LocString LOGIC_OPEN_INACTIVE = UI.FormatAsAutomationState("Red Signal", UI.AutomationState.Standby) + ": Close and lock";
                }
                public class BIGTRANSPARENTBUNKERDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Transparent Bunker Door 1x5", "BigTransparentBunkerDoor".ToUpperInvariant());

                    public static LocString DESC = string.Concat(new string[]
            {
            "Big Transparent bunker door is made of ",
            UI.FormatAsLink("Glass", "GLASS"),", ", UI.FormatAsLink("Plastic", "PLASTIC"),
            " and ",
            UI.FormatAsLink("Steel", "Steel".ToUpperInvariant()),
            " which allows light to pass through."
            });

                    public static LocString EFFECT = "A 5x1 Bunker Door that allows light to pass through and open faster.";
                }

                public class BIGGERTRANSPARENTBUNKERDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Transparent Bunker Door 1x6", "BigTransparentBunkerDoor".ToUpperInvariant());

                    public static LocString DESC = string.Concat(new string[]
            {
            "Bigger Transparent bunker door is made of ",
            UI.FormatAsLink("Glass", "GLASS"),", ", UI.FormatAsLink("Plastic", "PLASTIC"),
            " and ",
            UI.FormatAsLink("Steel", "Steel".ToUpperInvariant()),
            " which allows light to pass through."
            });

                    public static LocString EFFECT = "A 6x1 Bunker Door that allows light to pass through and open faster.";
                }

                public class BIGGESTTRANSPARENTBUNKERDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Transparent Bunker Door 1X7", "BigTransparentBunkerDoor".ToUpperInvariant());

                    public static LocString DESC = string.Concat(new string[]
            {
            "Biggest Transparent bunker door is made of ",
            UI.FormatAsLink("Glass", "GLASS"),", ", UI.FormatAsLink("Plastic", "PLASTIC"),
            " and ",
            UI.FormatAsLink("Steel", "Steel".ToUpperInvariant()),
            " which allows light to pass through."
            });

                    public static LocString EFFECT = "A 7x1 Bunker Door that allows light to pass through and open faster.";
                }

                public class SMALLTRANSPARENTBUNKERDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Transparent Bunker Door 1X3", "SmallTransparentBunkerDoor".ToUpperInvariant());

                    public static LocString DESC = string.Concat(new string[]
            {
            "Small Transparent bunker door is made of ",
            UI.FormatAsLink("Glass", "GLASS"),", ", UI.FormatAsLink("Plastic", "PLASTIC"),
            " and ",
            UI.FormatAsLink("Steel", "Steel".ToUpperInvariant()),
            " which allows light to pass through."
            });

                    public static LocString EFFECT = "A 3x1 Bunker Door that allows light to pass through and open faster.";
                }
                public class TINYTRANSPARENTBUNKERDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Transparent Bunker Door 1X2", "TinyTransparentBunkerDoor".ToUpperInvariant());

                    public static LocString DESC = string.Concat(new string[]
            {
            "Tiny Transparent bunker door is made of ",
            UI.FormatAsLink("Glass", "GLASS"),", ", UI.FormatAsLink("Plastic", "PLASTIC"),
            " and ",
            UI.FormatAsLink("Steel", "Steel".ToUpperInvariant()),
            " which allows light to pass through."
            });

                    public static LocString EFFECT = "A 2x1 Bunker Door that allows light to pass through and open faster.";
                }
                public class TRANSPARENTBUNKERDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Transparent Bunker Door 1X4", "BigTransparentBunkerDoor".ToUpperInvariant());

                    public static LocString DESC = string.Concat(new string[]
            {
            "Transparent bunker door is made of ",
            UI.FormatAsLink("Glass", "GLASS"),", ", UI.FormatAsLink("Plastic", "PLASTIC"),
            " and ",
            UI.FormatAsLink("Steel", "Steel".ToUpperInvariant()),
            " which allows light to pass through."
            });

                    public static LocString EFFECT = "A 4x1 Bunker Door that allows light to pass through and open faster.";
                }

                public class TRANSPARENTPNEUMATICDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Transparent Door", "TRANSPARENTPNEUMATICDOOR");

                    public static LocString DESC = string.Concat(new string[]
        {
            "Transparent door is made of ",
            UI.FormatAsLink("Glass", "GLASS"), UI.FormatAsLink(" Plastic", "PLASTIC"),
            " and ",
            UI.FormatAsLink("RefinedMetal", "RefinedMetal".ToUpperInvariant()),
            " which allows light to pass through and increases the Decor."
        });

                    public static LocString EFFECT = "Allow light to pass through and increase the Decor.";
                }
                public class TRANSPARENTDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Transparent Mechanized Airlock Door", "TransparentDoor".ToUpperInvariant());

                    public static LocString DESC = string.Concat(new string[]
         {
            "Transparent door is made of ",
            UI.FormatAsLink("Glass", "GLASS"), UI.FormatAsLink(" Plastic", "PLASTIC"),
            " and ",
            UI.FormatAsLink("RefinedMetal", "RefinedMetal".ToUpperInvariant()),
            " which allows light to pass through and increases the Decor."
        });

                    public static LocString EFFECT = "Allow light to pass through and increase the Decor.";
                }

                public class BIGTRANSPARENTDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Big Transparent Mechanized Airlock Door", "TransparentDoor".ToUpperInvariant());

                    public static LocString DESC = string.Concat(new string[]
         {
            "Big Transparent door is made of ",
            UI.FormatAsLink("Glass", "GLASS"), UI.FormatAsLink(" Plastic", "PLASTIC"),
            " and ",
            UI.FormatAsLink("RefinedMetal", "RefinedMetal".ToUpperInvariant()),
            " which allows light to pass through and increases the Decor."
        });

                    public static LocString EFFECT = "Allow light to pass through and increase the Decor.";
                }

                public class TINYTRANSPARENTDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Tiny Transparent Mechanized Airlock Door", "TinyTransparentDoor".ToUpperInvariant());

                    public static LocString DESC = string.Concat(new string[]
         {
            "Tiny Transparent door is made of ",
            UI.FormatAsLink("Glass", "GLASS"), UI.FormatAsLink(" Plastic", "PLASTIC"),
            " and ",
            UI.FormatAsLink("RefinedMetal", "RefinedMetal".ToUpperInvariant()),
            " which allows light to pass through and increases the Decor."
        });

                    public static LocString EFFECT = "Allow light to pass through and increase the Decor.";
                }


            }
        }

    }
}