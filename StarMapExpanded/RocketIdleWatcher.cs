using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    [HarmonyPatch(typeof(Clustercraft), "OnSpawn")]
    internal static class Clustercraft_OnSpawn_IdleWatcher_Patch
    {
        public static void Postfix(Clustercraft __instance)
        {
            if (__instance == null) return;
            __instance.gameObject.AddOrGet<RocketIdleWatcher>();
            __instance.gameObject.AddOrGet<WormholeCraftButton>();
        }
    }

    public sealed class RocketIdleWatcher : KMonoBehaviour, ISim4000ms
    {
        private Clustercraft craft;
        private float idleSince = -1f;
        private Notification notification;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            craft = GetComponent<Clustercraft>();
        }

        protected override void OnCleanUp()
        {
            ClearNotification();
            base.OnCleanUp();
        }

        public void Sim4000ms(float dt)
        {
            if (craft.IsNullOrDestroyed()) return;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null || !cfg.NotifyIdleRockets)
            {
                ResetIdle();
                return;
            }

            if (!IsIdle())
            {
                ResetIdle();
                return;
            }

            float now = Time.unscaledTime;

            if (idleSince < 0f)
            {
                idleSince = now;
                return;
            }

            if (notification != null) return;
            if (now - idleSince < cfg.IdleNotifySeconds) return;

            Notify();
        }

        private bool IsIdle()
        {
            if (craft.Status != Clustercraft.CraftStatus.InFlight) return false;
            if (craft.IsFlightInProgress()) return false;
            if (!craft.HasTag(GameTags.RocketInSpace)) return false;
            if (craft.HasTag(GameTags.RocketDrilling)) return false;
            if (craft.HasTag(GameTags.RocketCollectingResources)) return false;
            if (craft.Location != craft.Destination) return false;

            return true;
        }

        private void Notify()
        {
            string name = craft.GetProperName();

            notification = new Notification(
                string.Format(MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.ROCKET_IDLE_TITLE, name),
                NotificationType.MessageImportant,
                Tooltip,
                craft,                                     // tooltip_data
                false,                                     // expires: fica até o jogador agir
                0f,                                        // delay
                new Notification.ClickCallback(OnClick),
                craft,                                     // custom_click_data
                null,                                      // click_focus (Transform)
                true,                                      // volume_attenuation
                false,                                     // clear_on_click: NÃO sumir ao clicar
                true);                                     // show_dismiss_button

            Notifier notifier = (Game.Instance != null)
                ? Game.Instance.GetComponent<Notifier>()
                : null;

            if (notifier != null) notifier.Add(notification, "");
        }

        private void ClearNotification()
        {
            if (notification == null) return;

            // Clear() escolhe sozinho: Notifier.Remove se já foi adicionada,
            // NotificationManager caso contrário.
            notification.Clear();
            notification = null;
        }

        private void ResetIdle()
        {
            idleSince = -1f;
            ClearNotification();
        }

        private static void OnClick(object data)
        {
            Clustercraft c = data as Clustercraft;
            if (c.IsNullOrDestroyed()) return;
            ClusterFocus.Focus(c);
        }

        private static string Tooltip(List<Notification> notifications, object data)
        {
            Clustercraft c = data as Clustercraft;
            if (c.IsNullOrDestroyed()) return MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.ROCKET_IDLE_FALLBACK;

            return string.Format(MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.ROCKET_IDLE_TOOLTIP, c.GetProperName());
        }
    }
}