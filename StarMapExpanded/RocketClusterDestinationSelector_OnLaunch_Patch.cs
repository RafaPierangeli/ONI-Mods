using System;
using System.Collections.Generic;
using HarmonyLib;

namespace StarMapExpanded
{

    [HarmonyPatch(typeof(RocketClusterDestinationSelector), "OnLaunch")]
    internal static class RocketClusterDestinationSelector_OnLaunch_Patch
    {
        public static void Postfix(RocketClusterDestinationSelector __instance)
        {
            if (__instance == null) return;

            try
            {
                ClusterTraveler trav = __instance.GetComponent<ClusterTraveler>();
                if (trav == null) return;

                                List<AxialI> path = ClusterPathTools.Recompute(trav);

                if (OrbitMotor.Diagnostics)
                {
                    Clustercraft craft = __instance.GetComponent<Clustercraft>();
                    string ini = (path != null && path.Count > 0) ? Fmt(path[0]) : "n/a";

                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[LAUNCH] "
                        + (craft != null ? craft.Name : "?")
                        + " loc=" + Fmt(trav.CurrentLocation)
                        + " dest=" + Fmt(__instance.GetDestination())
                        + " path=" + (path == null ? "null" : path.Count + " celulas, ini=" + ini));
                }
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX
                    + "recalculo no lancamento: " + e);
            }
        }

        private static string Fmt(AxialI v)
        {
            return v == AxialI.INVALID ? "n/a" : "(" + v.R + "," + v.Q + ")";
        }
    }
}