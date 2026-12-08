using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace DecorDeath
{
    [JsonObject]
    //[RestartRequired]
    [ConfigFile("config.json", true)]
    public class DecorDeathOptions : SingletonOptions<DecorDeathOptions>, IOptions
    {

        private const string CATEGORY = "STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.TITLE";

        [Option("STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.ENABLEDAMAGE_NAME",
                "STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.ENABLEDAMAGE_TOOLTIP", CATEGORY)]
        [JsonProperty]
        public bool EnableDamage { get; set; } = true;

        [Option("STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.MINDECOR_NAME",
                "STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.MINDECOR_TOOLTIP", CATEGORY)]
        [Limit(-1000f, -100f, 10f)]
        [JsonProperty]
        public float MinDecor { get; set; } = -500f;

        [Option("STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.BASEDAMAGE_NAME",
                "STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.BASEDAMAGE_TOOLTIP", CATEGORY)]
        [Limit(0f, 10f, 1f)]
        [JsonProperty]
        public float BaseDamage { get; set; } = 2f;

        [Option("STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.DAMAGESCALE_NAME",
                "STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.DAMAGESCALE_TOOLTIP", CATEGORY)]
        [Limit(0f, 10f, 1f)]
        [JsonProperty]
        public float DamageScale { get; set; } = 1f;

        [Option("STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.DECORSTEP_NAME",
                "STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.DECORSTEP_TOOLTIP", CATEGORY)]
        [Limit(5f, 100f, 5f)]
        [JsonProperty]
        public float DecorStep { get; set; } = 50f;

        [Option("STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.MAXDAMAGE_NAME",
                "STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.MAXDAMAGE_TOOLTIP", CATEGORY)]
        [Limit(0f, 20f, 1f)]
        [JsonProperty]
        public float MaxDamage { get; set; } = 20f;

        [Option("STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.DAMAGEINTERVAL_NAME",
                "STRINGS.MENUCONFIGS.DECORDEATH.DAMAGE.DAMAGEINTERVAL_TOOLTIP", CATEGORY)]
        [Limit(1f, 300f, 1f)]
        [JsonProperty]
        public float DamageInterval { get; set; } = 5f;

        public IEnumerable<IOptionsEntry> CreateOptions()
        {
            yield break;
        }

        public void OnOptionsChanged()
        {
            ConfigsClass.ReadSettings();
        }

        internal static DecorDeathProfile CurrentProfile
    {
        get
        {
            var config = ConfigsClass.Configs ?? new DecorDeathOptions();
            return new DecorDeathProfile(
                config.MinDecor, config.BaseDamage, config.DamageScale,
                config.DecorStep, config.MaxDamage, config.DamageInterval,
                config.EnableDamage);
        }
    }
    }

    public static class ConfigsClass
    {
        public static DecorDeathOptions Configs { get; set; }

        public static void ReadSettings()
        {
            Configs = POptions.ReadSettings<DecorDeathOptions>();
            if (Configs == null)
            {
                Configs = new DecorDeathOptions();
            }
        }
    }
}