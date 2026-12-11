using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Alerta de chuva de meteoros a caminho de um planeta.
    ///
    /// ═══ BASE DE TEMPO ═══
    /// GameUtil.GetCurrentTimeInCycles() = GetTimeInCycles() + 1  =>  *600 == GetTime() + 600.
    /// É a base do Setup e do TimeUntilNextShower. Usar GetTime() inflava a ETA em 600 s.
    ///
    /// ═══ OFF-BY-ONE DE UMA CÉLULA (medido em jogo, duas vezes) ═══
    /// Setup grava:   Speed = CurrentPath.Count / (ArrivalTime - agora) * 600
    /// Mas CurrentPath é [célula atual, ..., destino]: são Count-1 transições, não Count.
    /// Logo o voo real dura (Count-1)*600/Speed, ou seja, exatamente 600/Speed MENOS que
    /// o prazo anunciado. A chuva chega uma célula antes do ArrivalTime. Sempre.
    ///
    /// Medições que confirmam:
    ///   Gold (speed 2,52): prazo 478s, caiu 236,5s depois -> prazo na queda 241,5s;
    ///                      600/2,52 = 238s. Bate.
    ///   Outra (speed ~4,14): prazo 450s, caiu 305s depois -> prazo na queda 145s;
    ///                      600/4,14 = 145s. Bate.
    ///
    /// Portanto a ETA honesta é:
    ///     real = (ArrivalTime - cicloAtual) - 600/GetSpeed()
    /// Suave (prazo é linear) e exata. NÃO usar CurrentPath.Count*600/Speed: é escada e
    /// está uma célula acima do real. NÃO usar min() entre fontes: elas divergem por
    /// desenho dentro de uma célula e o min() gera o "congela e depois salta".
    ///
    /// ═══ ESTADO ═══
    /// Diag por chuva (um campo por instância, não global): com um único timer estático,
    /// quatro chuvas se suprimiam e o Gold nunca aparecia no log.
    /// Nunca tocar no SMI sem validar a entidade: é StateMachine.Instance, não
    /// UnityEngine.Object ('smi != null' passa destruído, 'smi.gameObject' lança).
    /// </summary>
    internal static class MeteorAlert
    {
        private const float FallbackLeadSeconds = 60f;
        private const float UnitsPerCell = 600f;
        private const float DiagInterval = 10f;

        private sealed class Alert
        {
            public ClusterGridEntity Shower;
            public ClusterGridEntity Planet;
            public ClusterMapMeteorShower.Instance Smi;
            public float ArrivalTime;
            public Notification Notice;
            public float NextDiag;
        }

        private enum Source { None = 0, Real = 1, Prazo = 2 }

        private struct Take
        {
            public double Prazo;
            public double OneCell;
            public double Real;
            public double Adopted;
            public Source From;
            public int PathCount;
            public float Speed;
        }

        private static readonly Dictionary<int, Alert> active = new Dictionary<int, Alert>(4);
        private static readonly Dictionary<int, float> diagNext = new Dictionary<int, float>(4);
        private static readonly List<int> scratch = new List<int>(4);
        private static bool loggedDisabled;

        /// <summary>Base das chuvas. Nunca GameClock.GetTime().</summary>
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
            Diag(shower, planet, id, t);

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

        // ==================================================================

        private static Take Measure(ClusterMapMeteorShower.Instance smi)
        {
            Take t = new Take();

            t.Prazo = (double)smi.ArrivalTime - CycleSeconds();
            t.Speed = smi.GetSpeed();

            ClusterTraveler trav = smi.GetComponent<ClusterTraveler>();
            List<AxialI> path = (trav != null) ? trav.CurrentPath : null;
            t.PathCount = (path != null) ? path.Count : -1;

            if (t.Speed > 0.001f)
            {
                t.OneCell = (double)UnitsPerCell / t.Speed;
                t.Real = t.Prazo - t.OneCell;

                if (t.Real > 0.0) { t.Adopted = t.Real; t.From = Source.Real; }
                else if (t.Prazo > 0.0) { t.Adopted = t.Prazo; t.From = Source.Prazo; }
                else { t.Adopted = 0.0; t.From = Source.None; }
            }
            else
            {
                t.OneCell = 0.0;
                t.Real = 0.0;
                t.Adopted = (t.Prazo > 0.0) ? t.Prazo : 0.0;
                t.From = (t.Prazo > 0.0) ? Source.Prazo : Source.None;
            }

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
                UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] Notifier não encontrado; nenhum alerta exibido.");
                return;
            }

            notifier.Add(alert.Notice, "");
            active[id] = alert;

            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[METEOR] ALERTA: "
                + shower.GetProperName() + " -> " + planetName
                + " | fonte=" + t.From
                + " real=" + Fmt(t.Adopted)
                + " | prazo=" + Fmt(t.Prazo) + " celula=" + Fmt(t.OneCell)
                + " | path=" + t.PathCount + " speed=" + t.Speed.ToString("0.00")
                + " | lead=" + lead.ToString("0")
                + " | world=" + smi.DestinationWorldID);
        }

        private static string Tooltip(List<Notification> notifications, object data)
        {
            Alert a = data as Alert;
            if (a == null || a.Shower == null || a.Smi == null)
                return (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.METEOR_FALLBACK;

            Take t = Measure(a.Smi);
            int secs = Mathf.Max(1, Mathf.RoundToInt((float)t.Adopted));
            string planetName = (a.Planet != null) ? a.Planet.GetProperName() : "?";

            return string.Format(
                (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.METEOR_TOOLTIP, planetName, secs);
        }

        private static void OnClick(object data)
        {
            Alert a = data as Alert;
            if (a == null) return;

            ClusterGridEntity target = (a.Shower != null) ? a.Shower : a.Planet;
            if (target == null) return;

            ClusterFocus.Focus(target);
        }

        /// <summary>Timer POR CHUVA. O global suprimia o log das demais.</summary>
        private static void Diag(ClusterGridEntity shower, ClusterGridEntity planet, int id, Take t)
        {
            float nowU = Time.unscaledTime;

            Alert a;
            active.TryGetValue(id, out a);

            float next;
            if (a != null) next = a.NextDiag;
            else if (!diagNext.TryGetValue(id, out next)) next = 0f;

            if (nowU < next) return;

            if (a != null) a.NextDiag = nowU + DiagInterval;
            else diagNext[id] = nowU + DiagInterval;

            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[METEOR] diag: "
                + shower.GetProperName() + " -> " + planet.GetProperName()
                + " | real=" + Fmt(t.Adopted) + " (" + t.From + ")"
                + " | prazo=" + Fmt(t.Prazo) + " celula=" + Fmt(t.OneCell)
                + " | path=" + t.PathCount + " speed=" + t.Speed.ToString("0.00"));
        }

        private static string Fmt(double v)
        {
            if (v <= 0.0) return "n/d";
            return v.ToString("0") + "s";
        }

        private static void Remove(int id)
        {
            Alert a;
            if (!active.TryGetValue(id, out a)) return;
            if (a != null && a.Notice != null) a.Notice.Clear();
            active.Remove(id);
            diagNext.Remove(id);
        }

        private static void ClearAll()
        {
            scratch.Clear();
            foreach (KeyValuePair<int, Alert> kv in active) scratch.Add(kv.Key);
            for (int i = 0; i < scratch.Count; i++) Remove(scratch[i]);
            scratch.Clear();
            diagNext.Clear();
        }
    }
}