using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Id e sprite de cada boca num lugar só. O editor, o catálogo do CGM, a geração
    /// vanilla e a migração leem daqui — nenhum deles repete string de prefab.
    ///
    /// SPRITE POR PNG, IGUAL AO SOL: Assets.GetSprite sobre uma textura carregada em
    /// CustomImages.LoadImages(). O caminho por kanim (Def.GetUISpriteFromMultiObjectAnim)
    /// pode devolver null para um kanim custom, e o ToolkitItem do editor não checa null:
    ///   fgImage.sprite = data.Sprite;
    ///   fgImage.sprite.rect;            // ← NRE
    /// A exceção aborta o foreach de StarmapToolkit.Init e TODAS as entradas seguintes
    /// deixam de existir — foi o que o print 1 mostrou (nada de buraco, "Sun" por último).
    /// </summary>
    internal static class WormholePrefabs
    {
        /// <summary>Textura do par CLARO, carregada por CustomImages.</summary>
        internal const string SpriteLight = "worm_white_hole";

        /// <summary>Textura do par ESCURO.</summary>
        internal const string SpriteDark = "worm_black_hole";

        internal static string For(int variant, bool isSecond)
        {
            if (variant == 0) return isSecond ? WormholeB0Config.ID : WormholeA0Config.ID;
            return isSecond ? WormholeB1Config.ID : WormholeA1Config.ID;
        }

        internal static int VariantOf(string prefabId)
        {
            if (prefabId == WormholeA0Config.ID || prefabId == WormholeB0Config.ID) return 0;
            if (prefabId == WormholeA1Config.ID || prefabId == WormholeB1Config.ID) return 1;
            return -1;
        }

        internal static bool IsSecondOf(string prefabId)
        {
            return prefabId == WormholeB0Config.ID || prefabId == WormholeB1Config.ID;
        }

        internal static string SpriteId(int variant)
        {
            return variant == 0 ? SpriteLight : SpriteDark;
        }

        /// <summary>
        /// Sprite de UI da variante, para o toolbox do CGM. Nunca devolve null.
        ///
        /// A textura entra em Assets.Sprites por CustomImages.AddImages, exatamente como
        /// "sun_yellow". HashedString é o mesmo overload que o SunEntity.SunSprite usa.
        /// </summary>
        internal static Sprite UISprite(int variant)
        {
            string id = SpriteId(variant);

            Sprite sprite = Assets.GetSprite(new HashedString(id));
            if (sprite != null) return sprite;

            Debug.LogWarning("[StarMapExpanded] [WORMHOLE] sprite de UI ausente: '" + id
                + "' — confira CustomImages.AddImages(\"" + id + "\", \"space/" + id + ".png\")");

            // Fallback: uma entrada feia é melhor que uma lista truncada.
            return Assets.GetSprite("unknown_far");
        }
    }
}