using System;
using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    
    /// <summary>Payload do impacto. A célula já carrega o mundo (Grid.WorldIdx).</summary>
    internal sealed class CraterSite
    {
        public int Cell;
        public int Radius;
    }

    /// <summary>Payload do spawn: aqui o objeto ainda existe e deve ser seguido.</summary>
    internal sealed class DemoliorSite
    {
        public GameObject Craft;
        public AxialI Cell;
        public int Radius;
        public string WorldName;
    }

    internal static class MiniDemoliorNotify
    {
        private const string LOG = StarMapExpandedMod.LOG_PREFIX + "[MINI-UI] ";

        /// <summary>Um alerta vermelho por planeta: impactos seguidos não empilham.</summary>
        private static readonly Dictionary<int, Notification> craters =
            new Dictionary<int, Notification>();

        // ==================================================================
        // Spawn
        // ==================================================================
        // internal static void Spawn(GameObject craft, AxialI cell, string worldName, int radius)
        // {
        //     if (craft == null) return;

        //     DemoliorSite site = new DemoliorSite
        //     {
        //         Craft = craft,
        //         Cell = cell,
        //         Radius = radius,
        //         WorldName = worldName
        //     };

        //     Add(new Notification(
        //         string.Format(MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_SPAWN_TITLE, worldName),
        //         NotificationType.MessageImportant,
        //         SpawnTooltip,
        //         site,       // tooltip_data
        //         true,      // expires
        //         0f,         // delay
        //         new Notification.ClickCallback(OnClickSpawn),
        //         site,       // custom_click_data
        //         null,       // click_focus
        //         true,       // volume_attenuation
        //         false,      // clear_on_click: o jogador volta várias vezes
        //         true));     // show_dismiss_button
        // }


internal static void Spawn(GameObject craft, int worldId, int radius)
        {
            if (craft == null) return;
            ClusterGridEntity self = craft.GetComponent<ClusterGridEntity>();

            DemoliorSite site = new DemoliorSite
    {
        Craft = craft,
        Cell = self.Location,
        Radius = radius,
        WorldName = WorldName(worldId)     // já trata mundo ausente
    };

            Add(new Notification(
                string.Format(MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_SPAWN_TITLE, WorldName(worldId)),
                NotificationType.MessageImportant,
                SpawnTooltip,
                site,       // tooltip_data
                true,      // expires
                0f,         // delay
                new Notification.ClickCallback(OnClickSpawn),
                site,       // custom_click_data
                null,       // click_focus
                true,       // volume_attenuation
                false,      // clear_on_click: o jogador volta várias vezes
                true));     // show_dismiss_button
        }


        // ==================================================================
        // Impacto
        // ==================================================================
        internal static void Impact(int cell, int radius)
{
    if (!Grid.IsValidCell(cell)) return;

    int worldId = Grid.WorldIdx[cell];

            // Substitui o alerta anterior do mesmo planeta em vez de empilhar.
            Notification old;
            if (craters.TryGetValue(worldId, out old))
            {
                if (old != null) old.Clear();
                craters.Remove(worldId);
            }

            CraterSite site = new CraterSite { Cell = cell, Radius = radius };

            Notification n = new Notification(
                string.Format(MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_IMPACT_TITLE, WorldName(worldId)),
                NotificationType.Bad,
                ImpactTooltip,
                site,       // tooltip_data: sem isto o texto detalhado nunca aparece
                true,       // expires
                1f,         // delay
                new Notification.ClickCallback(OnClickImpact),
                site,       // custom_click_data
                null,       // click_focus
                true,       // volume_attenuation
                true,       // clear_on_click: alerta vermelho some ao ser visto
                true);      // show_dismiss_button

            craters[worldId] = n;
            Add(n);
        }

        private static void Add(Notification n)
        {
            if (Game.Instance == null) return;
            Game.Instance.FindOrAdd<Notifier>().Add(n, "");
        }

        // ==================================================================
        // Cliques
        // ==================================================================
        private static void OnClickSpawn(object data)
        {
            DemoliorSite s = data as DemoliorSite;
            if (s == null) return;

            ClusterGridEntity e = s.Craft != null ? s.Craft.GetComponent<ClusterGridEntity>() : null;
            if (e != null) { ClusterFocus.Focus(e); return; }

            // Abatido antes do clique: sem entidade, só centraliza o mapa estelar.
            if (s.Cell == AxialI.INVALID) return;
            ManagementMenu menu = ManagementMenu.Instance;
            if (menu != null) menu.OpenClusterMap();
            ClusterMapScreen screen = ClusterMapScreen.Instance;
            if (screen != null) screen.SetTargetFocusPosition(s.Cell, 0f);
        }

        private static void OnClickImpact(object data)
{
    CraterSite s = data as CraterSite;
    if (s == null || !Grid.IsValidCell(s.Cell)) return;

    int worldId = Grid.WorldIdx[s.Cell];
    if (worldId == 255) return;

    craters.Remove(worldId);

    // Fecha o starmap, troca de mundo se preciso e para a camera na cratera.
    // 8f = zoom fechado (a faixa vai de minOrthographicSize ate 20).
    // HUD: e que fecha o mapa? ActiveWorldStarWipe chama ManagementMenu.CloseAll().
    GameUtil.FocusCameraOnWorld(worldId, Grid.CellToPos(s.Cell), 8f);
}

        // ==================================================================
        // Tooltips
        // ==================================================================
        private static string SpawnTooltip(List<Notification> list, object data)
        {
            DemoliorSite s = data as DemoliorSite;
            if (s == null) return "";
            return string.Format(MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_SPAWN_TOOLTIP, s.WorldName, s.Radius)
                 + list.ReduceMessages(false);
        }

        private static string ImpactTooltip(List<Notification> list, object data)
        {
            CraterSite s = data as CraterSite;
            if (s == null || !Grid.IsValidCell(s.Cell))
                return MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_IMPACT_TOOLTIP_PLAIN;

            int worldId = Grid.WorldIdx[s.Cell];
            return string.Format(MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_IMPACT_TOOLTIP,
                                 WorldName(worldId), s.Radius)
                 + list.ReduceMessages(false);
        }

        private static string WorldName(int worldId)
        {
            WorldContainer w = ClusterManager.Instance.GetWorld(worldId);
            if (w == null) return "planet";

            ClusterGridEntity ent = w.GetComponent<ClusterGridEntity>();
            return ent != null ? ent.Name : "planet";
        }
    }
}