using System;
using STRINGS;

namespace CritterProofDoors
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
                public class CRITTERPROOFDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Critter Proof Door", "CritterProofDoor".ToUpperInvariant());

                    public static LocString DESC = UI.FormatAsLink("Critters", "CREATURES") + " must hate the sight of this...";

                    public static LocString EFFECT = string.Concat(new string[]
		{
			"Unpassable by ",
			UI.FormatAsLink("Critters", "CREATURES"),
			", even when open.\n\nActs like a Pneumatic Door to Duplicants, ",
			UI.FormatAsLink("Liquids", "ELEMENTS_LIQUID"),
			" & ",
			UI.FormatAsLink("Gases", "ELEMENTS_GAS"),
			". However, whilst ",
			UI.FormatAsLink("Critters", "CREATURES"),
			" won't walk through pneumatic doors on auto they won't walk through these critter proof doors, even when open."
		});
                }

                public class CRITTERPROOFPRESSUREDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Critter Proof Mechanized Airlock", "CritterProofPressureDoor".ToUpperInvariant());

                    public static LocString DESC = UI.FormatAsLink("Critters", "CREATURES") + " are obviously scared of getting crushed.";

                    public static LocString EFFECT = string.Concat(new string[]
		{
			"Unpassable by ",
			UI.FormatAsLink("Critters", "CREATURES"),
			", even when open.\n\nActs like a Mechanized Airlock to Duplicants, ",
			UI.FormatAsLink("Liquids", "ELEMENTS_LIQUID"),
			" & ",
			UI.FormatAsLink("Gases", "ELEMENTS_GAS"),
			"."
		});
                }

                public class CRITTERPROOFMANUALPRESSUREDOOR
                {
                    public static LocString NAME = UI.FormatAsLink("Critter Proof Manual Airlock", "CritterProofManualPressureDoor".ToUpperInvariant());

                    public static LocString DESC = UI.FormatAsLink("Critters", "CREATURES") + " are obviously scared of the noise this door makes...";

                    public static LocString EFFECT = string.Concat(new string[]
		{
			"Unpassable by ",
			UI.FormatAsLink("Critters", "CREATURES"),
			", even when open.\n\nActs like a Manual Airlock to Duplicants, ",
			UI.FormatAsLink("Liquids", "ELEMENTS_LIQUID"),
			" & ",
			UI.FormatAsLink("Gases", "ELEMENTS_GAS"),
			"."
		});
                }


            }
        }

    }
}