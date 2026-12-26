using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using ProcGen;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Põe o grupo de buracos no ClusterLayout, igual ao Cgm_EnsureSunGroup_Patch do sol.
    ///
    /// A LISTA DE BAIXO DO EDITOR NÃO VEM DO CATÁLOGO: ela é CustomCluster.POIs,
    /// construída por RegeneratePOIDataFrom a partir de ClusterLayout.poiPlacements.
    /// Catálogo sem grupo = aparece no toolbox e nunca aparece na lista.
    ///
    /// UM GRUPO POR VARIANTE com numToSpawn = 2 e canSpawnDuplicates = false: o gerador é
    /// obrigado a usar A e B em hexes diferentes — mesmo mecanismo que impede duas
    /// Temporal Tears.
    ///
    /// allowedRings: mínimo 1 (o centro é do sol), máximo layout.numRings - 1. Não usamos
    /// valor alto porque pedir um anel inexistente devolve lista vazia e a geração falha.
    /// </summary>
    [HarmonyPatch]
    internal static class Cgm_EnsureWormholeGroup_Patch
    {
        private static MethodBase TargetMethod()
        {
            Type mgr = AccessTools.TypeByName(
                "ClusterTraitGenerationManager.ClusterData.CGSMClusterManager");
            return mgr == null ? null
                : AccessTools.Method(mgr, "RegeneratePOIDataFrom",
                    new[] { typeof(string), typeof(string) });
        }

        public static bool Prepare()
        {
            CgmBridge.Init();
            return CgmBridge.Available && TargetMethod() != null;
        }

        public static void Prefix(string clusterID)
        {
            try
            {
                if (!WormholeOptions.Enabled) return;
                if (string.IsNullOrEmpty(clusterID)) return;

                ClusterLayout layout;
                if (!SettingsCache.clusterLayouts.clusterCache.TryGetValue(clusterID, out layout))
                    return;
                if (layout == null || layout.poiPlacements == null) return;

                int maxRing = Mathf.Max(1, layout.numRings - 1);
                int pairs = WormholeOptions.PairsInEditor;

                for (int v = 0; v < pairs; v++)
                {
                    string a = WormholePrefabs.For(v, false);
                    string b = WormholePrefabs.For(v, true);

                    if (HasGroup(layout, a)) continue;

                    SpaceMapPOIPlacement group = new SpaceMapPOIPlacement();
                    group.allowedRings = new MinMaxI(1, maxRing);
                    group.numToSpawn = 2;
                    group.guarantee = true;
                    group.avoidClumping = true;
                    group.canSpawnDuplicates = false;

                    // 'pois' tem private set e o ctor não inicializa: reflexão, como no sol.
                    typeof(SpaceMapPOIPlacement).GetProperty("pois")
                        .SetValue(group, new List<string> { a, b });

                    layout.poiPlacements.Add(group);

                    Debug.Log("[StarMapExpanded] [CGM] grupo de buracos em " + clusterID
                        + ": " + a + " + " + b + " anéis 1-" + maxRing);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] grupo de buracos: " + e.Message);
            }
        }

        private static bool HasGroup(ClusterLayout layout, string id)
        {
            for (int i = 0; i < layout.poiPlacements.Count; i++)
            {
                SpaceMapPOIPlacement p = layout.poiPlacements[i];
                if (p != null && p.pois != null && p.pois.Contains(id)) return true;
            }
            return false;
        }
    }
}