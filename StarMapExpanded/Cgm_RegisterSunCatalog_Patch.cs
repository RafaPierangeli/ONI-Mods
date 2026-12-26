using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using ProcGen;
using UnityEngine;

namespace StarMapExpanded
{
    
    /// <summary>Catálogo: faz o Sol existir como tipo de POI para o CGM.</summary>
    [HarmonyPatch]
    internal static class Cgm_RegisterSunCatalog_Patch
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
                if (__result == null || !SunFeature.Enabled) return;
                if (__result.Contains(SunEntity.ID)) return;
                object data = CgmBridge.MakePoiData(
                    SunEntity.ID,
                    "Sun",
                    "A star at the centre of the starmap.",
                    SunEntity.SunSprite);
                // object data = CgmBridge.MakeSunPoiData();
                if (data == null) return;
                __result[SunEntity.ID] = data;

                if (OrbitMotor.Diagnostics)
                    Debug.Log("[StarMapExpanded] [CGM] Sol registrado no catálogo de POIs.");
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] catálogo: " + e.Message);
            }
        }
    }

    [HarmonyPatch]
    internal static class Cgm_RegisterSunIds_Patch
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
                if (!SunFeature.Enabled) return;
                ICollection<string> ids = __result as ICollection<string>;
                if (ids != null && !ids.Contains(SunEntity.ID)) ids.Add(SunEntity.ID);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] ids: " + e.Message);
            }
        }
    }

    /// <summary>
    /// Garante um grupo de posicionamento do Sol na lista do editor.
    ///
    /// A lista inferior da tela do CGM NÃO vem do catálogo: ela é CustomCluster.POIs,
    /// construída por RegeneratePOIDataFrom → GetPOIGroups(Reference), que percorre
    /// ClusterLayout.poiPlacements (List&lt;SpaceMapPOIPlacement&gt;). Sem um grupo ali,
    /// o sol aparece no catálogo mas não na lista — foi o que você viu no print 2.
    /// </summary>
    [HarmonyPatch]
    internal static class Cgm_EnsureSunGroup_Patch
    {
        private static MethodBase TargetMethod()
        {
            Type mgr = AccessTools.TypeByName("ClusterTraitGenerationManager.ClusterData.CGSMClusterManager");
            return mgr == null ? null : AccessTools.Method(mgr, "RegeneratePOIDataFrom",
                new[] { typeof(string), typeof(string) });
        }

        public static bool Prepare() { CgmBridge.Init(); return CgmBridge.Available; }

        public static void Prefix(string clusterID)
        {
            try
            {
                if (!SunFeature.Enabled || string.IsNullOrEmpty(clusterID)) return;

                ClusterLayout layout;
                if (!SettingsCache.clusterLayouts.clusterCache.TryGetValue(clusterID, out layout)) return;
                if (layout?.poiPlacements == null) return;

                for (int i = 0; i < layout.poiPlacements.Count; i++)
                {
                    SpaceMapPOIPlacement p = layout.poiPlacements[i];
                    if (p?.pois != null && p.pois.Contains(SunEntity.ID)) return;
                }

                SpaceMapPOIPlacement group = new SpaceMapPOIPlacement();
                group.allowedRings = new MinMaxI(0, 0);   // centro
                group.numToSpawn = 1;
                group.guarantee = true;
                group.avoidClumping = true;
                group.canSpawnDuplicates = false;

                // 'pois' tem private set e o ctor não inicializa: reflexão obrigatória.
                typeof(SpaceMapPOIPlacement)
                    .GetProperty("pois")
                    .SetValue(group, new List<string> { SunEntity.ID });

                layout.poiPlacements.Add(group);

                if (OrbitMotor.Diagnostics)
                    Debug.Log("[StarMapExpanded] [CGM] grupo do Sol adicionado a " + clusterID);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] grupo: " + e.Message);
            }
        }
    }
}