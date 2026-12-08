using HarmonyLib;
using KMod;
//using PeterHan.PLib.Core;
//using PeterHan.PLib.Options;

namespace MeteorDefenseLaser
{
        public class Mod_OnLoad : UserMod2
        {
            public override void OnLoad(Harmony harmony)
            {
                //PUtil.InitLibrary(true);
                base.OnLoad(harmony);
                //new POptions().RegisterOptions(this, typeof(EnergyBuildingsOptions));
                //ConfigsClass.ReadSettings();
            }
        }
    }
