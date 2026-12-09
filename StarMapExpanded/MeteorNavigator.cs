using System.Collections.Generic;
using UnityEngine;
using System.Reflection;
using HarmonyLib;

namespace StarMapExpanded
{

    internal static class MeteorNavigator
    {

        // m_destination é [Serialize] e privado, mas estável: o Rocket Expanded lê o
        // mesmo campo em ClusterDestinationSelector_Patches. Escrevemos por reflexão
        // porque SetDestination tem DebugUtil.Assert exigindo mundo na célula — e a
        // célula do meteoro é espaço vazio.
        private static readonly FieldInfo SelectorDestination =
            AccessTools.Field(typeof(ClusterDestinationSelector), "m_destination");

        /// <summary>Tempo de voo dado ao rearmar uma chuva, em segundos de jogo.</summary>
        private const double RearmSeconds = 30.0;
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

        public static void Audit(ClusterGrid grid, ClusterManager cm)
        {
            if (grid == null || cm == null) return;

            float now = Time.unscaledTime;
            if (nextAudit > 0f && now < nextAudit) return;
            nextAudit = now + 1f;

            int found = Scan(grid, cm, -1,false);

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
                Resolve(grid, smi, planet.Location, now, moved);
            }

            buffer.Clear();
            return seen;
        }

        //        private static void Resolve(ClusterGrid grid, ClusterMapMeteorShower.Instance smi,
        //                             AxialI dest, double now, bool moved)
        // {
        //     if (smi == null) return;

        //     ClusterGridEntity ent = smi.GetComponent<ClusterGridEntity>();
        //     if (ent == null) return;

        //     AxialI self = ent.Location;
        //     double remaining = (double)smi.ArrivalTime - now;

        //     ClusterDestinationSelector sel = smi.GetComponent<ClusterDestinationSelector>();
        //     if (sel == null) return;

        //     if (self == dest)
        //     {
        //         if (!CanRearm(smi)) return;

        //         if (NavigationEvents.FireArrival(sel))
        //         {
        //             Log("planeta na célula -> chegada forçada", smi, dest, remaining);
        //         }
        //         return;
        //     }

        //                 // ---- 1-b) O planeta VEIO AO ENCONTRO da chuva ----
        //     // Faltava isto: o bloco acima só cobre a célula idêntica. Se o planeta
        //     // atravessa o caminho restante, ou encosta na chuva, os meteoros já estão
        //     // chegando — o impacto é agora.
        //     //
        //     // Só vale quando o planeta acabou de andar (moved == true). Na auditoria de
        //     // 1 Hz não: um planeta parado ao lado de uma chuva recém-criada não pode
        //     // fazê-la cair no primeiro segundo de jogo.
        //     if (moved && CanRearm(smi) && IsMeeting(grid, dest, self, trav))
        //     {
        //         // FireArrival só dispara se o destino for a própria célula.
        //         if (sel.GetDestination() != self) sel.SetDestination(self);

        //         if (NavigationEvents.FireArrival(sel))
        //         {
        //             Log("planeta ao encontro -> chegada forçada", smi, dest, remaining);
        //             return;
        //         }
        //     }

        //     // ---- 2) Prazo vencido longe do planeta: Speed negativa, nunca alcança 600 ----
        //     if (remaining <= 0.0)
        //     {
        //         if (!CanRearm(smi)) return;
        //         Log("prazo vencido -> rearmando", smi, dest, remaining);
        //         Arm(grid, smi, now);
        //         return;
        //     }

        //     if (remaining <= 1.0) return;

        //     // Destino correto mas caminho vazio: nada faria ele andar.
        //     if (sel.GetDestination() == dest)
        //     {
        //         ClusterTraveler t = smi.GetComponent<ClusterTraveler>();
        //         if (t != null)
        //         {
        //             List<AxialI> p = t.CurrentPath;
        //             if (p != null && p.Count == 0 && CanRearm(smi))
        //             {
        //                 Log("destino certo, caminho vazio -> rearmando", smi, dest, remaining);
        //                 Arm(grid, smi, now);
        //             }
        //         }
        //         return;
        //     }

        //     // Sem asteroide visível na célula, GetPath devolve null e Setup estoura em .Count.
        //     if (grid.GetVisibleEntityOfLayerAtCell(dest, EntityLayer.Asteroid) == null) return;

        //     ClusterTraveler trav = smi.GetComponent<ClusterTraveler>();
        //     if (trav == null) return;
        //     ClusterPathTools.EnsureNotNull(trav);

        //     try
        //     {
        //         smi.Setup(smi.DestinationWorldID, smi.ArrivalTime);
        //     }
        //     catch (System.Exception ex)
        //     {
        //         UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
        //             + "[METEOR] não consegui realinhar world=" + smi.DestinationWorldID
        //             + ": " + ex.Message);
        //         return;
        //     }

        //     Log("rota realinhada", smi, dest, remaining);
        // }
        
                private static void Resolve(ClusterGrid grid, ClusterMapMeteorShower.Instance smi,
                                    AxialI dest, double now, bool moved)
        {
            if (smi == null) return;

            ClusterGridEntity ent = smi.GetComponent<ClusterGridEntity>();
            if (ent == null) return;

            AxialI self = ent.Location;
            double remaining = (double)smi.ArrivalTime - now;

            ClusterDestinationSelector sel = smi.GetComponent<ClusterDestinationSelector>();
            if (sel == null) return;

            // Declarado AQUI, antes de qualquer uso. Era essa a causa do
            // "Cannot use local variable 'trav' before it is declared".
            ClusterTraveler trav = smi.GetComponent<ClusterTraveler>();

            // ---- 1) Já na célula do planeta: chegada forçada ----
            if (self == dest)
            {
                if (!CanRearm(smi)) return;

                if (NavigationEvents.FireArrival(sel))
                {
                    Log("planeta na célula -> chegada forçada", smi, dest, remaining);
                }
                return;
            }

                        // ---- 1-b) O planeta VEIO AO ENCONTRO da chuva ----
            // IsMeeting antes de CanRearm: CanRearm registra o instante e consome uma
            // janela de 45 s, então só deve ser gasto quando a chegada vai acontecer.
            if (moved && IsMeeting(grid, dest, self, trav) && CanRearm(smi))
            {
                if (SelectorDestination != null)
                {
                    // NÃO usar sel.SetDestination(self): a célula do meteoro está VAZIA e
                    // SetDestination tem DebugUtil.Assert("no world there") — era o crash.
                    // Escrevemos o campo direto e deixamos o FireArrival fazer a transição
                    // igual ao caso self == dest, que já está validado em jogo.
                    SelectorDestination.SetValue(sel, self);

                    bool fired = NavigationEvents.FireArrival(sel);

                    Log(fired
                        ? "planeta ao encontro -> chegada forçada"
                        : "planeta ao encontro -> destino na própria célula (chega no próximo tick)",
                        smi, dest, remaining);
                    return;
                }

                // Fallback caso o campo mude de nome numa atualização do jogo: acelera a
                // viagem para ~1 s pelo caminho normal, sem tocar em destino.
                if (grid.GetVisibleEntityOfLayerAtCell(dest, EntityLayer.Asteroid) != null)
                {
                    Arm(grid, smi, now, 1.0);
                    Log("planeta ao encontro -> chegada acelerada", smi, dest, remaining);
                    return;
                }
            }

            // ---- 2) Prazo vencido longe do planeta: Speed negativa, nunca alcança 600 ----
            if (remaining <= 0.0)
            {
                if (!CanRearm(smi)) return;
                Log("prazo vencido -> rearmando", smi, dest, remaining);
                Arm(grid, smi, now);
                return;
            }

            if (remaining <= 1.0) return;

            // Destino correto mas caminho vazio: nada faria ele andar.
            if (sel.GetDestination() == dest)
            {
                if (trav != null)
                {
                    List<AxialI> p = trav.CurrentPath;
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
        
        

        private static void Arm(ClusterGrid grid, ClusterMapMeteorShower.Instance smi,
                                double now, double seconds = RearmSeconds)
        {
            ClusterTraveler trav = smi.GetComponent<ClusterTraveler>();
            if (trav == null) return;
            ClusterPathTools.EnsureNotNull(trav);

            try
            {
                smi.Setup(smi.DestinationWorldID, (float)(now + seconds));
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[METEOR] rearme falhou world=" + smi.DestinationWorldID
                    + ": " + ex.Message);
                return;
            }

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

        private static void Log(string what, ClusterMapMeteorShower.Instance smi,
                                AxialI dest, double remaining)
        {
            if (!OrbitMotor.Diagnostics) return;
            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[METEOR] " + what
                + " world=" + smi.DestinationWorldID + " -> " + ClusterPathTools.Fmt(dest)
                + " (restam " + remaining.ToString("0") + "s)");
        }

                /// <summary>
        /// O planeta "encontrou" a chuva quando está na mesma célula, numa vizinha, ou
        /// em cima de qualquer célula do caminho que ainda falta percorrer.
        ///
        /// A terceira condição é a que faltava e é a mais visível no jogo: o planeta
        /// avançou para dentro da rota da chuva e nada aconteceu.
        /// </summary>
        private static bool IsMeeting(ClusterGrid grid, AxialI dest, AxialI self, ClusterTraveler trav)
        {
            if (AxialUtil.GetDistance(dest, self) <= 1) return true;

            if (trav == null) return false;
            List<AxialI> path = trav.CurrentPath;
            if (path == null || path.Count == 0) return false;

            for (int i = 0; i < path.Count; i++)
                if (path[i] == dest) return true;

            return false;
        }
    }
}