using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using ProcGen;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Ponte para o Cluster Generation Manager. Tudo por reflection: o mod carrega e
    /// funciona com ou sem o Sgt instalado.
    /// </summary>
    internal static class CgmBridge
    {
        private const string ManagerType = "ClusterTraitGenerationManager.ClusterData.CGSMClusterManager";
        private const string AssetsType  = "ClusterTraitGenerationManager.ModAssets";
        private const string ClusterDataType = "ClusterTraitGenerationManager.ClusterData.CustomClusterData";
        private const string LayoutType  = "ClusterTraitGenerationManager.UI.SO_StarmapEditor.SO_StarmapLayout";
        private const string ToolkitType = "ClusterTraitGenerationManager.UI.SO_StarmapEditor.StarmapToolkit";

        private static bool resolved;

        internal static PropertyInfo PropLoadCustomCluster;
        internal static FieldInfo FieldCustomCluster;
        internal static FieldInfo FieldSoStarmap;        // "_so_Starmap" — CAMPO, não propriedade
        internal static FieldInfo FieldOverridePlacements;
        internal static Type ModAssetsType, PoiDataType, ToolkitTypeRef;
        internal static PropertyInfo PropSoPois, PropSoPoiIds;

        internal static bool Available => PropLoadCustomCluster != null && PoiDataType != null;

        internal static void Init()
        {
            if (resolved) return;
            resolved = true;
            try
            {
                Type mgr     = AccessTools.TypeByName(ManagerType);
                Type cluster = AccessTools.TypeByName(ClusterDataType);
                Type layout  = AccessTools.TypeByName(LayoutType);
                ModAssetsType    = AccessTools.TypeByName(AssetsType);
                ToolkitTypeRef   = AccessTools.TypeByName(ToolkitType);

                if (mgr == null || cluster == null || layout == null || ModAssetsType == null) return;

                PropLoadCustomCluster = mgr.GetProperty("LoadCustomCluster",
                    BindingFlags.Public | BindingFlags.Static);
                FieldCustomCluster    = mgr.GetField("CustomCluster",
                    BindingFlags.Public | BindingFlags.Static);

                FieldSoStarmap = cluster.GetField("_so_Starmap",
                    BindingFlags.NonPublic | BindingFlags.Instance);
                FieldOverridePlacements = layout.GetField("OverridePlacements",
                    BindingFlags.Public | BindingFlags.Instance);

                PoiDataType  = ModAssetsType.GetNestedType("POI_Data", BindingFlags.Public);
                PropSoPois   = ModAssetsType.GetProperty("SO_POIs", BindingFlags.Public | BindingFlags.Static);
                PropSoPoiIds = ModAssetsType.GetProperty("SO_POI_IDs", BindingFlags.Public | BindingFlags.Static);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] ponte indisponível: " + e.Message);
            }
        }

        internal static bool ControlsLayout
        {
            get
            {
                Init();
                if (PropLoadCustomCluster == null) return false;
                try { return (bool)PropLoadCustomCluster.GetValue(null, null); }
                catch { return false; }
            }
        }

        internal static object CustomCluster
        {
            get
            {
                Init();
                try { return FieldCustomCluster?.GetValue(null); } catch { return null; }
            }
        }

        /// <summary>Layout do editor, ou null se o jogador nunca abriu o starmap.</summary>
        internal static object EditorLayout
        {
            get
            {
                object c = CustomCluster;
                if (c == null || FieldSoStarmap == null) return null;
                try { return FieldSoStarmap.GetValue(c); } catch { return null; }
            }
        }

        internal static bool PlayerUsedStarmapEditor => EditorLayout != null;

        internal static bool IsSunPlacedByPlayer()
        {
            object layout = EditorLayout;
            if (layout == null || FieldOverridePlacements == null) return false;
            try
            {
                IDictionary overrides = FieldOverridePlacements.GetValue(layout) as IDictionary;
                if (overrides == null) return false;
                foreach (DictionaryEntry e in overrides)
                    if ((e.Value as string) == SunEntity.ID) return true;
                return false;
            }
            catch { return false; }
        }

        internal static object MakeSunPoiData()
        {
            Init();
            if (PoiDataType == null) return null;
            try
            {
                object data = Activator.CreateInstance(PoiDataType);
                Set(data, "Id", SunEntity.ID);
                Set(data, "Name", "Sun");
                Set(data, "Description", "A star at the centre of the starmap.");
                Set(data, "Sprite", SunEntity.SunSprite);
                Set(data, "HasArtifacts", false);
                return data;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] POI_Data: " + e.Message);
                return null;
            }
        }

        private static void Set(object target, string field, object value)
        {
            FieldInfo f = PoiDataType.GetField(field, BindingFlags.Public | BindingFlags.Instance);
            if (f != null) f.SetValue(target, value);
        }
    }

}