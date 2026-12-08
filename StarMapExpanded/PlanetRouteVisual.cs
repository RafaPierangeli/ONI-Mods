using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Desenha o trajeto do planeta quando ele esta selecionado.
    ///
    /// Chamado por um Postfix em ClusterMapVisualizer.RefreshPathDrawing. O metodo do
    /// jogo sai cedo para asteroides (GetComponent&lt;ClusterTraveler&gt;() == null), entao
    /// o campo mapPath fica livre para nos.
    ///
    /// Prepare() desativa o patch inteiro se algum campo sumir numa atualizacao do jogo,
    /// em vez de quebrar em runtime com FieldInfo nulo.
    /// </summary>
    [HarmonyPatch(typeof(ClusterMapVisualizer), "RefreshPathDrawing")]
    internal static class ClusterMapVisualizer_RefreshPathDrawing_Patch
    {
        public static bool Prepare()
        {
            bool ok = Fields.Entity != null && Fields.MapPath != null
                   && Fields.IsSelected != null && Fields.PathDrawer != null;
            if (!ok)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "rota do planeta desativada: campos do ClusterMapVisualizer mudaram.");
            }
            return ok;
        }

        public static void Postfix(ClusterMapVisualizer __instance)
        {
            try { PlanetRouteVisual.Refresh(__instance); }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX + "rota do planeta: " + e);
            }
        }
    }

    internal static class Fields
    {
        public static readonly FieldInfo Entity =
            AccessTools.Field(typeof(ClusterMapVisualizer), "entity");
        public static readonly FieldInfo MapPath =
            AccessTools.Field(typeof(ClusterMapVisualizer), "mapPath");
        public static readonly FieldInfo IsSelected =
            AccessTools.Field(typeof(ClusterMapVisualizer), "isSelected");
        public static readonly FieldInfo PathDrawer =
            AccessTools.Field(typeof(ClusterMapVisualizer), "pathDrawer");
    }

    internal static class PlanetRouteVisual
    {
        public static void Refresh(ClusterMapVisualizer vis)
        {
            if (vis == null) return;

            ClusterGridEntity entity = Fields.Entity.GetValue(vis) as ClusterGridEntity;
            if (entity == null) return;

            AsteroidGridEntity planet = entity as AsteroidGridEntity;
            if (planet == null) return;                         // so planeta

            bool selected = (bool)Fields.IsSelected.GetValue(vis);
            ClusterMapPath path = Fields.MapPath.GetValue(vis) as ClusterMapPath;

            // Inicializadas antes: com curto-circuito em '&&' o compilador nao sabe
            // que os 'out' foram atribuidos, e acusa "unassigned local variable".
            List<AxialI> route = null;
            bool isRing = false;
            bool hasRoute = false;

            if (selected)
                hasRoute = PlanetMover.TryGetRoute(planet, out route, out isRing);

            if (!hasRoute || route == null || route.Count < 2)
            {
                if (path != null)
                {
                    Util.KDestroyGameObject(path);
                    Fields.MapPath.SetValue(vis, null);
                }
                return;
            }

            if (path == null)
            {
                ClusterMapPathDrawer drawer = Fields.PathDrawer.GetValue(vis) as ClusterMapPathDrawer;
                if (drawer == null) return;

                path = drawer.AddPath();
                Fields.MapPath.SetValue(vis, path);
            }

            List<Vector2> pts = ClusterMapPathDrawer.GetDrawPathList(
                vis.transform.GetLocalPosition(), route);

            path.SetPoints(pts);

            ClusterMapScreen screen = ClusterMapScreen.Instance;
            path.SetColor(screen != null ? screen.rocketSelectedPathColor : Color.white);
        }
    }
}