using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Uma boca como PREFAB, igual ao SunEntityConfig.
    ///
    /// Registro automático: Assets.CreatePrefabs() → LegacyModMain.Load() encontra todo
    /// IEntityConfig da assembly.
    ///
    /// Não chama Configure: a identidade vem da tag, lida no OnSpawn do marcador. Se
    /// Configure fosse chamado aqui, o clone nasceria com o valor do prefab e o Unity
    /// não copiaria (auto-property). Tag não tem esse problema.
    /// </summary>
    public abstract class WormholeMouthConfig : IEntityConfig, IHasDlcRestrictions
    {
        public string[] GetRequiredDlcIds() { return DlcManager.EXPANSION1; }
        public string[] GetForbiddenDlcIds() { return null; }

        protected abstract string Id { get; }

        public GameObject CreatePrefab()
        {
            GameObject go = EntityTemplates.CreateEntity(Id, Id, true);

            go.AddOrGet<SaveLoadRoot>();
            go.AddOrGet<KSelectable>();
            go.AddOrGet<InfoDescription>();
            go.AddOrGet<WormholeMarker>();
            return go;
        }

        public void OnPrefabInit(GameObject inst) { }
        public void OnSpawn(GameObject inst) { }
    }

    /// <summary>Par CLARO — o do vanilla. A é a entrada, B a saída.</summary>
    public sealed class WormholeA0Config : WormholeMouthConfig
    {
        public const string ID = "SME_WormholeA0";
        protected override string Id => ID;
    }

    public sealed class WormholeB0Config : WormholeMouthConfig
    {
        public const string ID = "SME_WormholeB0";
        protected override string Id => ID;
    }

    /// <summary>Par ESCURO — o segundo par, com a opção em 2.</summary>
    public sealed class WormholeA1Config : WormholeMouthConfig
    {
        public const string ID = "SME_WormholeA1";
        protected override string Id => ID;
    }

    public sealed class WormholeB1Config : WormholeMouthConfig
    {
        public const string ID = "SME_WormholeB1";
        protected override string Id => ID;
    }
}