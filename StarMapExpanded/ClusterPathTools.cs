using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{

    internal static class ClusterPathTools
    {
        private static readonly FieldInfo CachedPath =
            AccessTools.Field(typeof(ClusterTraveler), "m_cachedPath");

        private static float nextSweep = -1f;

        public static bool Available { get { return CachedPath != null; } }

        public static List<AxialI> Recompute(ClusterTraveler trav, bool clearOnFail = false)
        {
            if (trav == null || CachedPath == null) return null;

            List<AxialI> previous = CachedPath.GetValue(trav) as List<AxialI>;

            CachedPath.SetValue(trav, null);
            List<AxialI> path = trav.CurrentPath;

            if (path == null)
            {
                List<AxialI> fallback = (!clearOnFail && previous != null)
                    ? previous
                    : new List<AxialI>();

                CachedPath.SetValue(trav, fallback);
                return fallback;
            }
            return path;
        }

        /// <summary>Garante que m_cachedPath nunca seja null (o vanilla escreve null lá).</summary>
        public static void EnsureNotNull(ClusterTraveler trav)
        {
            if (trav == null || CachedPath == null) return;
            if (CachedPath.GetValue(trav) == null) CachedPath.SetValue(trav, new List<AxialI>());
        }
        public static bool Revive(ClusterTraveler trav)
        {
            if (trav == null || CachedPath == null) return false;

            List<AxialI> cur = CachedPath.GetValue(trav) as List<AxialI>;
            if (cur != null && cur.Count > 0) return false;

            ClusterDestinationSelector sel = trav.GetComponent<ClusterDestinationSelector>();
            if (sel == null) return false;
            if (sel.GetDestination() == trav.CurrentLocation) return false;

            CachedPath.SetValue(trav, null);
            List<AxialI> path = trav.CurrentPath;

            if (path == null || path.Count == 0)
            {
                CachedPath.SetValue(trav, new List<AxialI>());
                return false;
            }
            return true;
        }

        /// <summary>Varredura periódica da rede de segurança (1 Hz).</summary>
        public static void ReviveAll(ClusterGrid grid, float interval = 1f)
        {
            if (grid == null) return;

            float now = Time.unscaledTime;
            if (nextSweep > 0f && now < nextSweep) return;
            nextSweep = now + interval;

            List<ClusterGridEntity> all = grid.GetEntitiesInRange(AxialI.ZERO, int.MaxValue);
            if (all == null) return;

            for (int i = 0; i < all.Count; i++)
            {
                ClusterGridEntity e = all[i];
                if (e == null) continue;

                ClusterTraveler t = e.GetComponent<ClusterTraveler>();
                if (t == null) continue;

                if (!Revive(t)) continue;

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[REVIVE] "
                        + e.Name + " recuperou a rota em " + Fmt(t.CurrentLocation));
                }
            }
        }

        public static void InvalidateThrough(ClusterGrid grid, AxialI cell)
        {
            if (grid == null) return;

            List<ClusterGridEntity> all = grid.GetEntitiesInRange(AxialI.ZERO, int.MaxValue);
            if (all == null) return;

            for (int i = 0; i < all.Count; i++)
            {
                ClusterGridEntity e = all[i];
                if (e == null || !e.isSpawned) continue;

                ClusterTraveler trav = e.GetComponent<ClusterTraveler>();
                if (trav == null) continue;

                List<AxialI> path = trav.CurrentPath;
                if (path == null || path.Count < 2) continue;

                int last = path.Count - 1;
                bool hits = false;
                for (int k = 0; k < last; k++)
                    if (path[k] == cell) { hits = true; break; }

                if (!hits) continue;

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[PATH] " + e.Name
                        + " atravessava " + Fmt(cell) + "; recalculando.");
                }

                Recompute(trav, true);
            }
        }

        internal static string Fmt(AxialI v)
        {
            return v == AxialI.INVALID ? "n/a" : "(" + v.R + "," + v.Q + ")";
        }
    }
}