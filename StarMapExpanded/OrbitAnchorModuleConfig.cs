using TUNING;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Módulo de foguete 3x1 que ancora a órbita durante mineração/coleta.
    ///
    /// Flags copiadas de ArtifactCargoBayConfig, EXCETO ShowInBuildMenu:
    ///   ArtifactCargoBay usa ShowInBuildMenu = false porque é conteúdo legado.
    ///   Um módulo nosso precisa aparecer na lista, então o padrão (true) fica.
    ///   Se o módulo não aparecer no menu, este é o primeiro suspeito.
    ///
    /// ANIMAÇÃO: "artifact_transport_module_kanim" reaproveitada, mesmo footprint 3x1.
    /// </summary>
    public class OrbitAnchorModuleConfig : IBuildingConfig
    {
        public const string ID = "StarMapExpandedOrbitAnchor";

        public override string[] GetRequiredDlcIds() { return DlcManager.EXPANSION1; }

        public override BuildingDef CreateBuildingDef()
        {
            BuildingDef def = BuildingTemplates.CreateBuildingDef(
                id: ID,
                width: 3,
                height: 1,
                anim: "artifact_transport_module_kanim",
                hitpoints: 100,
                construction_time: 30f,
                construction_mass: TUNING.BUILDINGS.ROCKETRY_MASS_KG.HOLLOW_TIER1,
                construction_materials: MATERIALS.REFINED_METALS,
                melting_point: 9999f,
                build_location_rule: BuildLocationRule.Anywhere,
                decor: TUNING.BUILDINGS.DECOR.NONE,
                noise: NOISE_POLLUTION.NOISY.TIER2,
                0.2f);

            BuildingTemplates.CreateRocketBuildingDef(def);

            def.SceneLayer = Grid.SceneLayer.Building;
            def.Invincible = true;
            def.OverheatTemperature = 2273.15f;
            def.Floodable = false;
            def.AttachmentSlotTag = GameTags.Rocket;
            def.ObjectLayer = ObjectLayer.Building;
            def.RequiresPowerInput = false;
            def.attachablePosition = new CellOffset(0, 0);
            def.CanMove = true;
            def.Cancellable = false;

            return def;
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
        {
            BuildingConfigManager.Instance.IgnoreDefaultKComponent(
                typeof(RequiresFoundation), prefab_tag);

            go.AddOrGet<LoopingSounds>();

            go.AddOrGet<BuildingAttachPoint>().points = new BuildingAttachPoint.HardPoint[]
            {
                new BuildingAttachPoint.HardPoint(new CellOffset(0, 1), GameTags.Rocket, null)
            };
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
            BuildingTemplates.ExtendBuildingToRocketModuleCluster(
                go, null, ROCKETRY.BURDEN.MINOR_PLUS, 0f, 0f);

            // Único efeito do módulo. AddOrGet é idempotente, então declarar aqui basta.
            go.AddOrGet<OrbitAnchorModule>();
        }
    }
}