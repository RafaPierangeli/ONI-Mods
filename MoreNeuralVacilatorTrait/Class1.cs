using HarmonyLib;
using KMod;
using TUNING;
using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;

namespace MoreNeuralVacillatorTrait
{
    // Árvore de Strings idêntica ao exemplo funcional
    public static class ModStrings
    {
        public static class Options
        {
            public static LocString TWINKLETOES_TITLE = "Twinkletoes";
            public static LocString TWINKLETOES_TOOLTIP = "Enables the Twinkletoes trait in the Neural Vacillator.";

            public static LocString FASTLEARNER_TITLE = "Fast Learner";
            public static LocString FASTLEARNER_TOOLTIP = "Enables the Fast Learner trait in the Neural Vacillator.";

            public static LocString IRONGUT_TITLE = "Iron Gut";
            public static LocString IRONGUT_TOOLTIP = "Enables the Iron Gut trait in the Neural Vacillator.";

            public static LocString RADIATIONEATER_TITLE = "Radiation Eater";
            public static LocString RADIATIONEATER_TOOLTIP = "Enables the Radiation Eater trait in the Neural Vacillator (Requires Spaced Out!).";

            public static LocString STARRYEYED_TITLE = "Starry Eyed";
            public static LocString STARRYEYED_TOOLTIP = "Enables the Starry Eyed trait in the Neural Vacillator (Requires Spaced Out!).";

            public static LocString EARLYBIRD_TITLE = "Early Bird";
            public static LocString EARLYBIRD_TOOLTIP = "Enables the Early Bird trait in the Neural Vacillator.";

            public static LocString NIGHTOWL_TITLE = "Night Owl";
            public static LocString NIGHTOWL_TOOLTIP = "Enables the Night Owl trait in the Neural Vacillator.";

            public static LocString ARCHAEOLOGIST_TITLE = "Relic Hunter (Archaeologist)";
            public static LocString ARCHAEOLOGIST_TOOLTIP = "Enables the Archaeologist trait in the Neural Vacillator (Requires Spaced Out!).";

            public static LocString DECORUP_TITLE = "Innately Stylish (DecorUp)";
            public static LocString DECORUP_TOOLTIP = "Enables the DecorUp trait in the Neural Vacillator.";

            public static LocString FROSTPROOF_TITLE = "Frost Proof";
            public static LocString FROSTPROOF_TOOLTIP = "Enables the Frost Proof trait in the Neural Vacillator (Requires Frosty Planet).";

            public static LocString MINNOW_TITLE = "Minnow";
            public static LocString MINNOW_TOOLTIP = "Enables the Minnow trait in the Neural Vacillator (Requires Aquatic Planet Pack).";
        }
    }

    public class Loader : UserMod2
    {
        private Loader me;

        public Loader()
        {
            me = this;
        }

        public override void OnLoad(Harmony harmony)
        {
            PUtil.InitLibrary(true);
            new POptions().RegisterOptions(me, typeof(ModConfig));
            ConfigsClass.ReadSettings();
            harmony.PatchAll();
        }
    }

    // O patch exato do seu exemplo para processar a pasta de traduções
    [HarmonyPatch(typeof(Localization), "Initialize")]
    public static class Localization_Initialize_Patch
    {
        public static void Postfix()
        {
            try
            {
                string currentLanguageCode = Localization.GetCurrentLanguageCode();
                if (!string.IsNullOrEmpty(currentLanguageCode))
                {
                    string text = Localization_Initialize_Patch.ResolvePoPath(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "translations"), currentLanguageCode);
                    if (text != null)
                    {
                        Dictionary<string, string> dictionary = Localization.ExtractTranslatedStrings(File.ReadAllLines(text), false);
                        Localization.OverloadStrings(dictionary);
                        foreach (KeyValuePair<string, string> keyValuePair in dictionary)
                        {
                            Strings.Add(new string[] { keyValuePair.Key, keyValuePair.Value });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[MoreNeuralVacillatorTrait] Localization failed: " + ex.ToString());
            }
        }

        private static string ResolvePoPath(string translationsDir, string code)
        {
            string text = Path.Combine(translationsDir, code + ".po");
            if (File.Exists(text)) return text;
            
            string text2 = code.ToLowerInvariant().Replace('_', '-');
            int num = text2.IndexOf('-');
            if (num > 0)
            {
                string text3 = Path.Combine(translationsDir, text2.Substring(0, num) + ".po");
                if (File.Exists(text3)) return text3;
            }
            return null;
        }
    }

    [HarmonyPatch(typeof(Db), "Initialize")]
    public class InjetarTraitsVaciladorPatch
    {
        public static void Postfix()
        {
            // Proteção para garantir que as configurações foram lidas antes de injetar
            if (ConfigsClass.Configs == null)
            {
                ConfigsClass.ReadSettings();
            }

            if (ConfigsClass.Configs.EnableTwinkletoes)
            {
                DUPLICANTSTATS.GENESHUFFLERTRAITS.Add(new DUPLICANTSTATS.TraitVal
                {
                    id = "Twinkletoes",
                    rarity = DUPLICANTSTATS.RARITY_EPIC,
                    mutuallyExclusiveTraits = null,
                    requiredDlcIds = null
                });
            }

            if (ConfigsClass.Configs.EnableFastLearner)
            {
                DUPLICANTSTATS.GENESHUFFLERTRAITS.Add(new DUPLICANTSTATS.TraitVal
                {
                    id = "FastLearner",
                    rarity = DUPLICANTSTATS.RARITY_RARE,
                    mutuallyExclusiveTraits = null,
                    requiredDlcIds = null
                });
            }

            if (ConfigsClass.Configs.EnableIronGut)
            {
                DUPLICANTSTATS.GENESHUFFLERTRAITS.Add(new DUPLICANTSTATS.TraitVal
                {
                    id = "IronGut",
                    rarity = DUPLICANTSTATS.RARITY_COMMON,
                    mutuallyExclusiveTraits = null,
                    requiredDlcIds = null
                });
            }

            if (ConfigsClass.Configs.EnableRadiationEater)
            {
                DUPLICANTSTATS.GENESHUFFLERTRAITS.Add(new DUPLICANTSTATS.TraitVal
                {
                    id = "RadiationEater",
                    rarity = DUPLICANTSTATS.RARITY_EPIC,
                    mutuallyExclusiveTraits = null,
                    requiredDlcIds = DlcManager.EXPANSION1
                });
            }

            if (ConfigsClass.Configs.EnableStarryEyed)
            {
                DUPLICANTSTATS.GENESHUFFLERTRAITS.Add(new DUPLICANTSTATS.TraitVal
                {
                    id = "StarryEyed",
                    rarity = DUPLICANTSTATS.RARITY_EPIC,
                    mutuallyExclusiveTraits = null,
                    requiredDlcIds = DlcManager.EXPANSION1
                });
            }

            if (ConfigsClass.Configs.EnableEarlyBird)
            {
                DUPLICANTSTATS.GENESHUFFLERTRAITS.Add(new DUPLICANTSTATS.TraitVal
                {
                    id = "EarlyBird",
                    rarity = DUPLICANTSTATS.RARITY_EPIC,
                    mutuallyExclusiveTraits = ConfigsClass.Configs.EnableNightOwl ? new List<string> { "NightOwl" } : null,
                    requiredDlcIds = null
                });
            }

            if (ConfigsClass.Configs.EnableNightOwl)
            {
                DUPLICANTSTATS.GENESHUFFLERTRAITS.Add(new DUPLICANTSTATS.TraitVal
                {
                    id = "NightOwl",
                    rarity = DUPLICANTSTATS.RARITY_EPIC,
                    mutuallyExclusiveTraits = ConfigsClass.Configs.EnableEarlyBird ? new List<string> { "EarlyBird" } : null,
                    requiredDlcIds = null
                });
            }

            if (ConfigsClass.Configs.EnableArchaeologist)
            {
                DUPLICANTSTATS.GENESHUFFLERTRAITS.Add(new DUPLICANTSTATS.TraitVal
                {
                    id = "Archaeologist",
                    rarity = DUPLICANTSTATS.RARITY_EPIC,
                    requiredDlcIds = DlcManager.EXPANSION1
                });
            }

            if (ConfigsClass.Configs.EnableDecorUp)
            {
                DUPLICANTSTATS.GENESHUFFLERTRAITS.Add(new DUPLICANTSTATS.TraitVal
                {
                    id = "DecorUp",
                    rarity = DUPLICANTSTATS.RARITY_RARE
                });
            }

            if (ConfigsClass.Configs.EnableFrostProof)
            {
                DUPLICANTSTATS.GENESHUFFLERTRAITS.Add(new DUPLICANTSTATS.TraitVal
                {
                    id = "FrostProof",
                    rarity = DUPLICANTSTATS.RARITY_EPIC,
                    requiredDlcIds = DlcManager.DLC2
                });
            }

            if (ConfigsClass.Configs.EnableMinnow)
            {
                DUPLICANTSTATS.GENESHUFFLERTRAITS.Add(new DUPLICANTSTATS.TraitVal
                {
                    id = "Minnow",
                    rarity = DUPLICANTSTATS.RARITY_EPIC,
                    requiredDlcIds = DlcManager.DLC5
                });
            }

            Debug.Log("[MoreNeuralVacillatorTrait] Todos os traços injetados respeitando as opções do menu do jogo!");
        }
    }
}
