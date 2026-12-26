using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Registra as QUATRO bocas como POIs do CGM, cada uma com nome próprio.
    ///
    /// POR QUE AS QUATRO, E NÃO SÓ A: o Cluster_StarmapInit_Patch do SGT faz
    ///     __instance.poiPlacements.Clear();
    /// e reconstrói a partir de OverridePlacements, aceitando apenas o que passa em
    /// ModAssets.IsSOPOI(id). Um B fora de SO_POI_IDs é DESCARTADO em silêncio — foi o
    /// que produziu "só 1 de cada par no mapa".
    ///
    /// Com as quatro registradas, o editor é o único dono do mapa: o jogador coloca e
    /// move cada boca onde quiser, e o SGT respeita. A garantia de par completo migra
    /// para Cluster_Save_RepairWormholePairs_Patch, na geração.
    /// </summary>
    [HarmonyPatch]
    internal static class Cgm_RegisterWormholeCatalog_Patch
    {
        private static MethodBase TargetMethod()
        {
            CgmBridge.Init();
            return CgmBridge.PropSoPois?.GetGetMethod();
        }

        public static bool Prepare() { CgmBridge.Init(); return CgmBridge.Available; }

        public static void Postfix(IDictionary __result)
        {
            try
            {
                if (__result == null || !WormholeOptions.Enabled) return;

                int pairs = WormholeOptions.PairsInEditor;
                for (int v = 0; v < pairs; v++)
                {
                    Register(__result, v, false);
                    Register(__result, v, true);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] catálogo de buracos: " + e.Message);
            }
        }

        private static void Register(IDictionary map, int variant, bool isSecond)
        {
            string id = WormholePrefabs.For(variant, isSecond);
            if (map.Contains(id)) return;

            object data = CgmBridge.MakePoiData(
                id,
                WormholeText.Name(variant, isSecond),
                WormholeText.DescriptionUnknown(variant, 0),
                WormholePrefabs.UISprite(variant));

            if (data == null) return;
            map[id] = data;
        }
    }

    // ----------------------------------------------------------------------

    [HarmonyPatch]
    internal static class Cgm_RegisterWormholeIds_Patch
    {
        private static MethodBase TargetMethod()
        {
            CgmBridge.Init();
            return CgmBridge.PropSoPoiIds?.GetGetMethod();
        }

        public static bool Prepare() { CgmBridge.Init(); return CgmBridge.Available; }

        public static void Postfix(object __result)
        {
            try
            {
                if (!WormholeOptions.Enabled) return;

                ICollection<string> ids = __result as ICollection<string>;
                if (ids == null) return;

                int pairs = WormholeOptions.PairsInEditor;
                for (int v = 0; v < pairs; v++)
                {
                    Add(ids, WormholePrefabs.For(v, false));
                    Add(ids, WormholePrefabs.For(v, true));
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] ids de buracos: " + e.Message);
            }
        }

        private static void Add(ICollection<string> ids, string id)
        {
            if (!ids.Contains(id)) ids.Add(id);
        }
    }
}