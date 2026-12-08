using HarmonyLib;
using KMod;
// using PeterHan.PLib.Core;
// using PeterHan.PLib.Options;

namespace ShowerPlus
{
        public class BlowDryerMod : UserMod2
        {
            public override void OnLoad(Harmony harmony)
            {
                //PUtil.InitLibrary(true);
                //BlowDryerMod.options = new BlowDryerOptions();
                //new POptions().RegisterOptions(this, typeof(BlowDryerOptions));
                //ConfigsClass.ReadSettings();
                base.OnLoad(harmony);
            }
            //public static BlowDryerOptions options;
        }

        [HarmonyPatch(typeof(Localization), "Initialize")]
		public static class Localization_Initialize_Patch
		{
			public static void Postfix()
			{
				LocalisationUtil.Translate(typeof(STRINGS), true);
			}
		}
        
    }
