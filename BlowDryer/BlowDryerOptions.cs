using System;
using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace BlowDryer
{
    [JsonObject]
    //[RestartRequired]
	[ConfigFile("config.json", true)]
	public class BlowDryerOptions : SingletonOptions<BlowDryerOptions>
	{

		[Option("STRINGS.MENUCONFIGS.BLOWDRYER.MORALE_TITLE", "STRINGS.MENUCONFIGS.BLOWDRYER.MORALE_TOOLTIP", "Blow Dryer")]
		[JsonProperty]
		public bool MoraleEnabled { get; set; } = true;

		[Option("STRINGS.MENUCONFIGS.BLOWDRYER.DECORENABLE_TITLE", "STRINGS.MENUCONFIGS.BLOWDRYER.DECORENABLE_TOOLTIP", "Blow Dryer")]
		[JsonProperty]
		public bool DecorEnabled { get; set; } = true;

		[Option("STRINGS.MENUCONFIGS.BLOWDRYER.WAIT_TITLE", "STRINGS.MENUCONFIGS.BLOWDRYER.WAIT_TOOLTIP", "Blow Dryer")]
		[JsonProperty]
		public bool Wait { get; set; } = false;

		[Option("STRINGS.MENUCONFIGS.BLOWDRYER.BONUS_TITLE", "STRINGS.MENUCONFIGS.BLOWDRYER.BONUS_TOOLTIP", "Blow Dryer")]
		[Limit(1.0, 10.0, 1)]
		[JsonProperty]
		public float Morale { get; set; } = 1f;

        [Option("STRINGS.MENUCONFIGS.BLOWDRYER.DECOR_TITLE", "STRINGS.MENUCONFIGS.BLOWDRYER.DECOR_TOOLTIP", "Blow Dryer")]
		[Limit(1.0, 20.0, 1)]
		[JsonProperty]
		public float Decor { get; set; } = 10f;


	}
    public static class ConfigsClass
    {
        public static BlowDryerOptions Configs { get; set; }

        public static void ReadSettings()
        {
            Configs = POptions.ReadSettings<BlowDryerOptions>();
            if (Configs == null)
            {
                Configs = new BlowDryerOptions();
            }
        }
    }
} 