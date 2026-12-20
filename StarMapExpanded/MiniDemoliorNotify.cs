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

    internal static class ClusterEta
    {
        internal static float SecondsLeft(ClusterGridEntity entity)
        {
            return entity.IsNullOrDestroyed() ? 0f : SecondsLeft(entity.gameObject);
        }

        internal static float SecondsLeft(GameObject go)
        {
            if (go.IsNullOrDestroyed()) return 0f;

            ClusterTraveler traveler = go.GetComponent<ClusterTraveler>();
            if (traveler == null) return 0f;

            // Sem guarda, speed == 0 devolveria Infinity e o card mostraria "Infinity cycles".
            float speed = traveler.getSpeedCB != null ? traveler.getSpeedCB() : 0f;
            if (speed <= 0.001f) return 0f;

            return traveler.TravelETA(traveler.Destination);
        }
    }


    internal static class MiniDemoliorNotify
    {
        private static readonly Dictionary<int, Notification> craters =
            new Dictionary<int, Notification>();

        // ==================================================================
        // Spawn
        // ==================================================================

        internal static Notification Make(MiniDemolior mini, int fallbackWorldId = -1)
        {
            if (mini.IsNullOrDestroyed()) return null;

            ClusterGridEntity self = mini.GetComponent<ClusterGridEntity>();
            if (self == null) return null;

            ClusterMapLargeImpactor.Instance smi =
                mini.gameObject.GetSMI<ClusterMapLargeImpactor.Instance>();

            int worldId = (smi != null && smi.DestinationWorldID >= 0)
                ? smi.DestinationWorldID
                : fallbackWorldId;

            DemoliorSite site = new DemoliorSite
            {
                Craft = mini.gameObject,
                Cell = self.Location,
                Radius = mini.RadiusCells,
                WorldName = WorldName(worldId),
            };

            return new Notification(
                string.Format(MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_SPAWN_TITLE, site.WorldName),
                NotificationType.MessageImportant,
                SpawnTooltip,
                site,       // tooltip_data
                false,      // expires: fica até o jogador agir
                0f,         // delay
                new Notification.ClickCallback(OnClickSpawn),
                site,       // custom_click_data
                null,       // click_focus
                true,       // volume_attenuation
                false,      // clear_on_click
                true);      // show_dismiss_button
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

        internal static void Add(Notification n)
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
            GameUtil.FocusCameraOnWorld(worldId, Grid.CellToPos(s.Cell), 8f);
        }

                // ==================================================================
        // Tooltips
        // ==================================================================

        /// <summary>
        /// Tooltip do spawn. Recebe a LISTA do grupo: NotificationScreen funde as
        /// notificacoes por titleText, entao dois mini-demolidores indo para o mesmo
        /// planeta caem num card so e este metodo e' chamado uma vez com os dois.
        ///
        /// NAO usar ReduceMessages: ele devolve NotifierName + contagem, nunca o ETA.
        /// Pior aqui: Add(n, "") grava NotifierName vazio, entao ReduceMessages(false)
        /// anexava linhas em branco ao texto.
        /// </summary>
        private static string SpawnTooltip(List<Notification> list, object data)
        {
            DemoliorSite own = data as DemoliorSite;
            if (own == null && list != null && list.Count > 0)
                own = list[0].tooltipData as DemoliorSite;

            if (own == null) return "";

            // Caso normal: um demolidor, o texto de sempre.
            if (list == null || list.Count <= 1) return FormatSpawn(own);

            // Agrupado: uma linha por demolidor, cada uma com o proprio ETA.
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            int lines = 0;

            for (int i = 0; i < list.Count; i++)
            {
                DemoliorSite s = list[i].tooltipData as DemoliorSite;
                if (s == null) continue;

                if (lines > 0) sb.Append('\n');
                sb.Append("- ").Append(FormatSpawn(s));
                lines++;
            }

            return (lines > 0) ? sb.ToString() : FormatSpawn(own);
        }

        /// <summary>Uma linha do texto de spawn, com o ETA lido agora.</summary>
        private static string FormatSpawn(DemoliorSite s)
        {
            // Lido na hora da exibicao: se o planeta se moveu, o numero ja vem atualizado.
            float secs = ClusterEta.SecondsLeft(s.Craft);

            // Sempre formatado. O ramo antigo passava o float cru quando secs <= 0 e o
            // card mostrava "0" sem unidade no slot de ciclos.
            return string.Format(
                MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_SPAWN_TOOLTIP,
                s.WorldName, s.Radius,
                GameUtil.GetFormattedCycles(Mathf.Max(0f, secs), "F1", false));
        }

        private static string ImpactTooltip(List<Notification> list, object data)
        {
            CraterSite s = data as CraterSite;
            if (s == null || !Grid.IsValidCell(s.Cell))
                return MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_IMPACT_TOOLTIP_PLAIN;

            int worldId = Grid.WorldIdx[s.Cell];

            // Impacto nunca agrupa: 'craters' guarda UM por mundo e o titleText inclui o
            // nome do planeta, entao dois avisos de impacto tem titulos distintos.
            // ReduceMessages(true) aqui so acrescentava "\n(1)" com nome vazio.
            return string.Format(
                MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_IMPACT_TOOLTIP,
                WorldName(worldId), s.Radius);
        }

        // private static string SpawnTooltip(List<Notification> list, object data)
        // {
        //     DemoliorSite s = data as DemoliorSite;
        //     if (s == null) return "";

        //     // Lido na hora da exibição: se o planeta se moveu, o número já vem atualizado.

        //     float secs = ClusterEta.SecondsLeft(s.Craft);
        //     if (secs <= 0f)
        //         return string.Format(MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_SPAWN_TOOLTIP,
        //                              s.WorldName, s.Radius);

        //     return string.Format(MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_SPAWN_TOOLTIP,
        //                          s.WorldName, s.Radius, GameUtil.GetFormattedCycles(secs, "F1", false));
        // }

        // private static string ImpactTooltip(List<Notification> list, object data)
        // {
        //     CraterSite s = data as CraterSite;
        //     if (s == null || !Grid.IsValidCell(s.Cell))
        //         return MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_IMPACT_TOOLTIP_PLAIN;

        //     int worldId = Grid.WorldIdx[s.Cell];
        //     return string.Format(MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.MINIDEMOLIOR_IMPACT_TOOLTIP,
        //                          WorldName(worldId), s.Radius)
        //          + list.ReduceMessages(true);
        // }

        private static string WorldName(int worldId)
        {
            WorldContainer w = ClusterManager.Instance.GetWorld(worldId);
            if (w == null) return "planet";

            ClusterGridEntity ent = w.GetComponent<ClusterGridEntity>();
            return ent != null ? ent.Name : "planet";
        }
    }
}