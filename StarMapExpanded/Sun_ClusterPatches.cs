using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using ProcGen;
using ProcGenGame;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Afasta os planetas do centro e injeta o sol na geracao do cluster.
    /// </summary>
    internal static class Sun_ClusterPatches { }

    // ---------------------------------------------------------------------

    /// <summary>
    /// Garante espaco livre ao redor do sol na geracao.
    ///
    /// ATENCAO — a fonte certa e SettingsCache.clusterLayouts.clusterCache[Id], NAO
    /// clusterLayout.worldPlacements: AssignClusterLocations monta a lista
    ///     List&lt;WorldPlacement&gt; list = new(SettingsCache...clusterCache[this.Id].worldPlacements)
    /// e le allowedRings/buffer dessa copia. Mutar o clusterLayout nao teria efeito.
    ///
    /// E estado global estatico: restaurar no postfix e obrigatorio, senao a proxima
    /// geracao na mesma sessao herda os aneis alterados.
    /// </summary>
    [HarmonyPatch(typeof(Cluster), nameof(Cluster.AssignClusterLocations))]
    internal static class Cluster_AssignClusterLocations_RingGuard_Patch
    {
        private const int SunInnerRing = SunGeo.InnerRing;    // nada gerado nos aneis 0 e 1
        private const int StartInnerRing = SunGeo.StartRing;  // o start sai do centro

                private static ClusterLayout touched;
        private static List<MinMaxI> backup;

        public static void Prefix(Cluster __instance)
        {
            if (!SunFeature.Enabled) return;
            if (__instance == null) return;

            ClusterLayout layout;
            if (!SettingsCache.clusterLayouts.clusterCache.TryGetValue(__instance.Id, out layout)) return;
            if (layout?.worldPlacements == null || layout.worldPlacements.Count == 0) return;

            // GetRings(ZERO, min, max) é limitado por numRings-1: pedir um anel que
            // não existe devolve lista vazia e a geração inteira falha. Recuamos antes.
            int maxRing = Math.Max(1, __instance.numRings - 1);

            touched = layout;
            backup = new List<MinMaxI>(layout.worldPlacements.Count);

            for (int i = 0; i < layout.worldPlacements.Count; i++)
            {
                WorldPlacement wp = layout.worldPlacements[i];
                if (wp == null) { backup.Add(default(MinMaxI)); continue; }

                MinMaxI rings = wp.allowedRings;
                backup.Add(new MinMaxI(rings.min, rings.max));

                int want = (i == layout.startWorldIndex) ? StartInnerRing : SunInnerRing;
                if (want > maxRing) want = maxRing;

                // SEMPRE alarga. Antes eu exigia rings.max >= want e o start {0,0}
                // nunca passava — por isso o planeta ficava em cima do sol.
                int newMin = Math.Max(rings.min, want);
                int newMax = Math.Max(rings.max, want);
                if (newMin == rings.min && newMax == rings.max) continue;

                wp.allowedRings = new MinMaxI(newMin, newMax);
                if (OrbitMotor.Diagnostics)
                    Debug.Log("[StarMapExpanded] [SUN] anel " + rings.min + "-" + rings.max
                        + " -> " + newMin + "-" + newMax + " em " + wp.world);
            }
        }

        public static void Postfix()
        {
            if (touched == null) return;
            try
            {
                for (int i = 0; i < touched.worldPlacements.Count && i < backup.Count; i++)
                {
                    WorldPlacement wp = touched.worldPlacements[i];
                    if (wp != null)
                        wp.allowedRings = new MinMaxI(backup[i].min, backup[i].max);
                }
            }
            finally
            {
                touched = null;
                backup = null;
            }
        }
    }

    // ---------------------------------------------------------------------

    /// <summary>
    /// Injeta o sol em Cluster.poiPlacements antes da serializacao.
    ///
    /// POR QUE AQUI, E NAO EM AssignClusterLocations:
    ///  1) Cluster.Save e chamado imediatamente depois de AssignClusterLocations e ANTES
    ///     de gravar o arquivo (GenerateClusterWorlds). Logo roda depois de TODOS os
    ///     postfixes dele — inclusive o poiPlacements.Clear() do CGM. Ordem imune.
    ///  2) Save so roda na geracao, nunca num save normal de colonia. Consequencia:
    ///     save antigo NAO ganha sol, e o sol removido pelo jogador NAO volta.
    /// </summary>
    [HarmonyPatch]
    internal static class Cluster_Save_InjectSun_Patch
    {
        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(Cluster), "Save", new[] { typeof(BinaryWriter) });
        }

        public static void Prefix(Cluster __instance)
        {
            try
            {
                if (__instance?.poiPlacements == null) return;

                if (!SunFeature.Enabled)
                {
                    // Opcao desligada: nada e escrito. O save segue vanilla.
                    return;
                }

                if (!SunFeature.ShouldInjectIntoWorldGen())
                {
                    if (OrbitMotor.Diagnostics)
                        Debug.Log(StarMapExpandedMod.LOG_PREFIX
                            + "[SUN] layout controlado pelo jogador (CGM); injecao ignorada.");
                    return;
                }

                if (__instance.poiPlacements.ContainsValue(SunEntity.ID)) return;

                if (__instance.poiPlacements.ContainsKey(SunFeature.Cell))
                {
                    Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                        + "[SUN] celula central ja ocupada por '"
                        + __instance.poiPlacements[SunFeature.Cell] + "'; sol nao injetado.");
                    return;
                }

                __instance.poiPlacements[SunFeature.Cell] = SunEntity.ID;
                Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[SUN] injetado no worldgen em (0,0).");
            }
            catch (Exception e)
            {
                Debug.LogError(StarMapExpandedMod.LOG_PREFIX + "[SUN] falha na injecao: " + e);
            }
        }
    }
}