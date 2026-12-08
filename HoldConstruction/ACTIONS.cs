using System;

namespace STRINGS.MOD_HOLDCONSTRUCTION
{
	// Token: 0x02000005 RID: 5
	public static class ACTIONS
	{
		// Token: 0x02000006 RID: 6
		public static class HOLD_CONSTRUCTION
		{
			// Token: 0x04000005 RID: 5
			public static LocString NAME = "Hold Construction";

			// Token: 0x04000006 RID: 6
			public static LocString TOOLTIP = "Deliver materials but do not complete construction";

			// Token: 0x04000007 RID: 7
			public static LocString NAME_OFF = "Finish Construction";

			// Token: 0x04000008 RID: 8
			public static LocString TOOLTIP_OFF = "Complete construction task";
		}

		// Token: 0x02000007 RID: 7
		public static class DECONSTRUCT_AND_HOLD
		{
			// Token: 0x04000009 RID: 9
			public static LocString NAME = "Hold Materials";

			// Token: 0x0400000A RID: 10
			public static LocString TOOLTIP = "Hold building materials in unfinished building after deconstruction";

			// Token: 0x0400000B RID: 11
			public static LocString NAME_OFF = "Drop Materials";

			// Token: 0x0400000C RID: 12
			public static LocString TOOLTIP_OFF = "Recover building materials after deconstruction";
		}
	}
}