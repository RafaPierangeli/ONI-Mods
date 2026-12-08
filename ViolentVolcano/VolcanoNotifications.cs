using System;
using System.Collections.Generic;
using UnityEngine;

namespace ViolentVolcano
{
    public static class VolcanoNotifications
    {
        private static readonly Dictionary<Geyser, Notification> active =
            new Dictionary<Geyser, Notification>();

        public static void NotifyViolentEruption(Geyser geyser)
        {
            if (geyser == null || geyser.gameObject == null) return;
            if (active.ContainsKey(geyser)) return;   // já avisado nesta erupção

            int cell = Grid.PosToCell(geyser.gameObject);
            if (!Grid.IsValidCell(cell)) return;

            string name = geyser.GetProperName();

            Notification notification = new Notification(
                string.Format(STRINGS.UI.NOTIFICATION.TITLE, name),
                NotificationType.Bad,
                OnTooltip,
                null,                                  // expand_click_data
                true,                                  // show_dismiss_button
                0f,                                    // delay
                new Notification.ClickCallback(OnNotificationClick),
                cell,                                  // click_data
                null,                                  // sound
                true,                                  // expires
                false,
                false);

            active[geyser] = notification;
            Game.Instance.FindOrAdd<Notifier>().Add(notification, "");
        }

        /// Chamado no Exit da erupção: libera para a próxima poder notificar de novo.
        public static void Clear(Geyser geyser)
        {
            if (geyser == null) return;
            active.Remove(geyser);
        }

        private static string OnTooltip(List<Notification> notifications, object data)
        {
            int cell = data is int i ? i : -1;
            if (!Grid.IsValidCell(cell)) return STRINGS.UI.NOTIFICATION.TOOLTIP_PLAIN;

            GameObject go = Grid.Objects[cell, 9];
            string name = go != null ? go.GetProperName() : STRINGS.UI.NOTIFICATION.FALLBACK_NAME;
            return string.Format(STRINGS.UI.NOTIFICATION.TOOLTIP, name);
        }

        private static void OnNotificationClick(object data)
        {
            if (!(data is int)) return;
            int cell = (int)data;
            if (!Grid.IsValidCell(cell)) return;

            try
            {
                if (ManagementMenu.Instance != null)
                    ManagementMenu.Instance.CloseClusterMap();

                int worldId = Grid.WorldIdx[cell];
                if (ClusterManager.Instance != null && ClusterManager.Instance.activeWorldId != worldId)
                    ClusterManager.Instance.SetActiveWorld(worldId);

                GameUtil.FocusCamera(cell, true);

                GameObject building = Grid.Objects[cell, 9];
                if (building != null)
                {
                    KSelectable selectable = building.GetComponent<KSelectable>();
                    if (selectable != null)
                        SelectTool.Instance.Select(selectable, false);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[ViolentVolcano] falha no clique da notificacao: " + e);
            }
        }
    }
}