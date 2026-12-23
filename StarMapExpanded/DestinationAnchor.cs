using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Repara destinos órfãos de foguetes cuja célula-alvo deixou de existir.
    ///
    /// O QUE ELE CONSERTA: RocketClusterDestinationSelector.Repeat (rota de ir-e-voltar do
    /// jogo) reescreve m_destination para m_prevDestination — uma AxialI crua, gravada antes
    /// de o planeta andar. Chegando lá, HasAsteroidDestination() devolve false,
    /// Clustercraft.OnClusterDestinationReached não chama Land(), e SetUpReturnTrip inverte
    /// para a célula anterior. O foguete oscila entre o campo e a célula morta até zerar o
    /// combustível.
    ///
    /// POR QUE 1 Hz E NÃO UM PATCH: o estado quebrado nasce DEPOIS do movimento do planeta
    /// (a reemissão acontece no fim da mineração), então RetargetWorldDestinations — que é
    /// event-driven — nunca o alcança. Uma varredura resolve o caso por definição.
    /// </summary>
    internal static class DestinationAnchor
    {
        private const float Interval = 1f;
        private static float next;

        internal static void Reset() { next = 0f; }

        internal static void Reconcile(ClusterGrid grid)
        {
            if (grid == null) return;

            float now = Time.unscaledTime;
            if (now < next) return;
            next = now + Interval;

            ClusterManager cm = ClusterManager.Instance;
            if (cm == null) return;

            foreach (Clustercraft c in Components.Clustercrafts)
            {
                if (c == null) continue;

                ClusterDestinationSelector sel = c.GetComponent<ClusterDestinationSelector>();
                if (sel == null) continue;

                // Perfurando/colhendo: o destino é o POI e está sob controle do módulo.
                if (OrbitMotor.IsBusy(grid, c)) continue;

                // ==========================================================
                // (0.a) SEM REPEAT NÃO HÁ O QUE REPARAR.
                //
                // A escrita crua de m_destination só existe em um lugar do jogo:
                // RocketClusterDestinationSelector.SetUpReturnTrip, que só roda com
                // Repeat ligado. Sem Repeat, todo destino chegou por SetDestination —
                // então nada aqui pode estar órfão.
                //
                // Isto reduz a superfície do oráculo: foguete normal nunca passa pelas
                // heurísticas de rota, nem o de órbita, nem o que o jogador mandou para
                // uma célula qualquer.
                // ==========================================================
                RocketClusterDestinationSelector rocket = sel as RocketClusterDestinationSelector;
                if (rocket == null || !rocket.Repeat) continue;

                AxialI d = sel.GetDestination();

                // ==========================================================
                // (0.b) INTENÇÃO EXPLÍCITA.
                //
                // Este destino veio de SetDestination (jogador ou correção nossa):
                // é uma escolha, não resíduo. WorldOfRouteCell responderia "é rota do
                // planeta" para qualquer célula da rota, e o passo (4) reescreveria para
                // o centro — cancelando a seleção e fazendo o foguete pousar.
                // ==========================================================
                if (DestinationIntent.IsIntent(sel, d)) continue;

                // (1) destino vivo: célula com mundo.
                if (ClusterUtil.GetAsteroidWorldIdAtLocation(d) >= 0) continue;

                // (2) destino vivo: POI no espaço vazio (campo, estação, relicário).
                if (grid.GetVisibleEntityOfLayerAtCell(d, EntityLayer.POI) != null) continue;

                // (3) PARQUEADO. Guarda obrigatória: um foguete em órbita tem
                // Location == Destination, e células do anel (padrão "anel") ESTÃO na rota.
                // Sem esta linha, todo foguete orbitando seria arrancado do anel.
                if (c.Location == d) continue;

                // ==========================================================
                // (3.5) POSIÇÃO DE ÓRBITA — e a peça que faltava.
                //
                // Célula vazia com asteroide ao lado NUNCA é destino morto: é onde o
                // foguete estaciona para girar em torno do planeta. O jogador que
                // clica aqui quer ÓRBITA, não pouso.
                //
                // Sem esta guarda, WorldOfRouteCell reconhece a célula como pertencente
                // à rota do planeta (as rotas andam de centro em centro adjacente, então
                // ~2 das 6 células do anel SÃO células de rota) e reescreve o destino
                // para p.Location — o centro — que é o pouso automático.
                //
                // A guarda (3) acima só cobre quem JÁ está parado. Quem está em voo para
                // o anel não é protegido por ela; é este teste que o salva.
                // ==========================================================
                if (grid.GetVisibleEntityOfLayerAtAdjacentCell(d, EntityLayer.Asteroid) != null)
                    continue;

                // (4) a célula morta pertence a algum planeta?
                int worldId = PlanetMover.WorldOfRouteCell(d, c.Location);
                if (worldId < 0) continue;

                WorldContainer w = cm.GetWorld(worldId);
                if (w == null) continue;

                AsteroidGridEntity p = w.GetComponent<AsteroidGridEntity>();
                if (p == null) continue;

                AxialI target = p.Location;
                if (target == AxialI.INVALID || target == d) continue;

                sel.SetDestination(target);
                ClusterPathTools.Recompute(c.GetComponent<ClusterTraveler>(), false);

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ANCHOR] "
                        + c.Name + " destino morto " + ClusterPathTools.Fmt(d)
                        + " -> world=" + worldId + " " + ClusterPathTools.Fmt(target));
                }
            }
        }
    }
}