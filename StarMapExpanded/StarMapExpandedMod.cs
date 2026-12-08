using System;
using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;

namespace StarMapExpanded
{
    public sealed class StarMapExpandedMod : UserMod2
    {
        public const string LOG_PREFIX = "[StarMapExpanded] ";

        internal static ModOptions Config;

        public override void OnLoad(Harmony harmony)
        {
            try
            {
                PUtil.InitLibrary(true);
                new POptions().RegisterOptions(this, typeof(ModOptions));
                ModSettings.Init();

                base.OnLoad(harmony);
                //StarMapTick.Install();

                ModOptions cfg = ModSettings.Current;
                UnityEngine.Debug.Log(LOG_PREFIX + "carregado."
                    + " EnableOrbit=" + cfg.EnableOrbit
                    + " uniformSpeed=" + cfg.UseUniformSpeed + "(" + cfg.UniformSecondsPerOrbit + "s)"
                    + " uniformDir=" + cfg.UseUniformDirection + "(" + cfg.UniformDirection + ")"
                    + " overrides=" + cfg.PlanetOverrides.Count
                    + " patch=" + (Harmony.GetPatchInfo(AccessTools.Method(typeof(Clustercraft), "Sim1000ms")) != null));

                    if (cfg.PlanetMotions != null)
                {
                    UnityEngine.Debug.Log(LOG_PREFIX + "[CFG] PlanetMotions=" + cfg.PlanetMotions.Count);
                    foreach (var kv in cfg.PlanetMotions)
                    {
                        UnityEngine.Debug.Log(LOG_PREFIX + "[CFG]   '" + kv.Key + "'"
                            + " pattern=" + (kv.Value != null ? kv.Value.Pattern : -999)
                            + " axis=" + (kv.Value != null ? kv.Value.Axis : -999));
                    }
                }
                else
                {
                    UnityEngine.Debug.Log(LOG_PREFIX + "[CFG] PlanetMotions=null");
                }
                    
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError(LOG_PREFIX + "falha ao carregar: " + e);
            }
        }
    
    }

    [HarmonyPatch(typeof(Localization), "Initialize")]
    public static class Localization_Initialize_Patch
    {
        public static void Postfix()
        {
            LocalisationUtil.Translate(typeof(MODSTRINGS), true);
        }
    }

}
