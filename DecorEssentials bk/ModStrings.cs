using STRINGS;

namespace DecorEssentials
{
    public static class ModStrings
    {
        public class Options
        {
            public static LocString CATEGORY_ENABLES = "Enables Options";
            public static LocString CATEGORY_DECOR = "Decor Options";
            public static LocString CATEGORY_DECORMINUS1 = "Drab Decor";
            public static LocString CATEGORY_DECORMINUS2 = "Ugly Decor";
            public static LocString CATEGORY_DECORMINUS3 = "Terrible Decor";
            public static LocString NIGHTDECOR_TITLE = "Night Decor Perception";
            public static LocString NIGHTDECOR_TOOLTIP = "Duplicants perceive only 50% of the decor while sleeping.";
            public static LocString REMOVECAP_TITLE = "Remove Decor Cap from Hover Card";
            public static LocString REMOVECAP_TOOLTIP = "Removes the decor cap display from the hover card.";

            public static LocString CAPTOOLTIP_TITLE = "Show Decor Cap in Vitals Tooltip";
            public static LocString CAPTOOLTIP_TOOLTIP = "Adds the decor cap information to the vitals tooltip when decor exceeds the maximum.";

            public static LocString MAXDECOR_TITLE = "Maximum Decor Value";
            public static LocString MAXDECOR_TOOLTIP = "The maximum decor value used for morale bonuses (from 50 to 500).";

            public static LocString ENABLEHARDMODE_TITLE = "Positive Decor Items Count Only Once.";

            public static LocString ENABLEHARDMODE_TOOLTIP = "Identical decor items (only positives) count only once per cell. Use different types of decor to get more value. Negative decor still stacks normally.";

            public static LocString GLUEBOMBSCOUNTALL_TITLE = "StickerBomb Decor count all per cell.";

            public static LocString GLUEBOMBSCOUNTALL_TOOLTIP = "StickerBomb Decor count all per cell. Only if 'Positive Decor Items Count Only Once' is active.";

            public static LocString POSITIVECOLOR_TITLE = "Positive Decor Color";

            public static LocString POSITIVECOLOR_TOOLTIP = "Color of positive decor items in the overlay. Set alpha to 0 to disable the highlight.";

            public static LocString NEGATIVECOLOR_TITLE = "Negative Decor Color";

            public static LocString NEGATIVECOLOR_TOOLTIP = "Color of negative decor items in the overlay.";

            public static LocString DECORMORALE_TITLE = "Decor Morale";
            public static LocString DECORMORALE_TOOLTIP = "Applies decor levels with morale bonuses and penalties, including negative morale for bad decor.";

            public static LocString ENABLENOGREENDECOR_TITLE = "No Green Highlight on Decor";

            public static LocString ENABLENOGREENDECOR_TOOLTIP = "In the decor overlay, items influencing the hovered cell keep their normal color instead of the green highlight.";

            public static LocString DECORMINUS3_MIN_TITLE = "Terrible Decor - Minimum Decor";
            public static LocString DECORMINUS3_MIN_TOOLTIP = "Minimun Decor value at which the 'Terrible' penalty applies.";
            public static LocString DECORMINUS3_BONUS_TITLE = "Terrible Decor - Morale Penalty";
            public static LocString DECORMINUS3_BONUS_TOOLTIP = "Negative morale applied for terrible decor.";

            public static LocString DECORMINUS2_MIN_TITLE = "Ugly Decor - Minimum Decor";
            public static LocString DECORMINUS2_MIN_TOOLTIP = "Minimun Decor value at which the 'Ugly' penalty applies.";
            public static LocString DECORMINUS2_BONUS_TITLE = "Ugly Decor - Morale Penalty";
            public static LocString DECORMINUS2_BONUS_TOOLTIP = "Negative morale applied for ugly decor.";

            public static LocString DECORMINUS1_MIN_TITLE = "Drab Decor - Minimum Decor";
            public static LocString DECORMINUS1_MIN_TOOLTIP = "Minimun Decor value at which the 'Drab' penalty applies.";
            public static LocString DECORMINUS1_BONUS_TITLE = "Drab Decor - Morale Penalty";
            public static LocString DECORMINUS1_BONUS_TOOLTIP = "Negative morale applied for drab decor.";

        }


        public static LocString HARDMODE_NOTICE = "Identical Decor Items Count Only Once.";


        public static LocString DECORMINUS1_NAME = "Last Cycle's Decor: Drab";
        public static LocString DECORMINUS1_TOOLTIP = string.Concat(new string[]
            {
            "This Duplicant thought that the overall ",
            STRINGS.UI.PRE_KEYWORD,
            "Decor",
            STRINGS.UI.PST_KEYWORD,
            " yesterday could use some improvement"
            });
        public static LocString DECORMINUS2_NAME = "Last Cycle's Decor: Ugly";
        public static LocString DECORMINUS2_TOOLTIP = string.Concat(new string[]
            {
            "This Duplicant thought that the overall ",
            STRINGS.UI.PRE_KEYWORD,
            "Decor",
            STRINGS.UI.PST_KEYWORD,
            " yesterday was very poor"
            });

        public class DecorMinus3
        {

            public static LocString DECORMINUS3_NAME = "Last Cycle's Decor: Terrible";

            public static LocString DECORMINUS3_TOOLTIP = string.Concat(new string[]
            {
                    "This Duplicant thought the overall ",
                    UI.PRE_KEYWORD,
                    "Decor",
                    UI.PST_KEYWORD,
                    " yesterday was downright depressing"
            });
        }


    }
}