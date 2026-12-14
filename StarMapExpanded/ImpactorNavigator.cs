using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace StarMapExpanded
{
    
    internal static class ImpactorNavigator
    {
        /// <summary>Piso de segurança do vanilla: nunca menos que isto por célula restante.</summary>
        private const float MinSecondsPerCell = 60f;

        private static readonly FieldInfo SpeedField =
            AccessTools.Field(typeof(ClusterMapLargeImpactor.Instance), "Speed");

        private static readonly List<ClusterGridEntity> buffer = new List<ClusterGridEntity>(4);

        public static bool Available { get { return SpeedField != null; } }

        // public static void OnPlanetMoved(ClusterGrid grid, AxialI oldCenter, AxialI newCenter, int worldId)
        // {
        //     if (grid == null || !Available) return;
        //     //if (ClusterManager.Instance == null) return;

        //     CollectImpactors(grid);

        //     for (int i = 0; i < buffer.Count; i++)
        //     {
        //         ClusterGridEntity e = buffer[i];
        //         if (e == null) continue;

        //         ClusterMapLargeImpactor.Instance smi = e.GetSMI<ClusterMapLargeImpactor.Instance>();
        //         if (smi == null || smi.sm == null) continue;

        //         if (smi.DestinationWorldID != worldId) continue;

        //         // Já impactou: não rearmar. Reconfigurar 'arrived' pode refazer o impacto.
        //         if (!smi.IsInsideState(smi.sm.traveling)) continue;

        //         ClusterDestinationSelector sel = e.GetComponent<ClusterDestinationSelector>();
        //         ClusterTraveler trav = e.GetComponent<ClusterTraveler>();
        //         if (sel == null || trav == null) continue;

        //         if (sel.GetDestination() == newCenter) continue;

        //         if (OrbitMotor.Diagnostics)
        //         {
        //             UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[IMPACT] "
        //                 + e.Name + " realinhado para " + Fmt(newCenter)
        //                 + " (antes " + Fmt(sel.GetDestination()) + ")");

        //         }

        //         sel.SetDestination(newCenter);

        //         // false = restaura o caminho anterior se o novo falhar. Sem isto, um
        //         // GetPath sem rota devolveria lista vazia e o demolidor "chegaria"
        //         // instantaneamente — a colisão prematura já vista.
        //         List<AxialI> path = ClusterPathTools.Recompute(trav, false);
        //         int count = (path != null) ? path.Count : 0;
        //         if (count == 0) continue;

        //         //RecomputeSpeed(smi, count);
        //     }

        //     buffer.Clear();
        // }


        public static void OnPlanetMoved(ClusterGrid grid, AxialI oldCenter, AxialI newCenter, int worldId)
        {
            if (grid == null || !Available) return;

            CollectImpactors(grid);

            for (int i = 0; i < buffer.Count; i++)
            {
                ClusterGridEntity e = buffer[i];
                if (e == null) continue;

                ClusterMapLargeImpactor.Instance smi = e.GetSMI<ClusterMapLargeImpactor.Instance>();
                if (smi == null || smi.sm == null) continue;

                if (smi.DestinationWorldID != worldId) continue;

                // Já impactou: não rearmar. Reconfigurar 'arrived' pode refazer o impacto.
                if (!smi.IsInsideState(smi.sm.traveling)) continue;

                ClusterDestinationSelector sel = e.GetComponent<ClusterDestinationSelector>();
                ClusterTraveler trav = e.GetComponent<ClusterTraveler>();
                if (sel == null || trav == null) continue;

                if (sel.GetDestination() == newCenter) continue;

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[IMPACT] "
                        + e.Name + " realinhado para " + Fmt(newCenter)
                        + " (antes " + Fmt(sel.GetDestination()) + ")");
                }

                sel.SetDestination(newCenter);

                // false = restaura o caminho anterior se o novo falhar.
                List<AxialI> path = ClusterPathTools.Recompute(trav, false);
                int count = (path != null) ? path.Count : 0;
                if (count == 0) continue;

                // ============ SEM RecomputeSpeed ============
                // O destino é re-apontado acima; ArrivalTime e Speed NÃO são tocados.
                // Recalculá-los inventava um prazo novo a cada passo do planeta
                // (count * 60 s) e renovava a contagem indefinidamente.
                // A chegada é posicional, igual ao vanilla: quem decide é o ClusterTraveler.
                EnsurePositiveSpeed(smi, count);
                // ============================================
            }

            buffer.Clear();
        }

        /// <summary>
        /// Garante Speed > 0 SEM tocar em ArrivalTime.
        ///
        /// É a única coisa que o piso de 60 s/célula realmente protegia. Se Setup rodou com o
        /// prazo já vencido, Speed fica negativa, m_movePotential acumula negativo e o traveler
        /// nunca chega (o "speed=-13.673341" que descartou 4 impactores após um load).
        ///
        /// Chamado só quando Speed está inválida: em voo normal não escreve nada.
        /// </summary>
        private static void EnsurePositiveSpeed(ClusterMapLargeImpactor.Instance smi, int count)
        {
            if (SpeedField == null || smi == null || count <= 0) return;

            float speed = smi.GetSpeed();
            if (!float.IsNaN(speed) && !float.IsInfinity(speed) && speed > 0f) return;

            double now = GameUtil.GetCurrentTimeInCycles() * 600.0;
            double num = (double)smi.ArrivalTime - now;

            // Prazo vencido: 1 célula por minuto. Chega, e nunca trava.
            if (num < 1.0) num = count * 60.0;

            SpeedField.SetValue(smi, (float)(count / num * 600.0));

            UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                + "[IMPACT] " +  " com speed invalida; reajustada.");
        }

        private static void CollectImpactors(ClusterGrid grid)
        {
            buffer.Clear();

            foreach (KeyValuePair<AxialI, List<ClusterGridEntity>> kv in grid.cellContents)
            {
                List<ClusterGridEntity> list = kv.Value;
                if (list == null) continue;

                for (int i = 0; i < list.Count; i++)
                {
                    ClusterGridEntity e = list[i];
                    if (e == null) continue;
                    if (e.GetSMI<ClusterMapLargeImpactor.Instance>() != null) buffer.Add(e);
                }
            }
        }

        /// <summary>Mesma fórmula do Setup, com piso de tempo para nunca gerar velocidade negativa.</summary>
        private static void RecomputeSpeed(ClusterMapLargeImpactor.Instance smi, int count)
        {
            MiniDemolior mini = smi.gameObject.GetComponent<MiniDemolior>();

            double now = GameUtil.GetCurrentTimeInCycles() * 600.0;
            double num = (double)smi.ArrivalTime - now;

            if (num < count * MinSecondsPerCell)
            {
                smi.ArrivalTime = (float)(now + count * MinSecondsPerCell);
                num = (double)smi.ArrivalTime - now;

                // O prazo do mini-demolidor vive nele (o Instance perde ArrivalTime no save).
                // Sem esta linha, CanArrive usaria o EarliestArrival antigo.
                //if (mini != null) mini.EarliestArrival = smi.ArrivalTime;
            }

            if (num <= 0.0) return;

            SpeedField.SetValue(smi, (float)(count / num * 600.0));
        }

        private static string Fmt(AxialI v)
        {
            return v == AxialI.INVALID ? "n/a" : "(" + v.R + "," + v.Q + ")";
        }

/// </summary>
        public static void DebugSetEta(double seconds)
        {
            ClusterGrid grid = ClusterGrid.Instance;
            GameClock clock = GameClock.Instance;
            if (grid == null || clock == null || !Available) return;


            if (seconds < 0.5) seconds = 0.5;

            CollectImpactors(grid);

            double now = clock.GetTime();
            int touched = 0;

            for (int i = 0; i < buffer.Count; i++)
            {
                ClusterGridEntity e = buffer[i];
                if (e == null) continue;

                ClusterMapLargeImpactor.Instance smi = e.GetSMI<ClusterMapLargeImpactor.Instance>();
                if (smi == null || smi.sm == null) continue;
                if (!smi.IsInsideState(smi.sm.traveling)) continue;

                ClusterTraveler trav = e.GetComponent<ClusterTraveler>();
                if (trav == null) continue;

                // Re-aponta para a célula ATUAL do planeta. Sem isso a ETA não significa nada:
                // o destino pode estar numa célula vazia e o caminho ter 0 nós.
                WorldContainer w = ClusterManager.Instance.GetWorld(smi.DestinationWorldID);










                AsteroidGridEntity planet = (w != null) ? w.GetComponent<AsteroidGridEntity>() : null;
                ClusterDestinationSelector sel = e.GetComponent<ClusterDestinationSelector>();

                if (planet != null && sel != null && sel.GetDestination() != planet.Location)
                {
                    sel.SetDestination(planet.Location);
                    ClusterPathTools.Recompute(trav, false);
                }

                List<AxialI> path = trav.CurrentPath;
                int count = (path != null) ? path.Count : 0;

                if (count == 0)
                {
                    UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                        + "[DEBUG] demolidor sem rota; ETA não aplicada.");
                    continue;
                }

                smi.ArrivalTime = (float)(now + seconds);


                // Mesma fórmula do Setup, sem piso: count nós em 'seconds' segundos.
                SpeedField.SetValue(smi, (float)(count / seconds * 600.0));






                touched++;

                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[DEBUG] demolidor "
                    + e.Name + " -> " + count + " célula(s) em " + seconds.ToString("0") + "s");

            }

            buffer.Clear();

            if (touched == 0 && OrbitMotor.Diagnostics)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[DEBUG] nenhum demolidor em voo para acelerar.");
            }
        }
    }
}