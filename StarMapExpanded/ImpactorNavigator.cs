using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// Navegação do demolidor (ClusterMapLargeImpactor) sob planetas em movimento.
    ///
    /// POR QUE NÃO REUSA MeteorNavigator:
    /// Setup() — o único caminho público de reconfiguração — faz
    ///     foreach (AxialI c in traveler.CurrentPath) smi.RevealLocation(c, 0, 0);
    /// Cada chamada revela a névoa do caminho inteiro. Reexecutar por passo de planeta
    /// revelaria o mapa estelar em poucas horas de jogo.
    ///
    /// O QUE FAZEMOS: repetimos só a parte útil, sem o reveal.
    ///     destinationSelector.SetDestination(novaCelula)
    ///     Recompute do caminho (nunca-nulo, restaura o anterior se falhar)
    ///     Speed = count / (ArrivalTime - agora) * 600
    ///
    /// POR QUE A COLISÃO IMEDIATA ACONTECE: a única transição é
    ///     traveling --ClusterDestinationReached--> arrived
    /// e o ClusterTraveler dispara esse evento quando Location == destino. Destino numa
    /// célula já ocupada, ou caminho vazio, = impacto no mesmo tick.
    ///
    /// POR QUE SPEED NEGATIVO TRAVA: num <= 0 gera velocidade negativa; m_movePotential
    /// acumula negativo e RemainingTravelDistance nunca zera.
    ///
    /// A varredura é por GetSMI<ClusterMapLargeImpactor.Instance>, não por camada: não
    /// depende de saber em qual EntityLayer o demolidor vive.
    /// </summary>
    internal static class ImpactorNavigator
    {
        /// <summary>Piso de segurança: nunca menos que isto por célula restante.</summary>
        private const float MinSecondsPerCell = 60f;

        private static readonly FieldInfo SpeedField =
            AccessTools.Field(typeof(ClusterMapLargeImpactor.Instance), "Speed");

        private static readonly List<ClusterGridEntity> buffer = new List<ClusterGridEntity>(4);

        public static bool Available { get { return SpeedField != null; } }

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

                if (sel.GetDestination() == newCenter) continue;   // já aponta para o certo

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[IMPACT] "
                        + e.Name + " realinhado para " + Fmt(newCenter)
                        + " (antes " + Fmt(sel.GetDestination()) + ")");
                }

                sel.SetDestination(newCenter);

                // false = restaura o caminho anterior se o novo falhar. Sem isto, um
                // GetPath sem rota devolveria lista vazia e o demolidor "chegaria"
                // instantaneamente — a colisão prematura que você viu.
                List<AxialI> path = ClusterPathTools.Recompute(trav, false);
                int count = (path != null) ? path.Count : 0;
                if (count == 0) continue;

                RecomputeSpeed(smi, count);
            }

            buffer.Clear();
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
            double now = GameUtil.GetCurrentTimeInCycles() * 600.0;
            double num = (double)smi.ArrivalTime - now;

            if (num < count * MinSecondsPerCell)
            {
                smi.ArrivalTime = (float)(now + count * MinSecondsPerCell);
                num = (double)smi.ArrivalTime - now;
            }

            if (num <= 0.0) return;

            SpeedField.SetValue(smi, (float)(count / num * 600.0));
        }

        private static string Fmt(AxialI v)
        {
            return v == AxialI.INVALID ? "n/a" : "(" + v.R + "," + v.Q + ")";
        }
    }
}