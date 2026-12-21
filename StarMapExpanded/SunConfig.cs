using System;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Config do sol. Registrado PELO JOGO — sem Harmony, sem AddPrefab manual.
    ///
    /// Assets.CreatePrefabs() chama LegacyModMain.Load(), que encontra todo IEntityConfig
    /// da assembly e registra o resultado de CreatePrefab(). Mesmo caminho de
    /// TemporalTearConfig e HarvestablePOIConfig.
    ///
    /// POR QUE ISSO RESOLVE OS DOIS CRASHES: EntityTemplates.CreateEntity já chama
    /// Object.DontDestroyOnLoad no prefab. Um "new GameObject()" criado por nós vivia no
    /// cenário ativo, era destruído na troca de cena e deixava referência morta em
    /// Assets.Prefabs — derrubando qualquer varredura de prefabs (CGM InitPOIs,
    /// DietManager.CollectSaveDiets) com Component.ThrowDestroyed.
    /// </summary>
    public class SunEntityConfig : IEntityConfig, IHasDlcRestrictions
    {
        public const string ID = SunEntity.ID;

        /// <summary>Sem Spaced Out não existe mapa estelar; o prefab nem é criado.</summary>
        public string[] GetRequiredDlcIds() { return DlcManager.EXPANSION1; }

        public string[] GetForbiddenDlcIds() { return null; }

        public GameObject CreatePrefab()
        {
            // is_selectable = true: o template selectable já traz KSelectable, e é o mesmo
            // caminho de TemporalTearConfig. Desligamos a seleção logo abaixo em vez de
            // usar o template unselectable — assim nenhum código que assuma
            // GetComponent<KSelectable>() != null quebra.
            GameObject go = EntityTemplates.CreateEntity(ID, ID, true);

            // Obrigatório: CreateEntity não adiciona. É o que torna o sol uma entidade
            // serializada, igual aos POIs vanilla.
            go.AddOrGet<SaveLoadRoot>();

            KSelectable selectable = go.AddOrGet<KSelectable>();
            if (selectable != null) selectable.IsSelectable = false;

            go.AddOrGet<SunEntity>();
            return go;
        }

        public void OnPrefabInit(GameObject inst) { }

        public void OnSpawn(GameObject inst) { }
    }
}