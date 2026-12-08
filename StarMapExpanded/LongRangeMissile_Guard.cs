using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// Rede de segurança do interceptor intracósmico.
    ///
    /// ClusterMapLongRangeMissile.FindInterceptPoint percorre target.CurrentPath com
    /// foreach, sem checar null — e CurrentPath pode ser null quando o destino do alvo
    /// não tem asteroide visível. Era exatamente esse o crash.
    ///
    /// Devolver target.Location é o mesmo fallback que o método já usa quando o alvo não
    /// tem ClusterTraveler: mire no que se vê, em vez de derrubar a partida.
    /// </summary>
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