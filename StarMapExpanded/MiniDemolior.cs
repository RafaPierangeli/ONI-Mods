using System;
using System.Collections.Generic;
using KSerialization;
using UnityEngine;

namespace StarMapExpanded
{
    public sealed class MiniDemolior : KMonoBehaviour, ISim1000ms
    {

        private Notification notice;
        private static readonly List<MiniDemolior> All = new List<MiniDemolior>(8);

        [Serialize] public int MaxHealth;
        [Serialize] public int RadiusCells;
        [Serialize] private bool resolved;

        // ==================================================================
        // Registro
        // ==================================================================

        protected override void OnSpawn()
        {
            base.OnSpawn();
            if (!All.Contains(this)) All.Add(this);
        }

        protected override void OnCleanUp()
        {
            if (notice != null) { notice.Clear(); notice = null; }
            All.Remove(this);
            base.OnCleanUp();
        }

        internal static int CountActive()
        {
            for (int i = All.Count - 1; i >= 0; i--)
                if (All[i] == null) All.RemoveAt(i);

            return All.Count;
        }

        internal static int CountVanilla(ClusterGrid grid)
        {
            if (grid == null) return 0;

            int n = 0;

            foreach (KeyValuePair<AxialI, List<ClusterGridEntity>> kv in grid.cellContents)
            {
                List<ClusterGridEntity> list = kv.Value;
                if (list == null) continue;

                for (int i = 0; i < list.Count; i++)
                {
                    ClusterGridEntity e = list[i];
                    if (e == null) continue;
                    if (e.GetSMI<ClusterMapLargeImpactor.Instance>() == null) continue;
                    if (e.GetComponent<MiniDemolior>() != null) continue;
                    n++;
                }
            }

            return n;
        }

        // ==================================================================
        // Chegada
        // ==================================================================
        /// <summary>
        /// Chegada = estar NA CÉLULA DO PLANETA. Adjacência (o anel) NÃO conta.
        ///
        /// O vanilla não usa relógio para isso: a única saída de 'traveling' é
        ///     EventTransition(GameHashes.ClusterDestinationReached, this.arrived)
        /// e o destino do impactor é a própria célula do planetoide (Setup: SetDestination(location)).
        /// O anel é passagem; a célula do planeta é o destino.
        ///
        /// As três regras que você descreveu, todas consequência desta igualdade:
        ///   adjacente + planeta parado        -> não cai; segue e entra na célula do planeta
        ///   adjacente + planeta se afasta     -> não cai; o path cresce e ele ganha respiro
        ///   adjacente + planeta avança sobre  -> Location == planet.Location -> CAI
        /// </summary>
        public bool CanArrive()
        {
            ClusterMapLargeImpactor.Instance smi = gameObject.GetSMI<ClusterMapLargeImpactor.Instance>();
            if (smi == null || smi.World_Destination == null) return false;

            ClusterGridEntity planet = smi.World_Destination.GetComponent<ClusterGridEntity>();
            if (planet == null) return false;

            ClusterGridEntity self = GetComponent<ClusterGridEntity>();
            if (self == null) return false;

            return self.Location == planet.Location;
        }

        // ==================================================================
        // Lançamento
        // ==================================================================

        internal static bool TryLaunch(ModOptions cfg, out string detail,
                               out int targetWorldId, out GameObject launched)
        {
            detail = null;
            targetWorldId = -1;
            launched = null;

            if (!DlcManager.IsExpansion1Active() || ClusterGrid.Instance == null)
            { detail = "dlc/cluster indisponivel"; return false; }

            WorldContainer target = ClusterManager.Instance.GetStartWorld();
            if (target == null) { detail = "sem mundo alvo revelado"; return false; }

            int hp = 50 + UnityEngine.Random.Range(0, 10) * 50;

            float cycles = PickFlightCycles();

            GameObject prefab = Assets.GetPrefab(MiniDemoliorConfigBase.ID_PREFIX + hp);
            if (prefab == null)
            {
                // Diagnóstico: lista o que EXISTE, em vez de só dizer que falta.
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                for (int i = 0; i < 10; i++)
                {
                    int probe = 50 + i * 50;
                    bool ok = Assets.GetPrefab(MiniDemoliorConfigBase.ID_PREFIX + probe) != null;
                    sb.Append(probe).Append(ok ? "+ " : "- ");
                }

                detail = "prefab hp_" + hp + " ausente | existentes: " + sb.ToString().TrimEnd();
                return false;
            }

            AxialI edge = ClusterGrid.Instance.GetRandomCellAtEdgeOfUniverse();

            GameObject go = Util.KInstantiate(prefab, null, null);
            go.SetActive(false);

            try
            {
                go.GetComponent<ClusterMapMeteorShowerVisualizer>().SetInitialLocation(edge);

                float arrival = GameUtil.GetCurrentTimeInCycles() * 600f + cycles * 600f;

                ClusterMapLargeImpactor.Def def = go.AddOrGetDef<ClusterMapLargeImpactor.Def>();
                def.destinationWorldID = target.id;
                def.arrivalTime = arrival;

                MiniDemolior comp = go.GetComponent<MiniDemolior>();
                comp.MaxHealth = hp;
                comp.RadiusCells = cfg.MiniDemoliorImpactRadius;

                go.SetActive(true);
                comp.EnsureNotice(target.id);

                detail = "prefab=hp_" + hp + " world=" + target.id
                       + " edge=(" + edge.Q + "," + edge.R + ")"
                       + " voo=" + cycles.ToString("0") + "c"
                       + " raio=" + cfg.MiniDemoliorImpactRadius
                       + " ativos=" + CountActive();
                targetWorldId = target.id;
                launched = go;
                return true;
            }
            catch (Exception e)
            {
                Util.KDestroyGameObject(go);
                detail = "excecao: " + e.Message;
                return false;
            }
        }

        /// <summary>10 / 15 / 20 / 25 ciclos. Setup() deriva Speed de (path / tempo): prazo exato.</summary>
        private static float PickFlightCycles()
        {
            switch (UnityEngine.Random.Range(0, 4))
            {
                case 0: return 10f;
                case 1: return 15f;
                case 2: return 20f;
                default: return 25f;
            }
        }
        // ==================================================================
        // Ciclo de vida
        // ==================================================================

        public void Sim1000ms(float dt)
        {
            if (resolved) return;
            EnsureNotice();

            LargeImpactorStatus.Instance status = gameObject.GetSMI<LargeImpactorStatus.Instance>();
            if (status == null) return;

            if (status.Health <= 0)
            {
                resolved = true;
                SpawnReward();
                Util.KDestroyGameObject(gameObject);
                return;
            }

            ClusterMapLargeImpactor.Instance smi = gameObject.GetSMI<ClusterMapLargeImpactor.Instance>();
            if (smi == null || smi.World_Destination == null)
            {
                resolved = true;
                Util.KDestroyGameObject(gameObject);
                return;
            }

            if (CanArrive())
            {
                int centreCell;
                if (MiniDemoliorImpact.TryStart(smi.World_Destination.id, RadiusCells, out centreCell))
                {
                    resolved = true;
                    ModOptions cfg = ModSettings.Current;
                    if (cfg != null && cfg.NotifyMiniDemoliorImpact)
                    {
                        MiniDemoliorNotify.Impact(centreCell, RadiusCells);
                    }
                    Util.KDestroyGameObject(gameObject);

                }
                // Cratera ocupada: fica vivo e tenta de novo no segundo seguinte.
                // Sem isso, dois impactores chegando juntos fariam um deles sumir sem efeito.
            }
        }

        private void EnsureNotice(int fallbackWorldId = -1)
        {
            if (notice != null) return;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null || !cfg.NotifyMiniDemoliorSpawn) return;

            notice = MiniDemoliorNotify.Make(this, fallbackWorldId);
            if (notice != null) MiniDemoliorNotify.Add(notice);
        }


        /// <summary>
        /// Abatido: campo de mineração na célula onde morreu, com o DOBRO da capacidade
        /// configurada para a chuva de meteoro, sorteado entre os 3 prefabs DLC4.
        /// </summary>
        private void SpawnReward()
        {
            try
            {
                ClusterGrid grid = ClusterGrid.Instance;
                if (grid == null) return;

                ClusterGridEntity self = GetComponent<ClusterGridEntity>();
                if (self == null) return;

                AxialI cell = self.Location;
                if (!grid.IsValidCell(cell)) return;

                int worldId = ClusterUtil.GetAsteroidWorldIdAtLocation(cell);

                string[] pool =
                {
                    "HarvestableSpacePOI_DLC4PrehistoricMixingField",
                    "HarvestableSpacePOI_DLC4PrehistoricOreField",
                    "HarvestableSpacePOI_DLC4ImpactorDebrisField1",
                    "HarvestableSpacePOI_DLC4ImpactorDebrisField2",
                    "HarvestableSpacePOI_DLC4ImpactorDebrisField3"
                };
                string prefab = pool[UnityEngine.Random.Range(0, pool.Length)];

                ModOptions cfg = ModSettings.Current;
                float capKg = (cfg != null ? cfg.MeteorFieldCapacityTons : 8f) * 1000f * 2f;

                MeteorReward.SpawnAt(grid, cell, worldId, prefab, capKg, "mini-demolior");
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[MINI] falha ao gerar campo de recompensa: " + e.Message);
            }
        }
    }
}