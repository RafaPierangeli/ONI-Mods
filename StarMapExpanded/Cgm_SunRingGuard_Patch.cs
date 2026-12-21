    using System;
using System.Reflection;
using HarmonyLib;
using ProcGen;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Afasta o start do centro TAMBÉM no caminho do Cluster Generation Manager.
    ///
    /// O CGM não usa SettingsCache.clusterCache para posicionar: seu SO_StarmapLayout
    /// reimplementa AssignClusterLocations lendo CGSMClusterManager.GeneratedLayout, e
    /// depois aplica as posições num postfix de Cluster.AssignClusterLocations — sobrescrevendo
    /// o que o vanilla calculou. Mutar o cache (como o nosso prefix vanilla faz) é inútil aqui.
    ///
    /// Também é o que libera a célula central para o Sol: o CGM exclui POIs de
    /// GetRings(start, 1, 2), então com o start em ZERO nenhum POI pode ficar em ZERO.
    /// Com o start no anel 3, ZERO sai dessa área de exclusão.
    /// </summary>
    [HarmonyPatch]
    internal static class Cgm_SunRingGuard_Patch
    {
        private const int SunInnerRing = 2;
        private const int StartInnerRing = 3;

        private static MethodBase TargetMethod()
        {
            Type mgr = AccessTools.TypeByName("ClusterTraitGenerationManager.ClusterData.CGSMClusterManager");
            return mgr == null ? null
                : AccessTools.Method(mgr, "GenerateClusterLayoutFromCustomData",
                    new[] { typeof(bool), typeof(bool) });
        }

        public static bool Prepare()
        {
            bool ok = TargetMethod() != null;
            if (!ok) Debug.Log("[StarMapExpanded] [CGM] GenerateClusterLayoutFromCustomData ausente.");
            return ok;
        }

        /// <summary>
        /// Afasta o start do centro TAMBÉM no caminho do CGM.
        ///
        /// O CGM não usa SettingsCache.clusterCache: seu SO_StarmapLayout reimplementa
        /// AssignClusterLocations a partir de GeneratedLayout, e depois aplica as posições
        /// num postfix de Cluster.AssignClusterLocations — sobrescrevendo o vanilla.
        ///
        /// E é isto que libera ZERO para o Sol: o CGM exclui POIs de GetRings(start, 1, 2).
        /// Com o start em ZERO, nenhum POI pode ser colocado em ZERO — foi por isso que o
        /// Sol ficava amarelo no toolbox sem entrar no mapa.
        /// </summary>
        public static void Postfix(object __result)
        {
            try
            {
                if (!SunFeature.Enabled) return;

                ClusterLayout layout = __result as ClusterLayout;
                if (layout?.worldPlacements == null || layout.worldPlacements.Count == 0) return;

                // layout.numRings = CustomCluster.Rings + 1 → o anel máximo válido é numRings-1.
                // Pedir um anel que não existe devolve GetRings vazio e a geração falha.
                int maxRing = Math.Max(1, layout.numRings - 1);

                for (int i = 0; i < layout.worldPlacements.Count; i++)
                {
                    WorldPlacement wp = layout.worldPlacements[i];
                    if (wp == null) continue;

                    int want = wp.startWorld ? StartInnerRing : SunInnerRing;
                    if (want > maxRing) want = maxRing;

                    MinMaxI rings = wp.allowedRings;
                    int newMin = Math.Max(rings.min, want);
                    int newMax = Math.Max(rings.max, want);
                    if (newMin == rings.min && newMax == rings.max) continue;

                    wp.allowedRings = new MinMaxI(newMin, newMax);

                    if (OrbitMotor.Diagnostics)
                        Debug.Log("[StarMapExpanded] [CGM] anel " + rings.min + "-" + rings.max
                            + " -> " + newMin + "-" + newMax + " em " + wp.world
                            + (wp.startWorld ? " (start)" : ""));
                }
            }
            catch (Exception e)
            {
                Debug.LogError("[StarMapExpanded] [CGM] guard de anéis: " + e);
            }
        }
    }
}