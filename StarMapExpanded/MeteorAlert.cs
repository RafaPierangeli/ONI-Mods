using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{

    internal static class MeteorAlert
    {
        private const float FallbackLeadSeconds = 60f;
        private const float UnitsPerCell = 600f;

        private sealed class Alert
        {
            public ClusterGridEntity Shower;
            public ClusterGridEntity Planet;
            public ClusterMapMeteorShower.Instance Smi;
            public float ArrivalTime;
            public Notification Notice;
        }

        private enum Source { None = 0, Real = 1, Prazo = 2 }

        private struct Take
        {
            public double Prazo;
            public double Adopted;
            public Source From;
        }

        private static readonly Dictionary<int, Alert> active = new Dictionary<int, Alert>(4);

        private static readonly List<int> scratch = new List<int>(4);
        private static bool loggedDisabled;

        private static double CycleSeconds()
        {
            return (double)GameUtil.GetCurrentTimeInCycles() * UnitsPerCell;
        }

        public static void OnSaveLoaded()
        {
            ClearAll();
            loggedDisabled = false;
        }

        /// <summary>Chamado pelo MeteorNavigator.Scan, uma vez por chuva por varredura.</summary>
        public static void Check(ClusterMapMeteorShower.Instance smi, ClusterGridEntity planet)
        {
            if (smi == null || planet == null) return;
            if (smi.DestinationWorldID < 0) return;

            ClusterGridEntity shower = smi.GetComponent<ClusterGridEntity>();
            if (shower == null) return;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null) return;

            int id = shower.GetInstanceID();
            Take t = Measure(smi);

            if (t.From == Source.None || t.Adopted <= 0.0) { Remove(id); return; }

            if (!cfg.NotifyMeteorShowers)
            {
                if (active.Count > 0) ClearAll();
                if (!loggedDisabled)
                {
                    loggedDisabled = true;
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                        + "[METEOR] alerta DESLIGADO no config.");
                }
                return;
            }

            Alert a;
            active.TryGetValue(id, out a);

            if (a != null && a.Shower == null) { Remove(id); a = null; }

            if (a != null)
            {
                // Rearme/nova tentativa: ArrivalTime mudou -> recria o aviso.
                if (Mathf.Abs(a.ArrivalTime - smi.ArrivalTime) >= 1f) { Remove(id); a = null; }
                else { a.ArrivalTime = smi.ArrivalTime; return; }   // já avisado
            }

            float lead = (cfg.MeteorAlertSeconds > 0f) ? cfg.MeteorAlertSeconds : FallbackLeadSeconds;

            if (t.Adopted > lead) return;

            Notify(smi, shower, planet, id, t, lead);
        }

        public static void Prune()
        {
            if (active.Count == 0) return;

            scratch.Clear();
            foreach (KeyValuePair<int, Alert> kv in active)
            {
                Alert a = kv.Value;
                if (a == null || a.Shower == null) scratch.Add(kv.Key);
            }
            for (int i = 0; i < scratch.Count; i++) Remove(scratch[i]);
            scratch.Clear();
        }

        private static Take Measure(ClusterMapMeteorShower.Instance smi)
        {
            Take t = new Take();
            t.Prazo = (double)smi.ArrivalTime - CycleSeconds();
            t.Adopted = (t.Prazo > 0.0) ? t.Prazo : 0.0;
            t.From = (t.Prazo > 0.0) ? Source.Prazo : Source.None;
            return t;
        }

        private static void Notify(ClusterMapMeteorShower.Instance smi, ClusterGridEntity shower,
                                   ClusterGridEntity planet, int id, Take t, float lead)
        {
            string planetName = planet.GetProperName();

            Alert alert = new Alert
            {
                Shower = shower,
                Planet = planet,
                Smi = smi,
                ArrivalTime = smi.ArrivalTime
            };

            // Título sem números: o NotificationScreen agrupa por titleText.
            string title = string.Format(
                (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.METEOR_TITLE, planetName);

            alert.Notice = new Notification(
                title: title,
                type: NotificationType.BadMinor,
                tooltip: Tooltip,
                tooltip_data: alert,
                expires: false,
                delay: 0f,
                custom_click_callback: new Notification.ClickCallback(OnClick),
                custom_click_data: alert,
                click_focus: shower.transform,
                volume_attenuation: true,
                clear_on_click: false,
                show_dismiss_button: true);

            Notifier notifier = (Game.Instance != null)
                ? Game.Instance.GetComponent<Notifier>()
                : null;

            if (notifier == null)
            {
                return;
            }

            notifier.Add(alert.Notice, planetName);
            active[id] = alert;

        }

        /// <summary>
        /// Tooltip recebe a LISTA do grupo (Func&lt;List&lt;Notification&gt;, object, string&gt;).
        /// O NotificationScreen funde as notificacoes por titleText; com duas chuvas no
        /// mesmo planeta existe UM card e este metodo e' chamado uma vez com as duas.
        ///
        /// NAO usar ReduceMessages: ele devolve NotifierName + contagem, nunca o ETA.
        /// Cada Notification carrega o proprio Alert em tooltipData, entao montamos
        /// uma linha por chuva com o tempo recalculado agora.
        ///
        /// Nenhuma LocString nova: o cabecalho reutiliza METEOR_TITLE e as linhas usam
        /// o nome proprio da chuva + GetFormattedCycles (que ja vem localizado).
        /// </summary>
        private static string Tooltip(List<Notification> notifications, object data)
        {
            Alert dataAlert = data as Alert;
            string planetName = (dataAlert != null && dataAlert.Planet != null)
                ? dataAlert.Planet.GetProperName()
                : "?";

            if (notifications == null || notifications.Count == 0)
                return string.Format(
                    (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.METEOR_FALLBACK, planetName);

            // Caso normal: uma chuva, texto de sempre.
            if (notifications.Count == 1)
                return Single(notifications[0].tooltipData as Alert, planetName);

            // Caso agrupado: cabecalho com o planeta + uma linha por chuva.
            string text = string.Format(
                (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.METEOR_TITLE, planetName) + ":";

            int lines = 0;
            for (int i = 0; i < notifications.Count; i++)
            {
                Alert a = notifications[i].tooltipData as Alert;
                if (a == null || a.Smi == null) continue;

                float eta = (float)Measure(a.Smi).Adopted;
                if (eta <= 0f) continue;

                string showerName = (a.Shower != null) ? a.Shower.GetProperName() : "?";
                text += "\n• " + showerName + ": "
                        + GameUtil.GetFormattedCycles(eta, "F1", false);
                lines++;
            }

            if (lines == 0)
                return string.Format(
                    (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.METEOR_FALLBACK, planetName);

            return text;
        }

        /// <summary>Texto de uma unica chuva.</summary>
        private static string Single(Alert a, string planetName)
        {
            if (a == null || a.Shower == null || a.Smi == null)
                return string.Format(
                    (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.METEOR_FALLBACK, planetName);

            float eta = (float)Measure(a.Smi).Adopted;
            if (eta <= 0f)
                return string.Format(
                    (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.METEOR_FALLBACK, planetName);

            return string.Format((string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.METEOR_TOOLTIP,
                                 planetName, GameUtil.GetFormattedCycles(eta, "F1", false));
        }

        private static void OnClick(object data)
        {
            Alert a = data as Alert;
            if (a == null) return;

            ClusterGridEntity target = (a.Shower != null) ? a.Shower : a.Planet;
            if (target == null) return;

            ClusterFocus.Focus(target);
        }

        private static void Remove(int id)
        {
            Alert a;
            if (!active.TryGetValue(id, out a)) return;
            if (a != null && a.Notice != null) a.Notice.Clear();
            active.Remove(id);
        }

        private static void ClearAll()
        {
            scratch.Clear();
            foreach (KeyValuePair<int, Alert> kv in active) scratch.Add(kv.Key);
            for (int i = 0; i < scratch.Count; i++) Remove(scratch[i]);
            scratch.Clear();
        }
    }
}