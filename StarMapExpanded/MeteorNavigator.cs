using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Navegação da chuva de meteoros sob planetas em movimento.
    ///
    /// REGRA: se a chuva tem prazo e o alvo está alcançável, realinhar a rota.
    /// Se o planeta veio por cima, ou o prazo venceu, REARMAR com prazo curto — e deixar
    /// ela voar até o planeta pelo caminho vanilla.
    ///
    /// POR QUE NUNCA FORÇAR A CHEGADA: ClusterMapMeteorShower.DestinationReached(smi) faz
    /// smi.DestinationReached() + Util.KDestroyGameObject. Se a state machine ainda está em
    /// 'traveling', o callback de entrada de 'arrived' nunca rodou, OnDestinationReached
    /// não é disparado e o bombardeio não acontece: a chuva desaparece sem cair.
    /// Era exatamente esse o "não iniciou e ele sumiu".
    ///
    /// POR QUE GetSMI E NÃO GetComponent: StateMachine.Instance não é componente solto no
    /// GameObject. O jogo inteiro acessa por GetSMI — inclusive ClusterGrid e bigClusterGrid.
    /// GetComponent devolve null sempre, e era por isso que nenhum [METEOR] aparecia.
    ///
    /// POR QUE Setup PRECISA DE GUARDAS: é vanilla e não valida nada —
    ///   World_Destination.GetComponent<>() sem null-check        -> NRE
    ///   CurrentPath.Count sem null-check                        -> NRE
    ///   GetPath(start == end) devolve lista VAZIA -> count 0    -> Speed 0, congela
    ///   Speed = count / restante, com restante <= 0             -> infinito/negativo
    /// </summary>
    internal static class MeteorNavigator
    {
        /// <summary>Tempo de voo dado ao rearmar uma chuva, em segundos de jogo.</summary>
        private const double RearmSeconds = 30.0;

        /// <summary>Cooldown por chuva, em segundos reais. Sem ele, o rearme se repetiria a
        /// cada segundo e ArrivalTime ficaria eternamente em now+30, nunca chegando.</summary>
        private const float RearmCooldown = 45f;

        private static float nextAudit = -1f;
        private static int lastFound = -1;
        private static bool scoutDone;

        private static readonly List<ClusterGridEntity> buffer = new List<ClusterGridEntity>(16);
        private static readonly Dictionary<int, float> rearmAt = new Dictionary<int, float>();

        /// <summary>Forçar auditoria imediata no próximo Tick (usar após carregar save).</summary>
        public static void OnSaveLoaded()
        {
            nextAudit = -1f;
            lastFound = -1;
            scoutDone = false;
            rearmAt.Clear();
        }

        /// <summary>
        /// Auditoria periódica (1 Hz). Independente de EnablePlanetMotion: um save com
        /// movimento desligado ainda pode trazer chuva congelada, e o caminho null dela
        /// derruba o interceptor intracósmico.
        /// </summary>
        public static void Audit(ClusterGrid grid, ClusterManager cm)
        {
            if (grid == null || cm == null) return;

            float now = Time.unscaledTime;
            if (nextAudit > 0f && now < nextAudit) return;
            nextAudit = now + 1f;

            int found = Scan(grid, cm, -1);

            if (OrbitMotor.Diagnostics && found != lastFound)
            {
                lastFound = found;
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] auditoria: " + found + " chuva(s) em rota.");
            }
        }

        /// <summary>Uma varredura. onlyWorldId &lt; 0 = todos os mundos.</summary>
        public static int Scan(ClusterGrid grid, ClusterManager cm, int onlyWorldId)
        {
            if (grid == null || cm == null) return 0;

            GameClock clock = GameClock.Instance;
            if (clock == null) return 0;

            double now = clock.GetTime();
            int seen = 0;

            // Varredura por camada: independe de GetEntitiesInRange e de isSpawned.
            buffer.Clear();
            foreach (KeyValuePair<AxialI, List<ClusterGridEntity>> kv in grid.cellContents)
            {
                List<ClusterGridEntity> list = kv.Value;
                if (list == null) continue;
                for (int i = 0; i < list.Count; i++)
                {
                    ClusterGridEntity e = list[i];
                    if (e == null) continue;
                    if (e.Layer != EntityLayer.Meteor) continue;
                    buffer.Add(e);
                }
            }

            if (OrbitMotor.Diagnostics && !scoutDone)
            {
                scoutDone = true;
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[METEOR] scout: "
                    + buffer.Count + " entidade(s) na camada Meteor.");
            }

            for (int i = 0; i < buffer.Count; i++)
            {
                ClusterGridEntity e = buffer[i];
                if (e == null) continue;

                ClusterMapMeteorShower.Instance smi =
                    e.GetSMI<ClusterMapMeteorShower.Instance>();
                if (smi == null) continue;

                int wid = smi.DestinationWorldID;
                if (wid < 0) continue;
                if (onlyWorldId >= 0 && wid != onlyWorldId) continue;

                WorldContainer w = cm.GetWorld(wid);
                if (w == null) continue;

                AsteroidGridEntity planet = w.GetComponent<AsteroidGridEntity>();
                if (planet == null) continue;

                seen++;
                Resolve(grid, smi, planet.Location, now);
            }

            buffer.Clear();
            return seen;
        }

        private static void Resolve(ClusterGrid grid, ClusterMapMeteorShower.Instance smi,
                                    AxialI dest, double now)
        {
            if (smi == null) return;

            AxialI self = smi.ClusterGridPosition();
            double remaining = (double)smi.ArrivalTime - now;

            // ---- 1) Planeta veio por cima: self == dest ----
            // IsAtDestination() true -> OnClusterDestinationChanged limpa o path e zera
            // m_movePotential -> Sim200ms retorna cedo -> Location nunca muda ->
            // ClusterLocationChanged nunca dispara -> a state machine nunca vai para
            // 'arrived' e o bombardeio não acontece. A chuva fica imóvel para sempre.
            if (self == dest)
            {
                if (!CanRearm(smi)) return;
                KickOut(grid, smi, dest, now);
                return;
            }

            // ---- 2) Prazo vencido: Speed negativa, nunca alcança 600 ----
            if (remaining <= 0.0)
            {
                if (!CanRearm(smi)) return;
                Log("prazo vencido -> rearmando", smi, dest, remaining);
                Arm(grid, smi, now);
                return;
            }

            // ---- 3) Prazo curto demais para redistribuir a velocidade ----
            if (remaining <= 1.0) return;

            ClusterDestinationSelector sel = smi.GetComponent<ClusterDestinationSelector>();
            if (sel == null) return;

            // Destino já correto, mas o caminho ficou vazio: nada faria ele andar.
            if (sel.GetDestination() == dest)
            {
                ClusterTraveler t = smi.GetComponent<ClusterTraveler>();
                if (t != null)
                {
                    List<AxialI> p = t.CurrentPath;
                    if (p != null && p.Count == 0 && CanRearm(smi))
                    {
                        Log("destino certo, caminho vazio -> rearmando", smi, dest, remaining);
                        Arm(grid, smi, now);
                    }
                }
                return;
            }

            // Sem asteroide visível na célula, GetPath devolve null e Setup estoura em .Count.
            if (grid.GetVisibleEntityOfLayerAtCell(dest, EntityLayer.Asteroid) == null) return;

            ClusterTraveler trav = smi.GetComponent<ClusterTraveler>();
            if (trav == null) return;
            ClusterPathTools.EnsureNotNull(trav);

            try
            {
                smi.Setup(smi.DestinationWorldID, smi.ArrivalTime);
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] não consegui realinhar world=" + smi.DestinationWorldID
                    + ": " + ex.Message);
                return;
            }

            Log("rota realinhada", smi, dest, remaining);
        }

        /// <summary>
        /// Tira a chuva de dentro do planeta e dá prazo curto. A chegada pelo MOVIMENTO REAL
        /// é o único caminho que dispara ClusterLocationChanged -> arrived -> bombardeio.
        /// </summary>
        private static void KickOut(ClusterGrid grid, ClusterMapMeteorShower.Instance smi,
                                    AxialI dest, double now)
        {
            ClusterGridEntity ent = smi.GetComponent<ClusterGridEntity>();
            if (ent == null) return;

            AxialI escape = FindEscape(grid, dest, ent.Location);
            if (escape == AxialI.INVALID)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] sem vizinho livre ao redor de " + ClusterPathTools.Fmt(dest)
                    + "; chuva presa no planeta.");
                return;
            }

            Log("planeta veio por cima -> reposicionando para " + ClusterPathTools.Fmt(escape),
                smi, dest, (double)smi.ArrivalTime - now);

            ent.Location = escape;
            ent.positionDirty = true;

            Arm(grid, smi, now);
        }

        /// <summary>Reagenda para daqui a RearmSeconds e recalcula a velocidade.</summary>
        private static void Arm(ClusterGrid grid, ClusterMapMeteorShower.Instance smi, double now)
        {
            ClusterTraveler trav = smi.GetComponent<ClusterTraveler>();
            if (trav == null) return;
            ClusterPathTools.EnsureNotNull(trav);

            try
            {
                smi.Setup(smi.DestinationWorldID, (float)(now + RearmSeconds));
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] rearme falhou world=" + smi.DestinationWorldID
                    + ": " + ex.Message);
                return;
            }

            // Setup não valida o path. Se veio vazio, Speed = 0 e a chuva congela:
            // registra para o diagnóstico não mentir.
            List<AxialI> p = smi.GetComponent<ClusterTraveler>().CurrentPath;
            if ((p == null || p.Count == 0) && OrbitMotor.Diagnostics)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] rearme sem rota world=" + smi.DestinationWorldID
                    + " (célula " + ClusterPathTools.Fmt(smi.ClusterGridPosition()) + ")");
            }
        }

        private static bool CanRearm(ClusterMapMeteorShower.Instance smi)
        {
            if (smi == null || smi.gameObject == null) return false;

            if (rearmAt.Count > 32) rearmAt.Clear();

            int id = smi.gameObject.GetInstanceID();
            float t = Time.unscaledTime;

            float last;
            if (rearmAt.TryGetValue(id, out last) && t - last < RearmCooldown) return false;

            rearmAt[id] = t;
            return true;
        }

        /// <summary>Vizinho válido de 'center', sem asteroide, mais próximo de 'from'.</summary>
        private static AxialI FindEscape(ClusterGrid grid, AxialI center, AxialI from)
        {
            if (grid == null) return AxialI.INVALID;

            AxialI best = AxialI.INVALID;
            int bestD = int.MaxValue;

            List<AxialI> dirs = AxialI.DIRECTIONS;
            for (int i = 0; i < dirs.Count; i++)
            {
                AxialI n = center + dirs[i];
                if (!grid.IsValidCell(n)) continue;
                if (grid.GetAsteroidAtCell(n) != null) continue;

                int d = AxialUtil.GetDistance(n, from);
                if (d < bestD) { bestD = d; best = n; }
            }
            return best;
        }

        private static void Log(string what, ClusterMapMeteorShower.Instance smi,
                                AxialI dest, double remaining)
        {
            if (!OrbitMotor.Diagnostics) return;
            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[METEOR] " + what
                + " world=" + smi.DestinationWorldID + " -> " + ClusterPathTools.Fmt(dest)
                + " (restam " + remaining.ToString("0") + "s)");
        }
    }
}