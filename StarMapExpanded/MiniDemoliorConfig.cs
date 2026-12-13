using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Base dos 10 prefabs do mini-demolidor: 50, 100, ... 500 HP.
    ///
    /// UMA CLASSE POR VARIANTE, NÃO UMA INSTÂNCIA PARAMETRIZADA.
    /// O registro do jogo instancia IEntityConfig com construtor vazio. Uma classe única
    /// com Hp no construtor produziria UM prefab com Hp=0, não 10. Com uma classe concreta
    /// por faixa, cada uma declara o próprio HP — e o registro funciona tanto se o jogo
    /// varre os IEntityConfig automaticamente quanto se exige a lista explícita de tipos.
    ///
    /// Mesmo padrão do vanilla: CargoBayConfig / GasCargoBayConfig / LiquidCargoBayConfig.
    ///
    /// A classe base é abstract, então o jogo nunca tenta instanciá-la.
    /// </summary>
    public abstract class MiniDemoliorConfigBase : IEntityConfig, IHasDlcRestrictions
    {
        public const string ID_PREFIX = "StarMapExpanded_MiniDemolior_";

        protected abstract int Health { get; }

        public string Id { get { return ID_PREFIX + Health; } }

        public string[] GetRequiredDlcIds() { return new[] { "EXPANSION1_ID", "DLC4_ID" }; }
        public string[] GetForbiddenDlcIds() { return null; }
        public string[] GetDlcIds() { return GetRequiredDlcIds(); }
        public string[] GetAnyRequiredDlcIds() { return null; }

        public GameObject CreatePrefab()
        {
            GameObject go = EntityTemplates.CreateEntity(Id, "Mini Impactor", true);

            go.AddOrGet<SaveLoadRoot>();
            go.AddOrGet<StateMachineController>();
            go.AddOrGet<Notifier>();
            go.AddOrGet<InfoDescription>().description =
                "A small impactor falling toward a colony. Long-range missiles can destroy it.";

            // Mesmo EventID do vanilla: é o que faz o míssil reconhecer o alvo.
            LargeImpactorStatus.Def status = go.AddOrGetDef<LargeImpactorStatus.Def>();
            status.MAX_HEALTH = Health;
            status.EventID = "LargeImpactor";

            ClusterDestinationSelector sel = go.AddOrGet<ClusterDestinationSelector>();
            sel.assignable = false;
            sel.canNavigateFogOfWar = true;
            sel.requireAsteroidDestination = true;
            sel.requireLaunchPadOnAsteroidDestination = false;
            sel.dodgesHiddenAsteroids = true;

            ClusterMapMeteorShowerVisualizer vis = go.AddOrGet<ClusterMapMeteorShowerVisualizer>();
            vis.p_name = "Mini Impactor";
            vis.clusterAnimName = "shower_cluster_demolior_kanim";
            vis.revealed = true;
            vis.forceRevealed = true;
            vis.isWorldEntity = true;

            ClusterTraveler trav = go.AddOrGet<ClusterTraveler>();
            trav.revealsFogOfWarAsItTravels = true;
            trav.peekRadius = 0;
            trav.quickTravelToAsteroidIfInOrbit = false;

            ClusterMapLargeImpactor.Def ded = go.AddOrGetDef<ClusterMapLargeImpactor.Def>();
            ded.name = "Mini Impactor";
            ded.description = "Interceptable. Impact destroys terrain.";
            ded.eventID = "LargeImpactor";

            go.AddOrGet<MiniDemolior>();
            return go;
        }

        public void OnPrefabInit(GameObject inst) { }

        public void OnSpawn(GameObject inst)
        {
            KSelectable s = inst.GetComponent<KSelectable>();
            if (s != null)
                s.AddStatusItem(Db.Get().MiscStatusItems.ImpactorStatus,
                                inst.GetComponent<ClusterTraveler>());
        }
    }

    // ---- As 10 variantes ----

    public sealed class MiniDemoliorConfig50  : MiniDemoliorConfigBase { protected override int Health { get { return 50;  } } }
    public sealed class MiniDemoliorConfig100 : MiniDemoliorConfigBase { protected override int Health { get { return 100; } } }
    public sealed class MiniDemoliorConfig150 : MiniDemoliorConfigBase { protected override int Health { get { return 150; } } }
    public sealed class MiniDemoliorConfig200 : MiniDemoliorConfigBase { protected override int Health { get { return 200; } } }
    public sealed class MiniDemoliorConfig250 : MiniDemoliorConfigBase { protected override int Health { get { return 250; } } }
    public sealed class MiniDemoliorConfig300 : MiniDemoliorConfigBase { protected override int Health { get { return 300; } } }
    public sealed class MiniDemoliorConfig350 : MiniDemoliorConfigBase { protected override int Health { get { return 350; } } }
    public sealed class MiniDemoliorConfig400 : MiniDemoliorConfigBase { protected override int Health { get { return 400; } } }
    public sealed class MiniDemoliorConfig450 : MiniDemoliorConfigBase { protected override int Health { get { return 450; } } }
    public sealed class MiniDemoliorConfig500 : MiniDemoliorConfigBase { protected override int Health { get { return 500; } } }
}