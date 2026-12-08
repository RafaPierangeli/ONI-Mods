using System;

namespace STRINGS.MOD_HOLDCONSTRUCTION
{
	// Token: 0x02000002 RID: 2
	public static class STATUSITEMS
	{
		// Token: 0x02000003 RID: 3
		public static class CONSTRUCTIONHELD
		{
			// Token: 0x04000001 RID: 1
			public static LocString NAME = "Construction Held";

			// Token: 0x04000002 RID: 2
			public static LocString TOOLTIP = "Building will not be completed until construction is resumed";
		}

		// Token: 0x02000004 RID: 4
		public static class DECONSTRUCTANDHOLD
		{
			// Token: 0x04000003 RID: 3
			public static LocString NAME = "Retaining Construction Materials";

			// Token: 0x04000004 RID: 4
			public static LocString TOOLTIP = "Construction materials will be held at the deconstruction site, ready for rebuilding";
		}
	}
}
