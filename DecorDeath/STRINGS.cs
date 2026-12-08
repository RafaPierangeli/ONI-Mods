using System;


namespace DecorDeath
{
    public class STRINGS
    {
        public static string PRE_KEYWORD = "<style=\"KKeyword\">";
        public static string PST_KEYWORD = "</style>";

        public class UI
        {
            public class FRONTEND
            {
                public class CUSTOMGAMESETTINGSSCREEN
                {
                    public class SETTINGS
                    {
                        public class DECORDEATHGRACEPERIOD
                        {
                            public static LocString NAME = "Decor Grace Period";

                            public static LocString TOOLTIP = "Adjusts how long Duplicants remain protected from <i>Decor Death</i> at the start of a colony";
                            public static class LEVELS
                            {
                                public static class OFF
                                {
                                    public static LocString NAME = "Off";

                                    public static LocString TOOLTIP = "Duplicants will not be affected by negative decor at all";

                                }
                            }
                        }
                    }
                }
            }

        }


        public static class DECOR_DEATH
        {
            public static class STATUS
            {

                public static LocString DECORKEYWORD = PRE_KEYWORD + "Decor" + PST_KEYWORD;
                public static LocString DECORHAZARDIMMUNITYTEXT = "Immune to " + DECORKEYWORD + " hazards";

                public class DECORDEATH
                {
                    public static LocString NAME = "Unbearable Decor";

                    public static LocString TOOLTIP = "Current environmental " + DECORKEYWORD + " is perilously low";

                    public static LocString NOTIFICATIONTOOLTIP = "Atrocious " + DECORKEYWORD + " is hurting these Duplicants:";
                }
                public static class MESMERIZED
                {
                    public static LocString NAME = "Fascinated";

                    public static LocString NAME_WITH_WORLD = "Fascinated by {0}";

                    public static LocString TOOLTIP =
                        "This Duplicant is fascinated by the sights of a newly visited world.";

                    public static LocString TOOLTIP_WITH_WORLD =
                        "This Duplicant is fascinated by the sights of a newly visited world. <b>{0}</b>\n\n{1}\n    • {2}\n\n{3}";
                }

                public static class DAZZLED
                {
                    public static LocString NAME = "Dazzled";

                    public static LocString NAME_WITH_WORLD = "{0}\n\n{1}\n    • {2}\n\nCurrent exposure to {3} {4} is <b>{5}</b> immunity\n{6}";

                    public static LocString TOOLTIP =
                        "This Duplicant was positively blinded by pretty " + DECORKEYWORD;
                }
            }
        }
    
        public class MENUCONFIGS
{
    public static class DECORDEATH
    {
        public static class DAMAGE
        {
            public static LocString TITLE = "Damage Configurations";

            public static LocString ENABLEDAMAGE_NAME = "Enable Damage";

            public static LocString ENABLEDAMAGE_TOOLTIP =
                "When disabled, Duplicants take no health damage from poor Decor. Status items, attribute penalties and stress still apply.";

            public static LocString MINDECOR_NAME = "Minimum Decor";

            public static LocString MINDECOR_TOOLTIP =
                "Decor value at which damage starts. Duplicants below this value take damage; above it, none. Default: -500.";

            public static LocString BASEDAMAGE_NAME = "Base Damage";

            public static LocString BASEDAMAGE_TOOLTIP =
                "Damage applied at the very first step, exactly at the Minimum Decor threshold. Default: 2.";

            public static LocString DAMAGESCALE_NAME = "Damage Scale";

            public static LocString DAMAGESCALE_TOOLTIP =
                "Extra damage added for each Decor step below the threshold. Default: 1.";

            public static LocString DECORSTEP_NAME = "Decor Step";

            public static LocString DECORSTEP_TOOLTIP =
                "How many Decor points separate one damage tier from the next. Smaller values ramp damage faster. Default: 50.";

            public static LocString MAXDAMAGE_NAME = "Maximum Damage";

            public static LocString MAXDAMAGE_TOOLTIP =
                "Hard cap on damage per application, no matter how bad the Decor gets. Default: 20.";

            public static LocString DAMAGEINTERVAL_NAME = "Damage Interval (seconds)";

            public static LocString DAMAGEINTERVAL_TOOLTIP =
                "Seconds between each damage application. Values below 1 behave as 1. Default: 5.";
        }
    }
}
    }
}