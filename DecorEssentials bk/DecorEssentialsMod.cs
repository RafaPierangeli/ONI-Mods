using HarmonyLib;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;

namespace DecorEssentials
{
    public class DecorEssentialsMod : KMod.UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            PUtil.InitLibrary(true);
            new POptions().RegisterOptions(this, typeof(DecorEssentialsOptions));
            ConfigsClass.ReadSettings();
            DecorMonitor.MAXIMUM_DECOR_VALUE = ConfigsClass.Configs.MaximumDecor;
            GameUtil_GetDecorAtCell_HardMode_Patch.Init();

        }

        [HarmonyPatch(typeof(Localization), "Initialize")]
        public static class Localization_Initialize_Patch
        {
            public static void Postfix()
            {
                LocalisationUtil.Translate(typeof(ModStrings), true);
            }
        }

        [HarmonyPatch(typeof(Game), "OnSpawn")]
        public static class Game_OnSpawn_Patch
        {
            public static void Postfix()
            {
                DecorConfigApplier.Apply();
            }
        }

        internal static class DecorConfigApplier
        {
            internal static void Apply()
            {
                var config = ConfigsClass.Configs;
                if (config == null)
                {
                    return;
                }

                // Camada 1
                DecorMonitor.MAXIMUM_DECOR_VALUE = config.MaximumDecor;

                DecorLevelsAndSleep.InitEffects();

            }
        }
    }
}
