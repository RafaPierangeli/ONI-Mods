using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;


namespace NewSkills
{
    public class NewSkillsMod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            PUtil.InitLibrary(false);
            new POptions().RegisterOptions(this, typeof(ModOptions));
            ReadSettings();

            base.OnLoad(harmony);
            LongArmsTables.Build();
        }

         public static void ReadSettings()
        {
            // read the option each time the game is loaded - so we don't need to restart all the game
            Config = POptions.ReadSettings<ModOptions>();
            if (Config == null)
            {
                Config = new ModOptions();
            }

        }

        internal static ModOptions Config { get; private set; }
    }

    [HarmonyPatch(typeof(Game), "Load")]
    public static class GameOnLoadPatch
    {
        public static void Prefix()
        {
            NewSkillsMod.ReadSettings();
        } 
    }

    [HarmonyPatch(typeof(Localization), "Initialize")]
    public static class Localization_Initialize_Patch
    {
        public static void Postfix()
        {
            LocalisationUtil.Translate(typeof(ModStrings), true);

        }

    }
    
}
