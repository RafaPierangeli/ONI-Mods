using HarmonyLib;

namespace StarMapExpanded
{

    [HarmonyPatch(typeof(ClusterMapLongRangeMissile.StatesInstance), "FindInterceptPoint")]
    internal static class LongRangeMissile_FindInterceptPoint_Patch
    {
        public static bool Prefix(ClusterGridEntity target, ref AxialI __result)
        {
            if (target == null)
            {
                __result = AxialI.INVALID;
                return false;
            }

            ClusterTraveler trav = target.GetComponent<ClusterTraveler>();
            if (trav == null) return true;          // o original já trata
            if (trav.CurrentPath != null) return true;

            __result = target.Location;

            if (OrbitMotor.Diagnostics)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[GUARD] interceptor sem caminho para '" + target.Name
                    + "'; mirando Location " + Fmt(target.Location));
            }
            return false;
        }

        private static string Fmt(AxialI v)
        {
            return v == AxialI.INVALID ? "n/a" : "(" + v.R + "," + v.Q + ")";
        }
    }
}