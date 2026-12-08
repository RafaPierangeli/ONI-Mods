using System;
using HarmonyLib;

namespace StarMapExpanded
{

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