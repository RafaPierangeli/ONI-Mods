using HarmonyLib;
using KMod;


namespace NewSkills
{
    public class Mod_OnLoad : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            LongArmsTables.Build();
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
