using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using ProcGen;
using ProcGenGame;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Injeta o grupo de buracos no ClusterLayout do PRÓPRIO CLUSTER antes de
    /// AssignClusterLocations escolher as células, e remove no Postfix.
    ///
    /// POR QUE __instance.clusterLayout E NÃO O CACHE — era o bug do vanilla sem CGM:
    ///
    ///   AssignClusterLocations lê:
    ///     List<WorldPlacement> list = new(...clusterCache[this.Id].worldPlacements);   // CACHE
    ///     List<SpaceMapPOIPlacement> list2 = new(this.clusterLayout.poiPlacements);    // CLUSTER
    ///
    ///   e this.clusterLayout é mutatedClusterLayout.layout, construído no CONSTRUTOR do
    ///   Cluster (InitializeWorlds → WorldgenMixing.DoWorldMixing). É uma cópia do cache
    ///   feita antes de qualquer patch rodar. Mutar clusterCache.poiPlacements depois
    ///   disso não tem efeito nenhum.
    ///
    ///   O RingGuard do sol funciona porque worldPlacements É relido do cache. E o sol
    ///   aparece sem CGM porque ele não passa por aqui: ele escreve direto em
    ///   Cluster.poiPlacements no Save.
    ///
    /// PALAVRA-CHAVE: poiremplacements. Se você voltar para clusterCache, o vanilla
    /// quebra de novo.
    /// </summary>
    [HarmonyPatch(typeof(Cluster), nameof(Cluster.AssignClusterLocations))]
    internal static class Cluster_AssignClusterLocations_InjectWormholes_Patch
    {
        private static ClusterLayout touched;
        private static readonly List<SpaceMapPOIPlacement> added =
            new List<SpaceMapPOIPlacement>(2);

        public static void Prefix(Cluster __instance)
        {
            added.Clear();
            touched = null;

            try
            {
                if (!WormholeOptions.ShouldInjectIntoWorldGen()) return;
                if (__instance == null) return;

                ClusterLayout layout = __instance.clusterLayout;
                if (layout == null || layout.poiPlacements == null)
                {
                    Debug.LogWarning("[StarMapExpanded] [WORMHOLE] sem clusterLayout/poiPlacements; "
                        + "pares não injetados no worldgen.");
                    return;
                }

                int pairs = WormholeOptions.PairsInNewSave;
                if (pairs <= 0) return;

                int maxRing = Math.Max(1, __instance.numRings - 1);

                for (int v = 0; v < pairs; v++)
                {
                    string a = WormholePrefabs.For(v, false);
                    string b = WormholePrefabs.For(v, true);

                    if (AlreadyGrouped(layout, a)) continue;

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
                    added.Add(group);

                    Debug.Log("[StarMapExpanded] [WORMHOLE] grupo injetado no worldgen: "
                        + a + " + " + b + " anéis 1-" + maxRing);
                }

                touched = layout;
            }
            catch (Exception e)
            {
                Debug.LogError("[StarMapExpanded] [WORMHOLE] grupo no worldgen: " + e);
            }
        }

        public static void Postfix()
        {
            try
            {
                if (touched != null)
                    for (int i = 0; i < added.Count; i++)
                        touched.poiPlacements.Remove(added[i]);
            }
            finally
            {
                added.Clear();
                touched = null;
            }
        }

        private static bool AlreadyGrouped(ClusterLayout layout, string id)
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