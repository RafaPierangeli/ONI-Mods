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

                AxialI d = sel.GetDestination();

                // (1) destino vivo: célula com mundo.
                if (ClusterUtil.GetAsteroidWorldIdAtLocation(d) >= 0) continue;

                // (2) destino vivo: POI no espaço vazio (campo, estação, relicário).
                if (grid.GetVisibleEntityOfLayerAtCell(d, EntityLayer.POI) != null) continue;

                // (3) PARQUEADO. Guarda obrigatória: um foguete em órbita tem
                // Location == Destination, e células do anel (padrão "anel") ESTÃO na rota.
                // Sem esta linha, todo foguete orbitando seria arrancado do anel.
                if (c.Location == d) continue;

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