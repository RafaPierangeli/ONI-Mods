using STRINGS;

namespace BlowDryer
{
    public class STRINGS
    {
        public class BUILDINGS
        {

            public class PREFABS
            {
                public class BLOWDRYER
                {
                    public static LocString NAME = UI.FormatAsLink("Blow Dryer", "BLOWDRYER");

                    public static LocString DESC = "Removes soggy feet debuff and sopping wet debuff from duplicants who use it.";

                    public static LocString EFFECT = string.Concat(new string[]
                    {
                    " Uses ",
                    UI.FormatAsLink("Power", "POWER"),
                    ".\n\nHeats duplicants."
                    }
                    );
                }
            }
        }

        public class DUPLICANTS
        {

            public class MODIFIERS
            {
                public class GREATHAIR
                {
                    public static LocString NAME = "Fabulous Hair";

                    public static LocString TOOLTIP = "This duplicant is feeling particularly good about their hair.";
                }
            }

        }

        public class MENUCONFIGS
        {
            public class BLOWDRYER
            {
                public static LocString MORALE_TITLE = "Active Morale Bonus";

                public static LocString MORALE_TOOLTIP = "Should duplicants recieve a morale bonus from Fabulous Hair.";

                public static LocString DECORENABLE_TITLE = "Active Decor Bonus";

                public static LocString DECORENABLE_TOOLTIP = "Should duplicants recieve a decor bonus from Fabulous Hair.";

                public static LocString WAIT_TITLE = "Enable Queuing";

                public static LocString WAIT_TOOLTIP = "Should duplicants wait in line for blow dryers";

                public static LocString BONUS_TITLE = "Morale Bonus Quality";

                public static LocString BONUS_TOOLTIP = "How much morale duplicants with Fabulous Hair recieve.";

                public static LocString DECOR_TITLE = "Decor Bonus Amount";

                public static LocString DECOR_TOOLTIP = "How much decor bonus duplicants with Fabulous Hair recieve.";

            }


        }

    }
}