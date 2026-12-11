using System.Reflection;
using HarmonyLib;

namespace StarMapExpanded
{

    [HarmonyPatch(typeof(ClusterDestinationSideScreen), "Refresh")]
    internal static class ClusterDestinationSideScreen_Refresh_Guard
    {
        private static readonly PropertyInfo TargetSelector =
            AccessTools.Property(typeof(ClusterDestinationSideScreen), "targetSelector");

        public static bool Prepare()
        {
            if (TargetSelector == null)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "guarda do ClusterDestinationSideScreen desativada: campo targetSelector mudou.");
                return false;
            }
            return true;
        }

        public static bool Prefix(ClusterDestinationSideScreen __instance)
        {
            try
            {
                ClusterDestinationSelector sel =
                    TargetSelector.GetValue(__instance, null) as ClusterDestinationSelector;

                if (sel.IsNullOrDestroyed())
                {
                    if (OrbitMotor.Diagnostics)
                    {
                        UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                            + "[UI] Refresh ignorado: alvo do painel de destino foi destruído.");
                    }
                    return false;   // pula o vanilla
                }
            }
            catch
            {
                return false;       // qualquer falha aqui é do painel, não do jogo
            }
            return true;
        }
    }
}