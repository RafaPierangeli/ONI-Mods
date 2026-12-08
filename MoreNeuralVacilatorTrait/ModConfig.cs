using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace MoreNeuralVacillatorTrait
{
    [JsonObject]
    [RestartRequired]
    public class ModConfig
    {
        [Option("MoreNeuralVacillatorTrait.ModStrings.Options.TWINKLETOES_TITLE", "MoreNeuralVacillatorTrait.ModStrings.Options.TWINKLETOES_TOOLTIP")]
        [JsonProperty]
        public bool EnableTwinkletoes { get; set; } = true;

        [Option("MoreNeuralVacillatorTrait.ModStrings.Options.FASTLEARNER_TITLE", "MoreNeuralVacillatorTrait.ModStrings.Options.FASTLEARNER_TOOLTIP")]
        [JsonProperty]
        public bool EnableFastLearner { get; set; } = true;

        [Option("MoreNeuralVacillatorTrait.ModStrings.Options.IRONGUT_TITLE", "MoreNeuralVacillatorTrait.ModStrings.Options.IRONGUT_TOOLTIP")]
        [JsonProperty]
        public bool EnableIronGut { get; set; } = true;

        [Option("MoreNeuralVacillatorTrait.ModStrings.Options.RADIATIONEATER_TITLE", "MoreNeuralVacillatorTrait.ModStrings.Options.RADIATIONEATER_TOOLTIP")]
        [JsonProperty]
        public bool EnableRadiationEater { get; set; } = true;

        [Option("MoreNeuralVacillatorTrait.ModStrings.Options.STARRYEYED_TITLE", "MoreNeuralVacillatorTrait.ModStrings.Options.STARRYEYED_TOOLTIP")]
        [JsonProperty]
        public bool EnableStarryEyed { get; set; } = true;

        [Option("MoreNeuralVacillatorTrait.ModStrings.Options.EARLYBIRD_TITLE", "MoreNeuralVacillatorTrait.ModStrings.Options.EARLYBIRD_TOOLTIP")]
        [JsonProperty]
        public bool EnableEarlyBird { get; set; } = true;

        [Option("MoreNeuralVacillatorTrait.ModStrings.Options.NIGHTOWL_TITLE", "MoreNeuralVacillatorTrait.ModStrings.Options.NIGHTOWL_TOOLTIP")]
        [JsonProperty]
        public bool EnableNightOwl { get; set; } = true;

        [Option("MoreNeuralVacillatorTrait.ModStrings.Options.ARCHAEOLOGIST_TITLE", "MoreNeuralVacillatorTrait.ModStrings.Options.ARCHAEOLOGIST_TOOLTIP")]
        [JsonProperty]
        public bool EnableArchaeologist { get; set; } = true;

        [Option("MoreNeuralVacillatorTrait.ModStrings.Options.DECORUP_TITLE", "MoreNeuralVacillatorTrait.ModStrings.Options.DECORUP_TOOLTIP")]
        [JsonProperty]
        public bool EnableDecorUp { get; set; } = true;

        [Option("MoreNeuralVacillatorTrait.ModStrings.Options.FROSTPROOF_TITLE", "MoreNeuralVacillatorTrait.ModStrings.Options.FROSTPROOF_TOOLTIP")]
        [JsonProperty]
        public bool EnableFrostProof { get; set; } = true;

        [Option("MoreNeuralVacillatorTrait.ModStrings.Options.MINNOW_TITLE", "MoreNeuralVacillatorTrait.ModStrings.Options.MINNOW_TOOLTIP")]
        [JsonProperty]
        public bool EnableMinnow { get; set; } = true;
    }

    public static class ConfigsClass
    {
        public static ModConfig Configs { get; private set; }

        public static void ReadSettings()
        {
            Configs = POptions.ReadSettings<ModConfig>();
            if (Configs == null)
            {
                Configs = new ModConfig();
            }
        }
    }
}
