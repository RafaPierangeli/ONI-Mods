using STRINGS;

namespace NewSkills
{
    public static class ModStrings
    {
        
        public class CHORE
        {
            // DigTimeMultiplier
            public static LocString DESCRIPTION = "Requires Long Arms";


        }
        public class SKILLGROUP
        {
            public static LocString NAME = "Mindset";

            public static LocString DESC = " Mental discipline — skills of joy, calm and extended reach.";
        }
        public class DUPLICANTS
        {
            public static class ATTRIBUTES
{
    public static class DIGGING_EFFICIENCY
    {
        public static LocString LINE_TOTAL = "Digging efficiency: {0}%";
        public static LocString LINE_BASE = "Base yield: {0}%";
        public static LocString LINE_ATTRIBUTE = "Digging attribute: +{0}% (max. {1}%)";
        public static LocString LINE_PERKS = "Excavation perks: +{0}%";

        public static LocString POPUP = "Mass:{0}%";
    }
}
            public class TRAITS
            {
                public static class MINDLESS
                {
                    public static LocString NAME = "Mindless";
                    public static LocString DESC =
                        "This duplicant's mind drifts away from anything that isn't hands-on work. " +
                        "Cannot learn Mindset skills.";
                    public static LocString SHORT_DESC = "Cannot learn Mindset skills";
                }

                public static class GRANTSKILL_NEUTRONIUM
{
    public static LocString NAME = "Skilled: Neutronium Demolish";
    public static LocString DESC = "This duplicant arrived already knowing how to demolish neutronium.";

    public static LocString SHORT_DESC = "Starts with a Tier 4 <b>Skill</b>";

				public static LocString SHORT_DESC_TOOLTIP = STRINGS.DUPLICANTS.TRAITS.GRANTED_SKILL_SHARED_SHORT_DESC_TOOLTIP;
}

public static class GRANTSKILL_JOYPEAKS
{
    public static LocString NAME = "Skilled: Joy Peaks";
    public static LocString DESC = "Double the chance to duplicants overjoyed.";

    public static LocString SHORT_DESC = "Starts with a Tier 2 <b>Skill</b>";

				public static LocString SHORT_DESC_TOOLTIP = STRINGS.DUPLICANTS.TRAITS.GRANTED_SKILL_SHARED_SHORT_DESC_TOOLTIP;
}

public static class GRANTSKILL_LONGREACHDIGGINGSKILL
{
    public static LocString NAME = "Skilled: Long Arms";
    public static LocString DESC = "Allows for excavating, building, deconstructing, and supplying one cell beyond the normal range.";

    public static LocString SHORT_DESC = "Starts with a Tier 2 <b>Skill</b>";

				public static LocString SHORT_DESC_TOOLTIP = STRINGS.DUPLICANTS.TRAITS.GRANTED_SKILL_SHARED_SHORT_DESC_TOOLTIP;
}

public static class GRANTSKILL_HAULING3
{
    public static LocString NAME = "Skilled: Improved Carrying III";
    public static LocString DESC = "Big increases a Duplicant's carrying capacity for even swifter deliveries.";

    public static LocString SHORT_DESC = "Starts with a Tier 3 <b>Skill</b>";

				public static LocString SHORT_DESC_TOOLTIP = STRINGS.DUPLICANTS.TRAITS.GRANTED_SKILL_SHARED_SHORT_DESC_TOOLTIP;
}


            }

            public class PERKS
            {
                public class LONGREACHDIGGING
                {
                    public static LocString NAME = "Long Arms";
                    public static LocString DESCRIPTION = "+ 1 of cell of range.";
                }

                public static class OPTIMIZEDDIGGINGSKILL
				{
					public static LocString DESCRIPTION = "This duplicant digs slightly more efficiently thanks to an optimized technique, recovering +5% more materials.";
				}

				public static class SUPEROPTIMIZEDDIGGINGSKILL
				{
					public static LocString DESCRIPTION = "Digging performance is further improved thanks to advanced methods, recovering an additional +10% materials.";
				}

				public static class ULTRAOPTIMIZEDDIGGINGSKILL
				{
					public static LocString DESCRIPTION = "Highly efficient digging thanks to state-of-the-art optimization, recovering up to +20% more materials.";
				}

                public class INCREASECARRYAMOUNTBIG
                {
                    public static LocString NAME = UI.FormatAsLink("Improved Carrying III", "HAULING3");

                    public static LocString DESCRIPTION = "Big increases a Duplicant's strength and carrying capacity for even swifter deliveries";
                }

                public class INCREASELEARNINGSMALL2
                {
                    public static LocString NAME = UI.FormatAsLink("Joy Peaks", "JOYPEAKSSKILL");

                    public static LocString DESCRIPTION = "Up the chance to duplicants overjoyed.";
                }

                public class INCREASELEARNINGMEDIUM2
                {
                    public static LocString NAME = UI.FormatAsLink("Stay Calm", "STAYCALMSKILL");

                    public static LocString DESCRIPTION = "Add -5% the stress per cicle to this duplicant.";
                }

                public class NOSUITSWIMPENALTY
                {
                    //public static LocString NAME = UI.FormatAsLink("Improved Carrying III", "HAULING3");
                    public static LocString DESCRIPTION = "Remove all Atmo Suit Swim Penalty";
                }
                public class STYLES
                {
                    public static LocString NAME = UI.FormatAsLink("Very Stylish", "STYLISHSKILL");

                    public static LocString DESCRIPTION = "Remove 5% of stress per cicle.";
                }

                public class STIMULUS
                {
                    public static LocString NAME = UI.FormatAsLink("Stimulus", "STIMULUSSKILL");

                    public static LocString DESCRIPTION = "This duplicate has more stimulus than normal in its brain.";
                }
                
                public class JOYPEAKS
                {
                    public static LocString NAME = UI.FormatAsLink("Joy Peaks", "JOYPEAKSSKILL");
                    public static LocString DESCRIPTION = "Doubles the Overjoyed chance. Peaks of Happy!";
                }
                public class STAYCALM
                {
                    public static LocString NAME = UI.FormatAsLink("Stay Calm", "STAYCALMSKILL");

                    public static LocString DESCRIPTION = "Remove 5% of stress per cicle.";
                }

                public class OIL
                {
                    public static LocString NAME = UI.FormatAsLink("Oil Stymulus", "STIMULUSBIONICSKILL");

                    public static LocString DESCRIPTION = "Remove 5% of stress per cicle.";
                }

                public class LEADSKIN
                {
                    public static LocString NAME = UI.FormatAsLink("Lead Skin", "LEADSKIN");

                    public static LocString DESCRIPTION = "+25% Radiation Resistance: absorbs 25% less ambient radiation.";
                }
                public class RADMETABOLISM
                {
                    public static LocString NAME = UI.FormatAsLink("Atomic Metabolism", "RADMETABOLISM");

                    public static LocString DESCRIPTION = "Flushes accumulated radiation at +0.5 rads per second.";
                }


            }

            public class SKILLS
            {
                public class LONGREACHDIGGING
                {
                    public static LocString NAME = UI.FormatAsLink("Long Arms", "LONGREACHDIGGINGSKILL");
                    public static LocString DESCRIPTION = "Allows for excavating, building, deconstructing, and supplying one cell beyond the normal range.";
                }

                public static class OPTIMIZEDDIGGINGSKILL
				{
					public static LocString NAME = "Optimized Digging";

					public static LocString DESCRIPTION = "Increases the amount of material recovered by 5%.";
				}

				public static class SUPEROPTIMIZEDDIGGINGSKILL
				{
					public static LocString NAME = "Super Optimized Digging";

					public static LocString DESCRIPTION = "Increases the amount of material recovered by 10%.";
				}

				public static class ULTRAOPTIMIZEDDIGGINGSKILL
				{
					public static LocString NAME = "Ultra Optimized Digging";

					public static LocString DESCRIPTION = "Increases the amount of material recovered by 20%.";
				}

                public class HAULING3
                {
                    public static LocString NAME = UI.FormatAsLink("Improved Carrying III", "HAULING3");

                    public static LocString DESCRIPTION = "Big increases a Duplicant's carrying capacity for even swifter deliveries.";
                }

                public class NOSUITSWIMPENALTY
                {
                    public static LocString NAME = UI.FormatAsLink("Suit Swimmer Training", "NOSUITSWIMPENALTYSKILL");

                    public static LocString DESCRIPTION = "Suits equipped by this Duplicant not applie Swimmer Penalty";
                }

                public class STYLES
                {
                    public static LocString NAME = UI.FormatAsLink("Very Stylish", "STYLISHSKILL");

                    public static LocString DESCRIPTION = "This duplicate thinks he’s very stylish.";
                }

                public class STIMULUS
                {
                    public static LocString NAME = UI.FormatAsLink("Stimulus", "STIMULUSKILL");

                    public static LocString DESCRIPTION = "This duplicate has more stimulus than normal in its brain.";
                }
                public class STAYCALM
                {
                    public static LocString NAME = UI.FormatAsLink("Stay Calm", "STAYCALMSKILL");

                    public static LocString DESCRIPTION = "Add -5% the stress per cicle to this duplicant.";
                }
                public class JOYPEAKS
                {
                    public static LocString NAME = UI.FormatAsLink("Joy Peaks", "JOYPEAKSSKILL");

                    public static LocString DESCRIPTION = "Up the chance to duplicants overjoyed.";
                }

                public class LONGREACHDIGGINGBIONIC
                {
                    public static LocString NAME = UI.FormatAsLink("Long Arms", "LONGREACHDIGGINGSKILL");
                    public static LocString DESCRIPTION = "Allows for excavating, building, deconstructing, and supplying one cell beyond the normal range.";
                }

                public class LEADSKIN
                {
                    public static LocString NAME = UI.FormatAsLink("Lead Skin", "LEADSKIN");

                    public static LocString DESCRIPTION = "Prolonged exposure to radioactive zones hardened this duplicant's skin. " +
        "They absorb 25% less ambient radiation — the first step toward working " +
        "near uranium, reactors and irradiated ruins without relying on suits.";
                }

                public class RADMETABOLISM
                {
                    public static LocString NAME = UI.FormatAsLink("Atomic Metabolism", "RADMETABOLISM");
                    public static LocString DESCRIPTION = "This duplicant's body has learned to process accumulated radiation, flushing it " +
        "out constantly before it causes sickness. The absorbed dose drops even during " +
        "exposure — and recovery after leaving the zone is much faster.";
                }

                public class LEADSKINBIONICSKILL
                {
                    public static LocString NAME = UI.FormatAsLink("Lead Skin", "LEADSKIN");

                    public static LocString DESCRIPTION = "Prolonged exposure to radioactive zones hardened this duplicant's skin. " +
        "They absorb 25% less ambient radiation — the first step toward working " +
        "near uranium, reactors and irradiated ruins without relying on suits.";
                }

                public class RADMETABOLISMBIONICSKILL
                {
                    public static LocString NAME = UI.FormatAsLink("Atomic Metabolism", "RADMETABOLISM");
                    public static LocString DESCRIPTION = "This duplicant's body has learned to process accumulated radiation, flushing it " +
        "out constantly before it causes sickness. The absorbed dose drops even during " +
        "exposure — and recovery after leaving the zone is much faster.";
                }

                public static class NEUTRONIUM
                {
                    public static LocString NAME = "Demolish Neutronium";
                    public static LocString DESCRIPTION =
                        "This duplicant learned to read the impossible lattice of neutronium and tear " +
                        "it apart, one chunk at a time. Allows excavating neutronium — the indestructible " +
                        "material sealing map borders and geyser casings.";
                }
            }
        }
    }
}