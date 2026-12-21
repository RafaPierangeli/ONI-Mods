using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using ProcGen;
using UnityEngine;

namespace StarMapExpanded
{
        internal static class SunToolboxLimiter
    {
        private static FieldInfo toolboxField;
        private static bool resolved;

        internal static void Apply(object toolkit)
        {
            try
            {
                if (!SunFeature.Enabled || toolkit == null) return;

                if (!resolved)
                {
                    resolved = true;
                    Type t = toolkit.GetType();
                    toolboxField = AccessTools.Field(t, "ToolboxItems");
                }
                if (toolboxField == null) return;

                IDictionary items = toolboxField.GetValue(toolkit) as IDictionary;
                if (items == null || !items.Contains(SunEntity.ID)) return;

                Component entry = items[SunEntity.ID] as Component;   // ToolkitItem : KMonoBehaviour
                if (entry == null) return;

                // Mesma regra do Teapot/Tear: já tem um no mapa → sai do toolbox.
                bool onMap = CgmBridge.IsSunPlacedByPlayer();
                bool shouldShow = !onMap;
                if (entry.gameObject.activeSelf != shouldShow)
                    entry.gameObject.SetActive(shouldShow);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] limite de 1 Sol: " + e.Message);
            }
        }
    }

    [HarmonyPatch]
    internal static class Cgm_SunLimitOne_OnMissingChanged_Patch
    {
        private static MethodBase TargetMethod()
        {
            CgmBridge.Init();
            return CgmBridge.ToolkitTypeRef == null ? null
                : AccessTools.Method(CgmBridge.ToolkitTypeRef, "OnMissingChanged");
        }

        public static bool Prepare() => TargetMethod() != null;
        public static void Postfix(object __instance) => SunToolboxLimiter.Apply(__instance);
    }

    [HarmonyPatch]
    internal static class Cgm_SunLimitOne_Show_Patch
    {
        private static MethodBase TargetMethod()
        {
            CgmBridge.Init();
            return CgmBridge.ToolkitTypeRef == null ? null
                : AccessTools.Method(CgmBridge.ToolkitTypeRef, "Show", new[] { typeof(bool) });
        }

        public static bool Prepare() => TargetMethod() != null;

        // OnMissingChanged não é chamado na abertura da aba (Show só faz ClearFilter),
        // então a entrada pode reaparecer ao trocar de categoria. Este postfix fecha isso.
        public static void Postfix(object __instance) => SunToolboxLimiter.Apply(__instance);
    }
    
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

                object data = CgmBridge.MakeSunPoiData();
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