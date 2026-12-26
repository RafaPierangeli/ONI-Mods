using System;
using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Índice das bocas vivas e o que se faz com elas.
    ///
    /// SEM migração e SEM geração em runtime: as bocas nascem nos prefabs (vanilla) ou
    /// no editor do CGM (OverridePlacements). O índice é DERIVADO do ClusterGrid —
    /// montado no OnSpawn/OnCleanUp e reafirmado por Rebuild (1 Hz).
    /// </summary>
    internal static class Wormholes
    {
        private static readonly Dictionary<AxialI, WormholeMarker> byHex =
            new Dictionary<AxialI, WormholeMarker>();

        /// <summary>byVariant[v][0] = A, [1] = B.</summary>
        private static readonly Dictionary<int, WormholeMarker[]> byVariant =
            new Dictionary<int, WormholeMarker[]>(2);

        private static ClusterMapPath line;

        internal static int RegistrySize => byHex.Count;

        // ------------------------------------------------------------------
        // Registro e índice
        // ------------------------------------------------------------------

        internal static void Register(WormholeMarker m) => Index(m);

        private static void Index(WormholeMarker m)
        {
            if (m == null) return;

            byHex[m.Location] = m;

            WormholeMarker[] mouths;
            if (!byVariant.TryGetValue(m.Variant, out mouths))
            {
                mouths = new WormholeMarker[2];
                byVariant[m.Variant] = mouths;
            }
            mouths[m.IsSecond ? 1 : 0] = m;
        }

        internal static void Unregister(WormholeMarker m)
        {
            if (m == null) return;

            WormholeMarker current;
            if (byHex.TryGetValue(m.Location, out current) && current == m)
                byHex.Remove(m.Location);

            WormholeMarker[] mouths;
            if (byVariant.TryGetValue(m.Variant, out mouths) && mouths != null)
            {
                int i = m.IsSecond ? 1 : 0;
                if (mouths[i] == m) mouths[i] = null;
            }
        }

        internal static void ClearAll()
        {
            byHex.Clear();
            byVariant.Clear();
            ClearLine();
        }

        /// <summary>Reconstrói o índice a partir do ClusterGrid. 1x por segundo.</summary>
        internal static void Rebuild()
        {
            try
            {
                ClusterGrid grid = ClusterGrid.Instance;
                if (grid == null || grid.cellContents == null) return;

                byHex.Clear();
                byVariant.Clear();

                foreach (KeyValuePair<AxialI, List<ClusterGridEntity>> cell in grid.cellContents)
                {
                    List<ClusterGridEntity> list = cell.Value;
                    if (list == null) continue;

                    for (int i = 0; i < list.Count; i++)
                    {
                        WormholeMarker m = list[i] as WormholeMarker;
                        if (m != null) Index(m);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] rebuild: " + e.Message);
            }
        }

        // ------------------------------------------------------------------
        // Consultas
        // ------------------------------------------------------------------

        internal static bool IsMouth(AxialI hex) => byHex.ContainsKey(hex);

        internal static int PairAt(AxialI hex)
        {
            WormholeMarker m;
            return byHex.TryGetValue(hex, out m) && m != null ? m.Pair : -1;
        }

        internal static AxialI TwinOf(AxialI hex)
        {
            WormholeMarker m;
            return byHex.TryGetValue(hex, out m) && m != null ? m.Twin : hex;
        }

        internal static WormholeMarker TwinOf(WormholeMarker m)
        {
            if (m == null) return null;

            WormholeMarker[] mouths;
            if (!byVariant.TryGetValue(m.Variant, out mouths) || mouths == null) return null;

            WormholeMarker twin = mouths[m.IsSecond ? 0 : 1];
            return twin != null && twin != m ? twin : null;
        }

        internal static void MarkKnown(int variant)
        {
            WormholeData data = WormholeData.Instance;
            if (data == null) return;
            if (data.Known(variant)) return;

            data.SetKnown(variant);

            WormholeMarker[] mouths;
            if (byVariant.TryGetValue(variant, out mouths) && mouths != null)
            {
                if (mouths[0] != null) mouths[0].RefreshDescription();
                if (mouths[1] != null) mouths[1].RefreshDescription();
            }
        }

        internal static bool CanEnter(Clustercraft craft, AxialI hex)
        {
            if (craft == null) return false;
            if (craft.Status != Clustercraft.CraftStatus.InFlight) return false;
            if (craft.IsFlightInProgress()) return false;
            if (!IsMouth(hex)) return false;
            return OrbitAnchorModule.AnyOn(craft);
        }

        /// <summary>Guarda herdada do bug do demolidor: célula com mundo não é boca.</summary>
        internal static bool HasWorldAt(AxialI hex)
        {
            ClusterGrid grid = ClusterGrid.Instance;
            if (grid == null || grid.cellContents == null) return false;

            List<ClusterGridEntity> list;
            if (!grid.cellContents.TryGetValue(hex, out list) || list == null) return false;

            for (int i = 0; i < list.Count; i++)
            {
                ClusterGridEntity e = list[i];
                if (e != null && e.Layer == EntityLayer.Asteroid) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------
        // Movimento
        // ------------------------------------------------------------------

        internal static void MoveCraft(Clustercraft craft, AxialI from, AxialI to)
        {
            if (craft == null) return;

            RocketClusterDestinationSelector selector =
                craft.GetComponent<RocketClusterDestinationSelector>();
            if (selector != null) selector.SetDestination(to);

            craft.Location = to;
            craft.positionDirty = true;

            ClusterTraveler traveler = craft.GetComponent<ClusterTraveler>();
            if (traveler != null) ClusterPathTools.Recompute(traveler, false);
        }

        // ------------------------------------------------------------------
        // Apresentação
        // ------------------------------------------------------------------

        internal static void ShowTwin(WormholeMarker from)
        {
            try
            {
                if (from == null || ClusterMapScreen.Instance == null) return;

                WormholeMarker twin = from.TwinMark;
                if (twin == null)
                {
                    Debug.LogWarning("[StarMapExpanded] [WORMHOLE] sem gêmea (variante "
                        + from.Variant + ", segunda=" + from.IsSecond + ")");
                    return;
                }

                
                ClusterMapScreen.Instance.SelectEntity(from, frameDelay: true);
                //ClusterMapScreen.Instance.SetTargetFocusPosition(twin.Location);
                DrawLine(from, twin);
                //ClusterMapScreen.Instance.StartCoroutine(ClusterFocus.Release(ClusterMapScreen.Instance, 1.5f));
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] ShowTwin: " + e.Message);
            }
        }

        private static void DrawLine(WormholeMarker from, WormholeMarker to)
        {
            ClearLine();

            ClusterMapScreen screen = ClusterMapScreen.Instance;
            if (screen == null || screen.pathDrawer == null) return;

            try
            {
                ClusterMapVisualizer vis = screen.GetEntityVisAnim(from);
                if (vis == null) return;

                List<AxialI> path = new List<AxialI>(1) { to.Location };

                line = screen.pathDrawer.AddPath();
                line.SetPoints(ClusterMapPathDrawer.GetDrawPathList(vis.transform.localPosition, path));
                line.SetColor(screen.rocketPreviewPathColor);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] linha: " + e.Message);
                ClearLine();
            }
        }

        internal static void ClearLine()
        {
            if (line == null) return;
            try
            {
                if (line.gameObject != null) Util.KDestroyGameObject(line.gameObject);
            }
            catch { }
            line = null;
        }

        internal static string Fmt(AxialI v)
        {
            return v == AxialI.INVALID ? "n/a" : "(" + v.R + "," + v.Q + ")";
        }
    }
}