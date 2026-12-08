using UnityEngine;
using TUNING;

namespace DoubleBed
{
    internal class DoubleBedUpperLocator : IEntityConfig
    {
        public static string ID = "DoubleBedUpperLocator";

        public GameObject CreatePrefab()
        {
            GameObject go = EntityTemplates.CreateEntity(DoubleBedUpperLocator.ID, "Double Bed Upper", true);
            go.AddTag(GameTags.NotConversationTopic);

            Building building = go.AddOrGet<Building>();
            building.Def = UpperBeds.Get("doublebed_kanim");

            KSelectable selectable = go.GetComponent<KSelectable>();
            selectable.IsSelectable = true;

            // Necessario para o jogo salvar e restaurar este objeto (o template de entidade nao inclui)
            go.AddOrGet<SaveLoadRoot>();
            go.GetComponent<KPrefabID>().UpdateSaveLoadTag();

            go.AddOrGet<Approachable>();

            Sleepable sleepable = go.AddOrGet<Sleepable>();
            sleepable.overrideAnims = new KAnimFile[]
            {
                Assets.GetAnim("anim_sleep_bed_kanim")
            };
            sleepable.workLayer = Grid.SceneLayer.BuildingFront;

            if (DlcManager.IsContentSubscribed("DLC3_ID"))
            {
                DefragmentationZone defragmentationZone = go.AddOrGet<DefragmentationZone>();
                defragmentationZone.overrideAnims = new KAnimFile[]
                {
                Assets.GetAnim("anim_bionic_kanim")
                };
                defragmentationZone.workLayer = Grid.SceneLayer.BuildingUse;
                
            }

            go.AddOrGet<Ownable>();
            go.AddOrGet<DoubleBedUpperMarker>();
            go.AddTag(GameTags.NotRoomAssignable);

            // Colisor para o clique
            KBoxCollider2D collider = go.AddOrGet<KBoxCollider2D>();
            collider.offset = new Vector2(0.5f, 1f);
            collider.size = new Vector2(2f, 2f);

            return go;
        }

        public void OnPrefabInit(GameObject inst)
        {
            // Definido antes do spawn, para o Assignable restaurar a atribuicao no load
            inst.GetComponent<Ownable>().slotID = Db.Get().AssignableSlots.Bed.Id;
        }

        public void OnSpawn(GameObject inst)
        {
        }
    }
}