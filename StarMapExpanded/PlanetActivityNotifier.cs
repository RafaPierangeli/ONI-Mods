using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Avisos de evento do mapa estelar: planeta andou e órbita girou.
    /// Por evento, por planeta, com um toggle para cada tipo.
    ///
    /// Usei argumentos NOMEADOS no construtor do Notification de propósito: a ordem
    /// posicional (12 parâmetros) já causou confusão entre clear_on_click e
    /// show_dismiss_button neste projeto.
    ///
    /// clear_on_click = true: evento transitório, o clique consome o aviso.
    /// expires = true: não deixa pilha no HUD.
    ///
    /// NÃO notifica planeta não descoberto — avisar "X se moveu" de um planeta que o
    /// jogador nunca viu entrega informação de mapa de graça.
    /// </summary>
    internal static class PlanetActivityNotifier
    {
        private static readonly Dictionary<int, float> movedAt = new Dictionary<int, float>(8);
        private static readonly Dictionary<int, float> orbitAt = new Dictionary<int, float>(8);

        /// <summary>Limpa o estado estático ao carregar save (mesma regra dos outros módulos).</summary>
        public static void OnSaveLoaded()
        {
            movedAt.Clear();
            orbitAt.Clear();
        }

        public static void PlanetMoved(ClusterGridEntity planet)
        {
            ModOptions cfg = ModSettings.Current;
            if (cfg == null || !cfg.NotifyPlanetMoved) return;
            if (!IsKnown(planet)) return;
            if (OnCooldown(movedAt, planet, cfg)) return;

            string name = planet.GetProperName();

            Add(
                string.Format((string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.PLANET_MOVED_TITLE, name),
                MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.PLANET_MOVED_TOOLTIP,
                planet);
        }

        public static void OrbitRotated(ClusterGridEntity planet)
        {
            ModOptions cfg = ModSettings.Current;
            if (cfg == null || !cfg.NotifyOrbitRotated) return;
            if (!IsKnown(planet)) return;
            if (OnCooldown(orbitAt, planet, cfg)) return;

            string name = planet.GetProperName();

            Add(
                string.Format((string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.PLANET_ORBIT_TITLE, name),
                MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.PLANET_ORBIT_TOOLTIP,
                planet);
        }

        private static void Add(string title, LocString tooltipFormat, ClusterGridEntity target)
        {
            // Formatado FORA do lambda, uma vez só: o tooltip é chamado a cada hover.
            string body = string.Format((string)tooltipFormat, target.GetProperName());

            Notification n = new Notification(
                title: title,
                type: NotificationType.Neutral,
                tooltip: (list, data) => body,
                tooltip_data: target,
                expires: true,
                delay: 0f,
                custom_click_callback: new Notification.ClickCallback(OnClick),
                custom_click_data: target,
                click_focus: null,
                volume_attenuation: true,
                clear_on_click: true,
                show_dismiss_button: true);

            Notifier notifier = (Game.Instance != null)
                ? Game.Instance.GetComponent<Notifier>()
                : null;

            if (notifier != null) notifier.Add(n, "");
        }

        private static void OnClick(object data)
        {
            ClusterGridEntity e = data as ClusterGridEntity;
            if (e == null) return;
            ClusterFocus.Focus(e);
        }

        /// <summary>Planeta descoberto = célula visível. Mesma checagem que o OrbitMotor já usa.</summary>
        private static bool IsKnown(ClusterGridEntity planet)
        {
            ClusterGrid grid = ClusterGrid.Instance;
            if (grid == null || planet.IsNullOrDestroyed()) return false;
            return grid.IsCellVisible(planet.Location);
        }

        private static bool OnCooldown(Dictionary<int, float> table, ClusterGridEntity planet,
                                       ModOptions cfg)
        {
            if (cfg.PlanetNotifyCooldownSeconds <= 0f) return false;

            int id = planet.gameObject.GetInstanceID();
            float now = Time.unscaledTime;

            float last;
            if (table.TryGetValue(id, out last)
                && now - last < cfg.PlanetNotifyCooldownSeconds) return true;

            if (table.Count > 64) table.Clear();
            table[id] = now;
            return false;
        }
    }
}