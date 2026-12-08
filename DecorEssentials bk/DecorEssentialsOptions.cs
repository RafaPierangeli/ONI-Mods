using System.Collections.Generic;
using Newtonsoft.Json;
using PeterHan.PLib.Options;
using UnityEngine;

namespace DecorEssentials
{
    [JsonObject]
    [ConfigFile("config.json", true)]
    public class DecorEssentialsOptions : SingletonOptions<DecorEssentialsOptions>, IOptions
    {
        [Option("DecorEssentials.ModStrings.Options.NIGHTDECOR_TITLE", "DecorEssentials.ModStrings.Options.NIGHTDECOR_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_ENABLES")]
        [JsonProperty]
        public bool EnableNightDecor { get; set; } = true;

        [Option("DecorEssentials.ModStrings.Options.DECORMORALE_TITLE", "DecorEssentials.ModStrings.Options.DECORMORALE_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_ENABLES")]
        [JsonProperty]
        public bool EnableDecorMorale { get; set; } = true;

        [Option("DecorEssentials.ModStrings.Options.REMOVECAP_TITLE", "DecorEssentials.ModStrings.Options.REMOVECAP_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_ENABLES")]
        [JsonProperty]
        public bool EnableRemoveDecorCap { get; set; } = true;

        [Option("DecorEssentials.ModStrings.Options.CAPTOOLTIP_TITLE", "DecorEssentials.ModStrings.Options.CAPTOOLTIP_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_ENABLES")]
        [JsonProperty]
        public bool EnableDecorCapTooltip { get; set; } = true;

        [Option("DecorEssentials.ModStrings.Options.ENABLEHARDMODE_TITLE", "DecorEssentials.ModStrings.Options.ENABLEHARDMODE_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_ENABLES")]
        [JsonProperty]
        public bool EnableHardMode { get; set; } = true;

        [Option("DecorEssentials.ModStrings.Options.GLUEBOMBSCOUNTALL_TITLE", "DecorEssentials.ModStrings.Options.GLUEBOMBSCOUNTALL_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_ENABLES")]
        [JsonProperty]
        public bool GlueBombsCountAll { get; set; } = false;


        [Option("DecorEssentials.ModStrings.Options.MAXDECOR_TITLE", "DecorEssentials.ModStrings.Options.MAXDECOR_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_DECOR")]
        [Limit(50, 500)]
        [JsonProperty]
        public int MaximumDecor { get; set; } = 250;

        // ===== Cores do overlay de decoração =====
        [Option("DecorEssentials.ModStrings.Options.POSITIVECOLOR_TITLE", "DecorEssentials.ModStrings.Options.POSITIVECOLOR_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_DECOR")]
        [JsonProperty]
        public Color32 PositiveColor { get; set; } = DecorPalette.PositiveDefault;


        // [Option("DecorEssentials.ModStrings.Options.NEGATIVECOLOR_TITLE", "DecorEssentials.ModStrings.Options.NEGATIVECOLOR_TOOLTIP")]
        // [JsonProperty]
        // public Color32 NegativeColor { get; set; } = DecorPalette.NegativeDefault;

        // ===== Terrível (DecorMinus3) =====
        [Option("DecorEssentials.ModStrings.Options.DECORMINUS3_MIN_TITLE", "DecorEssentials.ModStrings.Options.DECORMINUS3_MIN_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_DECORMINUS3")]
        [Limit(-500, -250)]
        [JsonProperty]
        public int DecorMinus3Min { get; set; } = -300;

        [Option("DecorEssentials.ModStrings.Options.DECORMINUS3_BONUS_TITLE", "DecorEssentials.ModStrings.Options.DECORMINUS3_BONUS_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_DECORMINUS3")]
        [Limit(-15, -1)]
        [JsonProperty]
        public int DecorMinus3Bonus { get; set; } = -5;

        // ===== Feio (DecorMinus2) =====
        [Option("DecorEssentials.ModStrings.Options.DECORMINUS2_MIN_TITLE", "DecorEssentials.ModStrings.Options.DECORMINUS2_MIN_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_DECORMINUS2")]
        [Limit(-250, -101)]
        [JsonProperty]
        public int DecorMinus2Min { get; set; } = -150;

        [Option("DecorEssentials.ModStrings.Options.DECORMINUS2_BONUS_TITLE", "DecorEssentials.ModStrings.Options.DECORMINUS2_BONUS_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_DECORMINUS2")]
        [Limit(-10, -1)]
        [JsonProperty]
        public int DecorMinus2Bonus { get; set; } = -3;

        // ===== Sem graça (DecorMinus1) =====
        [Option("DecorEssentials.ModStrings.Options.DECORMINUS1_MIN_TITLE", "DecorEssentials.ModStrings.Options.DECORMINUS1_MIN_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_DECORMINUS1")]
        [Limit(-100, -1)]
        [JsonProperty]

        public int DecorMinus1Min { get; set; } = -50;

        [Option("DecorEssentials.ModStrings.Options.DECORMINUS1_BONUS_TITLE", "DecorEssentials.ModStrings.Options.DECORMINUS1_BONUS_TOOLTIP", "DecorEssentials.ModStrings.Options.CATEGORY_DECORMINUS1")]
        [Limit(-10, -1)]
        [JsonProperty]
        public int DecorMinus1Bonus { get; set; } = -1;

        public IEnumerable<IOptionsEntry> CreateOptions()
        {
            yield break;
        }

        public void OnOptionsChanged()
        {
            ConfigsClass.ReadSettings();
        }

        // internal static float MaximumDecorValue
        // {
        //     get
        //     {
        //         var config = ConfigsClass.Configs;
        //         return config != null ? config.MaximumDecor : 120f;
        //     }
        // }

    }

    public static class ConfigsClass
    {
        public static DecorEssentialsOptions Configs { get; set; }

        public static void ReadSettings()
        {
            Configs = POptions.ReadSettings<DecorEssentialsOptions>();
            if (Configs == null)
            {
                Configs = new DecorEssentialsOptions();
            }
        }
    }
}