using System;
using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// Postfix em Clustercraft.Sim1000ms.
    ///
    /// Por que aqui e nao em ClusterTraveler:
    ///  1. roda SO em foguetes (ClusterTraveler tambem existe em payload e meteoro)
    ///  2. 1x por segundo de jogo em vez de 5x, e ja entrega dt em segundos
    ///  3. postfix e aditivo: nunca bloqueia o metodo original nem outros mods
    /// </summary>
    [HarmonyPatch(typeof(Clustercraft), nameof(Clustercraft.Sim1000ms))]
    internal static class Clustercraft_Sim1000ms_Patch
    {
        public static void Postfix(Clustercraft __instance, float dt)
        {
            try
            {
                OrbitMotor.Tick(__instance, dt);
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError(
                    StarMapExpandedMod.LOG_PREFIX + "erro em OrbitMotor.Tick: " + e);
            }
        }
    }
}