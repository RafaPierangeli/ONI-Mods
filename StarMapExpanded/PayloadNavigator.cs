using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Alvos de pacote (RailGunPayload) e de lançador (RailGun) sob planetas em movimento.
    ///
    /// O PROBLEMA, em uma frase: o pacote guarda o destino como CÉLULA
    /// (BallisticClusterGridEntity.Configure -> SetDestination), e o lançador também. Quando
    /// o planeta anda, a célula fica vazia e:
    ///
    ///   ClusterDestinationSelector.GetDestinationWorld()
    ///       -> ClusterUtil.GetAsteroidWorldIdAtLocation(m_destination)  -> -1
    ///   ClusterTraveler.RemainingTravelDistance()
    ///       -> num * 600 - m_movePotential, com num = 0   -> NEGATIVO
    ///
    /// Era esse o "para de andar e dá tempo negativo". O número negativo é consequência:
    /// a causa é o alvo em célula.
    ///
    /// O POUSO já é imune: RailGunPayload.Launch grava
    ///     sm.destinationWorld = GetAsteroidWorldIdAtLocation(destination)
    /// e StartLand usa ClusterManager.GetWorld(worldId). Por isso o pacote sempre cai no
    /// planeta certo — o que quebra é só o VOO.
    ///
    /// A REGRA: manter o alvo numa célula que CONTÉM asteroide. Feito isso,
    /// GetDestinationWorldID() >= 0 e GetPath não falha por célula vazia — os dois
    /// sintomas caem juntos, independente de qual foi o gatilho.
    ///
    /// CONTRATO RESPEITADO: só escreve DESTINO. Nunca Location. Foguete, órbita e chuva
    /// estão congelados e não são tocados aqui.
    /// </summary>
    internal static class PayloadNavigator
    {
        private static float nextAudit = -1f;
        private static int lastFixed = -1;
        private static bool scoutDone;

        private static readonly List<ClusterGridEntity> buffer = new List<ClusterGridEntity>(8);

        public static void OnSaveLoaded()
        {
            nextAudit = -1f;
            lastFixed = -1;
            scoutDone = false;
        }

        /// <summary>
        /// Chamado pelo PlanetMover quando um planeta muda de célula.
        /// oldCenter = célula antiga (para onde os alvos ainda apontam)
        /// dest      = célula nova
        /// </summary>
        public static void OnPlanetMoved(ClusterGrid grid, AxialI oldCenter, AxialI dest, int worldId)
        {
            if (grid == null) return;

            RetargetPayloads(grid, worldId, dest);
            RetargetRailGuns(grid, oldCenter, dest);
        }

        /// <summary>
        /// Auditoria 1 Hz. Cobre os casos que não passam por OnPlanetMoved: save carregado
        /// com planeta já deslocado, ou alvo que ficou obsoleto por qualquer outro motivo.
        /// Roda antes do portão de EnablePlanetMotion, então um save com movimento
        /// desligado também é corrigido no load.
        /// </summary>
        public static void Audit(ClusterGrid grid, ClusterManager cm)
        {
            if (grid == null || cm == null) return;

            float now = Time.unscaledTime;
            if (nextAudit > 0f && now < nextAudit) return;
            nextAudit = now + 1f;

            int fixedCount = SweepPayloads(grid, cm);
            WarnOrphanRailGuns();

            if (OrbitMotor.Diagnostics && fixedCount != lastFixed)
            {
                lastFixed = fixedCount;
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[PACK] auditoria: " + fixedCount + " pacote(s) realinhado(s).");
            }
        }

        // ==================================================================
        private static int SweepPayloads(ClusterGrid grid, ClusterManager cm)
        {
            CollectPayloads(grid);

            int fixedCount = 0;

            for (int i = 0; i < buffer.Count; i++)
            {
                ClusterGridEntity e = buffer[i];
                if (e == null) continue;

                RailGunPayload.StatesInstance smi = e.GetSMI<RailGunPayload.StatesInstance>();
                if (smi == null) continue;
                if (!smi.IsTraveling()) continue;                 // só em voo

                int wid = smi.sm.destinationWorld.Get(smi);
                if (wid < 0) continue;

                ClusterDestinationSelector sel = e.GetComponent<ClusterDestinationSelector>();
                if (sel == null) continue;

                // Alvo já está numa célula deste mundo: nada a fazer.
                if (ClusterUtil.GetAsteroidWorldIdAtLocation(sel.GetDestination()) == wid) continue;

                WorldContainer w = cm.GetWorld(wid);
                if (w == null) continue;

                AsteroidGridEntity planet = w.GetComponent<AsteroidGridEntity>();
                if (planet == null) continue;
                if (!grid.IsValidCell(planet.Location)) continue;

                sel.SetDestination(planet.Location);
                ClusterPathTools.Recompute(e.GetComponent<ClusterTraveler>(), false);

                fixedCount++;

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[PACK] "
                        + e.Name + " realinhado para world=" + wid
                        + " em " + ClusterPathTools.Fmt(planet.Location));
                }
            }

            buffer.Clear();
            return fixedCount;
        }

        /// <summary>
        /// Caso ao vivo: alvo apontando para a célula que o planeta acabou de ocupar.
        ///
        /// O lançador NÃO guarda worldID — só a célula. Então esta é a única janela em que
        /// dá para saber o que ele mirava: comparando com a célula antiga do planeta que
        /// se moveu. (O caso de reload com planeta já deslocado fica para quando eu tiver
        /// RailGun.cs, para ver se ele expõe algum estado de mundo.)
        /// </summary>
        private static void RetargetRailGuns(ClusterGrid grid, AxialI oldCenter, AxialI dest)
        {
            // Components.BuildingCompletes é Components.Cmps<BuildingComplete>:
            // IEnumerable<BuildingComplete>, não List<>. Foreach é o padrão do jogo.
            // (.Items existe como campo, se preferir; evito para não depender do interno.)
            foreach (BuildingComplete bc in Components.BuildingCompletes)
            {
                if (bc == null) continue;

                RailGun gun = bc.GetComponent<RailGun>();
                if (gun == null) continue;

                ClusterDestinationSelector sel = bc.GetComponent<ClusterDestinationSelector>();
                if (sel == null) continue;

                if (sel.GetDestination() != oldCenter) continue;

                sel.SetDestination(dest);

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[PACK] lançador "
                        + ClusterPathTools.Fmt(oldCenter) + " -> " + ClusterPathTools.Fmt(dest)
                        + " acompanhou o planeta.");
                }
            }
        }

        private static void CollectPayloads(ClusterGrid grid)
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
                    if (e.Layer != EntityLayer.Payload) continue;
                    buffer.Add(e);
                }
            }

            if (OrbitMotor.Diagnostics && !scoutDone)
            {
                scoutDone = true;
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[PACK] scout: "
                    + buffer.Count + " entidade(s) na camada Payload.");
            }
        }

        /// <summary>
        /// Mesma varredura, filtrada por mundo. Usada no caminho do passo de planeta, onde
        /// já sabemos qual mundo andou e não vale recompilar caminho dos outros.
        /// </summary>
        private static void RetargetPayloads(ClusterGrid grid, int worldId, AxialI dest)
        {
            if (worldId < 0) return;

            CollectPayloads(grid);

            for (int i = 0; i < buffer.Count; i++)
            {
                ClusterGridEntity e = buffer[i];
                if (e == null) continue;

                RailGunPayload.StatesInstance smi = e.GetSMI<RailGunPayload.StatesInstance>();
                if (smi == null) continue;
                if (!smi.IsTraveling()) continue;

                if (smi.sm.destinationWorld.Get(smi) != worldId) continue;

                ClusterDestinationSelector sel = e.GetComponent<ClusterDestinationSelector>();
                if (sel == null) continue;
                if (sel.GetDestination() == dest) continue;

                sel.SetDestination(dest);
                ClusterPathTools.Recompute(e.GetComponent<ClusterTraveler>(), false);

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[PACK] "
                        + e.Name + " acompanhou o planeta -> " + ClusterPathTools.Fmt(dest));
                }
            }

            buffer.Clear();
        }

                /// <summary>
        /// Lançador com alvo órfão: a célula não tem mais mundo.
        /// Não há como recuperar o que ele mirava — o RailGun guarda só a célula, nenhum
        /// worldID. Avisa uma vez e deixa o jogador re-selecionar.
        /// </summary>
        private static readonly HashSet<int> orphanWarned = new HashSet<int>();

        private static void WarnOrphanRailGuns()
        {
            foreach (BuildingComplete bc in Components.BuildingCompletes)
            {
                if (bc == null) continue;
                if (bc.GetComponent<RailGun>() == null) continue;

                ClusterDestinationSelector sel = bc.GetComponent<ClusterDestinationSelector>();
                if (sel == null) continue;
                if (sel.GetDestinationWorld() >= 0) continue;
                if (!orphanWarned.Add(bc.gameObject.GetInstanceID())) continue;

                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[PACK] lançador sem destino válido em "
                    + ClusterPathTools.Fmt(sel.GetDestination())
                    + " — o planeta alvo se moveu; re-selecione o destino.");
            }
        }
    }
}