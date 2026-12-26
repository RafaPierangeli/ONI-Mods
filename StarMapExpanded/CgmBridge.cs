using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Ponte para o Cluster Generation Manager. Tudo por reflection: o mod carrega e
    /// funciona com ou sem o Sgt instalado.
    ///
    /// SÓ O QUE É USADO: catálogo de POIs (SO_POIs / SO_POI_IDs), a criação de POI_Data,
    /// e a pergunta "o CGM está no comando deste layout?" (ControlsLayout /
    /// PlayerUsedStarmapEditor). O acesso ao toolbox (ToolboxItems / Grid) mora no
    /// Cgm_UniquePoiHide_Patch, que resolve os campos na própria instância.
    /// </summary>
    internal static class CgmBridge
    {
        private const string ManagerType =
            "ClusterTraitGenerationManager.ClusterData.CGSMClusterManager";
        private const string AssetsType = "ClusterTraitGenerationManager.ModAssets";
        private const string ClusterDataType =
            "ClusterTraitGenerationManager.ClusterData.CustomClusterData";
        private const string ToolkitType =
            "ClusterTraitGenerationManager.UI.SO_StarmapEditor.StarmapToolkit";

        private static bool resolved;

        internal static PropertyInfo PropLoadCustomCluster;
        internal static FieldInfo FieldCustomCluster;
        internal static FieldInfo FieldSoStarmap;        // "_so_Starmap" — CAMPO, não propriedade
        internal static Type ModAssetsType, PoiDataType, ToolkitTypeRef;
        internal static PropertyInfo PropSoPois, PropSoPoiIds;

        internal static bool Available => PropLoadCustomCluster != null && PoiDataType != null;

        internal static void Init()
        {
            if (resolved) return;
            resolved = true;
            try
            {
                Type mgr = AccessTools.TypeByName(ManagerType);
                Type cluster = AccessTools.TypeByName(ClusterDataType);
                ModAssetsType = AccessTools.TypeByName(AssetsType);
                ToolkitTypeRef = AccessTools.TypeByName(ToolkitType);

                if (mgr == null || cluster == null || ModAssetsType == null) return;

                PropLoadCustomCluster = mgr.GetProperty("LoadCustomCluster",
                    BindingFlags.Public | BindingFlags.Static);
                FieldCustomCluster = mgr.GetField("CustomCluster",
                    BindingFlags.Public | BindingFlags.Static);

                FieldSoStarmap = cluster.GetField("_so_Starmap",
                    BindingFlags.NonPublic | BindingFlags.Instance);

                PoiDataType = ModAssetsType.GetNestedType("POI_Data", BindingFlags.Public);
                PropSoPois = ModAssetsType.GetProperty("SO_POIs",
                    BindingFlags.Public | BindingFlags.Static);
                PropSoPoiIds = ModAssetsType.GetProperty("SO_POI_IDs",
                    BindingFlags.Public | BindingFlags.Static);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] ponte indisponível: " + e.Message);
            }
        }

        /// <summary>POI_Data parametrizado — serve sol e buracos.</summary>
        internal static object MakePoiData(string id, string name, string description, Sprite sprite)
        {
            Init();
            if (PoiDataType == null) return null;

            try
            {
                object data = Activator.CreateInstance(PoiDataType);
                Set(data, "Id", id);
                Set(data, "Name", name);
                Set(data, "Description", description);
                Set(data, "Sprite", sprite);
                Set(data, "HasArtifacts", false);
                return data;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] POI_Data '" + id + "': " + e.Message);
                return null;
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

        private static void Set(object target, string field, object value)
        {
            FieldInfo f = PoiDataType.GetField(field, BindingFlags.Public | BindingFlags.Instance);
            if (f != null) f.SetValue(target, value);
        }
    }
}