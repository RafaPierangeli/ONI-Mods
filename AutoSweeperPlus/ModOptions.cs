using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace AutoSweeperPlus
{
	[JsonObject]
	[ConfigFile("config.json", true)]
	public class ModOptions
	{
		[JsonProperty]
		[Option("STRINGS.AUTOSWEEPERPLUS.OPTIONS.DEFAULTENABLED.NAME",
		        "STRINGS.AUTOSWEEPERPLUS.OPTIONS.DEFAULTENABLED.TOOLTIP", null)]
		public bool DefaultEnabled { get; set; }

		[JsonProperty]
		[Option("STRINGS.AUTOSWEEPERPLUS.OPTIONS.MODE.NAME",
		        "STRINGS.AUTOSWEEPERPLUS.OPTIONS.MODE.TOOLTIP", null)]
		public HarvestMode Mode { get; set; }

		[JsonProperty]
		[Option("STRINGS.AUTOSWEEPERPLUS.OPTIONS.DEFAULTRANGE.NAME",
		        "STRINGS.AUTOSWEEPERPLUS.OPTIONS.DEFAULTRANGE.TOOLTIP", null)]
		[Limit(1, 10)]
		public int DefaultRange { get; set; }

		[JsonProperty]
		[Option("STRINGS.AUTOSWEEPERPLUS.OPTIONS.DURATION.NAME",
		        "STRINGS.AUTOSWEEPERPLUS.OPTIONS.DURATION.TOOLTIP", null)]
		[Limit(1f, 30f)]
		public float Duration { get; set; }

		[JsonProperty]
		[Option("STRINGS.AUTOSWEEPERPLUS.OPTIONS.REQUIREIDLE.NAME",
		        "STRINGS.AUTOSWEEPERPLUS.OPTIONS.REQUIREIDLE.TOOLTIP", null)]
		public bool RequireIdle { get; set; }

		[JsonProperty]
		[Option("STRINGS.AUTOSWEEPERPLUS.OPTIONS.ANIMATEARM.NAME",
		        "STRINGS.AUTOSWEEPERPLUS.OPTIONS.ANIMATEARM.TOOLTIP", null)]
		public bool AnimateArm { get; set; }

		[JsonProperty]
		[Option("STRINGS.AUTOSWEEPERPLUS.OPTIONS.POPFX.NAME",
		        "STRINGS.AUTOSWEEPERPLUS.OPTIONS.POPFX.TOOLTIP", null)]
		public bool PopFx { get; set; }

		[JsonProperty]
		[Option("STRINGS.AUTOSWEEPERPLUS.OPTIONS.SALVAGEHUSK.NAME",
		        "STRINGS.AUTOSWEEPERPLUS.OPTIONS.SALVAGEHUSK.TOOLTIP", null)]
		public bool SalvagePlantHusk { get; set; }

		[JsonProperty]
		[Option("STRINGS.AUTOSWEEPERPLUS.OPTIONS.USERMENU.NAME",
		        "STRINGS.AUTOSWEEPERPLUS.OPTIONS.USERMENU.TOOLTIP", null)]
		public bool ShowUserMenuButton { get; set; }

		public ModOptions()
		{
			this.DefaultEnabled = true;
			this.Mode = HarvestMode.FollowPlant;
			this.DefaultRange = 4;
			this.Duration = 10f;
			this.RequireIdle = true;
			this.AnimateArm = true;
			this.PopFx = true;
			this.SalvagePlantHusk = true;
			this.ShowUserMenuButton = true;
		}
	}
    public enum HarvestMode
	{
		[Option("STRINGS.AUTOSWEEPERPLUS.OPTIONS.MODE_FOLLOW.NAME",
		        "STRINGS.AUTOSWEEPERPLUS.OPTIONS.MODE_FOLLOW.TOOLTIP", null)]
		FollowPlant,

		[Option("STRINGS.AUTOSWEEPERPLUS.OPTIONS.MODE_ALL.NAME",
		        "STRINGS.AUTOSWEEPERPLUS.OPTIONS.MODE_ALL.TOOLTIP", null)]
		AllRipe
	}
}