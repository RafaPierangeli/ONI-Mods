using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    internal static class MeteorNavigator
    {
        [HarmonyPatch(typeof(ClusterTraveler), "AdvancePathOneStep")]
        internal static class ClusterTraveler_AdvancePathOneStep_MeteorGate_Patch
        {
            private static bool blockLogged;

            /// <summary>
            /// Roda uma vez, no PatchAll: prova que o Harmony aplicou. Foi a falta disso que
            /// deixou o patch anterior mudo — GetComponent&lt;SMI&gt;() devolvia null e o prefix
            /// saia pelo 'return true' sem nenhum aviso.
            /// </summary>
            private static void Prepare(MethodBase original)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] gate instalado em ClusterTraveler.AdvancePathOneStep");
            }
            private static bool Prefix(ClusterTraveler __instance)
            {
                if (__instance == null) return true;

                // GetSMI, NAO GetComponent: Instance e' StateMachine.Instance, nao Component.
                ClusterMapMeteorShower.Instance smi =
                    __instance.gameObject.GetSMI<ClusterMapMeteorShower.Instance>();
                if (smi == null) return true;                       // nao e chuva de meteoro

                List<AxialI> path = __instance.CurrentPath;
                if (path == null || path.Count != 1) return true;    // so o ultimo no

                double now = (double)GameUtil.GetCurrentTimeInCycles() * 600.0;
                if ((double)smi.ArrivalTime <= now) return true;     // prazo venceu: cai

                if (!blockLogged)
                {
                    blockLogged = true;
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                        + "[METEOR] gate segurou o ultimo no | world=" + smi.DestinationWorldID
                        + " falta=" + ((double)smi.ArrivalTime - now).ToString("0.0") + "s");
                }

                return false;                                       // retorno = default = false
            }
        }
        // m_destination é [Serialize] e privado. SetDestination tem
        // DebugUtil.Assert("no world there") e a célula da chuva é espaço VAZIO — por isso
        // escrevemos o campo direto. É o único caminho que funciona quando o planeta anda
        // PARA DENTRO da célula da chuva: nesse caso GetDestination() continua apontando
        // para a célula antiga, e NavigationEvents.FireArrival exige GetDestination()==loc.
        private static readonly FieldInfo SelectorDestination =
            AccessTools.Field(typeof(ClusterDestinationSelector), "m_destination");

        /// <summary>Janela mínima entre duas tentativas de impacto forçado, por chuva.</summary>
        private const float ForceCooldown = 10f;

        private static float nextAudit = -1f;
        private static int lastFound = -1;
        private static bool scoutDone;

        private static readonly List<ClusterGridEntity> buffer = new List<ClusterGridEntity>(16);
        private static readonly Dictionary<int, float> forcedAt = new Dictionary<int, float>();

        public static void OnSaveLoaded()
        {
            nextAudit = -1f;
            lastFound = -1;
            scoutDone = false;
            forcedAt.Clear();
        }

        public static void Audit(ClusterGrid grid, ClusterManager cm)
        {
            if (grid == null || cm == null) return;

            float now = Time.unscaledTime;
            if (nextAudit > 0f && now < nextAudit) return;
            nextAudit = now + 1f;

            int found = Scan(grid, cm, -1, false);
            //MeteorReward.EnsureReady();
            MeteorReward.Audit(grid); 
            MeteorAlert.Prune();

            if (OrbitMotor.Diagnostics && found != lastFound)
            {
                lastFound = found;
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] auditoria: " + found + " chuva(s) em rota.");
            }
        }

        /// <summary>Uma varredura. onlyWorldId &lt; 0 = todos os mundos.</summary>
        public static int Scan(ClusterGrid grid, ClusterManager cm, int onlyWorldId, bool moved)
        {
            if (grid == null || cm == null) return 0;

            GameClock clock = GameClock.Instance;
            if (clock == null) return 0;

            // BASE DAS CHUVAS: GetCurrentTimeInCycles()*600 == GetTime() + 600.
            // É a base do Setup e do TimeUntilNextShower. GetTime() infla a ETA em 600 s.
            double now = (double)GameUtil.GetCurrentTimeInCycles() * 600.0;
            int seen = 0;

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

                ClusterMapMeteorShower.Instance smi = e.GetSMI<ClusterMapMeteorShower.Instance>();
                if (smi == null) continue;

                int wid = smi.DestinationWorldID;
                if (wid < 0) continue;
                if (onlyWorldId >= 0 && wid != onlyWorldId) continue;

                WorldContainer w = cm.GetWorld(wid);
                if (w == null) continue;

                AsteroidGridEntity planet = w.GetComponent<AsteroidGridEntity>();
                if (planet == null) continue;

                seen++;
                MeteorAlert.Check(smi, planet);
                Resolve(grid, smi, planet.Location, now, moved);
            }

            buffer.Clear();
            return seen;
        }


        private static void Resolve(ClusterGrid grid, ClusterMapMeteorShower.Instance smi,
                                    AxialI dest, double now, bool moved)
        {
            if (smi == null) return;

            ClusterGridEntity ent = smi.GetComponent<ClusterGridEntity>();
            if (ent == null) return;

            AxialI self = ent.Location;

            ClusterDestinationSelector sel = smi.GetComponent<ClusterDestinationSelector>();
            if (sel == null) return;

            // ==============================================================
            // CASO 1 — mesma célula: os meteoros estão chegando AGORA.
            //
            // Não exige 'moved': se a chuva está na célula do planeta, o impacto é devido
            // mesmo numa varredura de auditoria. Exigir 'moved' era o que deixava a chuva
            // parada em cima do planeta sem cair.
            // ==============================================================
            if (self == dest)
            {
                ForceArrival(smi, ent, sel, now);
                return;
            }

            // ==============================================================
            // CASO 2 — realinhar para a célula atual do planeta.
            // ==============================================================
            if (sel.GetDestination() == dest) return;

            ClusterTraveler trav = smi.GetComponent<ClusterTraveler>();
            if (trav == null) return;

            // Sem asteroide visível na célula, GetPath devolve null e Setup estoura em .Count.
            if (grid.GetVisibleEntityOfLayerAtCell(dest, EntityLayer.Asteroid) == null) return;

            ClusterPathTools.EnsureNotNull(trav);

            try
            {
                smi.Setup(smi.DestinationWorldID, smi.ArrivalTime);
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] realinhar falhou world=" + smi.DestinationWorldID
                    + ": " + ex.Message);
                return;
            }

            if (OrbitMotor.Diagnostics)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] rota realinhada world=" + smi.DestinationWorldID
                    + " -> " + ClusterPathTools.Fmt(dest)
                    + " (prazo preservado " + ((double)smi.ArrivalTime - now).ToString("0") + "s)");
            }
        }

        /// <summary>
        /// Força a chegada da chuva quando ela já está na célula do planeta.
        ///
        /// Escrever m_destination = self é obrigatório: FireArrival recusa quando
        /// GetDestination() != Location, e depois de o planeta ter andado, o destino da
        /// chuva continua na célula ANTIGA. Era esse detalhe que fazia o caso "planeta
        /// entrou na chuva e nada aconteceu" — inclusive na versão antiga, que chamava
        /// FireArrival sem antes ajustar o destino.
        /// </summary>
        private static void ForceArrival(ClusterMapMeteorShower.Instance smi, ClusterGridEntity ent,
                                         ClusterDestinationSelector sel, double now)
        {
            if (smi.gameObject == null) return;

            int id = smi.gameObject.GetInstanceID();
            float t = Time.unscaledTime;

            float last;
            if (forcedAt.TryGetValue(id, out last) && t - last < ForceCooldown) return;

            if (forcedAt.Count > 32) forcedAt.Clear();
            forcedAt[id] = t;

            double remaining = (double)smi.ArrivalTime - now;

            if (SelectorDestination != null) SelectorDestination.SetValue(sel, ent.Location);

            float prevArrival = smi.ArrivalTime;
            smi.ArrivalTime = (float)now;

            bool fired = NavigationEvents.FireArrival(sel);

            if (!fired) smi.ArrivalTime = prevArrival;

            if (fired)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] chuva na MESMA célula do planeta -> impacto imediato"
                    + " world=" + smi.DestinationWorldID
                    + " em " + ClusterPathTools.Fmt(ent.Location)
                    + " (prazo que sobrava " + remaining.ToString("0") + "s)");
            }
            else
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] chuva sobre o planeta, mas FireArrival recusou"
                    + " world=" + smi.DestinationWorldID
                    + " self=" + ClusterPathTools.Fmt(ent.Location)
                    + " selDest=" + ClusterPathTools.Fmt(sel.GetDestination()));
            }
        }
    }
}