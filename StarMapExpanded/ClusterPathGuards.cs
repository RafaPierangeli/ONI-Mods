using System.Collections.Generic;
using HarmonyLib;

namespace StarMapExpanded
{
    
    [HarmonyPatch(typeof(ClusterTraveler), "RevalidatePath")]
    internal static class ClusterTraveler_RevalidatePath_Patch
    {
        public static void Postfix(ClusterTraveler __instance)
        {
            ClusterPathTools.EnsureNotNull(__instance);
        }
    }

    [HarmonyPatch(typeof(ClusterTraveler), "AdvancePathOneStep")]
    internal static class ClusterTraveler_AdvancePathOneStep_Patch
    {
        public static bool Prefix(ClusterTraveler __instance, ref bool __result)
        {
            if (__instance == null) return true;

            List<AxialI> path = __instance.CurrentPath;
            if (path != null && path.Count > 0) return true;

            __result = false;

            if (OrbitMotor.Diagnostics)
            {
                AxialI loc = __instance.CurrentLocation;
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[GUARD] AdvancePathOneStep sem caminho válido (loc="
                    + loc.R + "," + loc.Q + "). Voo não avançou.");
            }
            return false;
        }
    }
}