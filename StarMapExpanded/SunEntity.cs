using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StarMapExpanded
{
    /// <summary>
    /// O sol no centro do mapa estelar.
    ///
    /// Camada POI por necessidade: uma entidade em EntityLayer.Asteroid sem WorldContainer
    /// derruba o mapa estelar em ClusterMapScreen.SetupVisGameObjects, que faz
    /// key.GetComponent<WorldContainer>().id sem null check para toda entidade daquela camada.
    ///
    /// O visual NAO vem de AnimConfigs (lista vazia): o sprite e desenhado como Image
    /// dentro do visualizer, lido de Assets.Sprites pelo id carregado em CustomImages.
    /// </summary>
    public sealed class SunEntity : ClusterGridEntity
    {
        public const string ID = "SME_SunPOI";

        /// <summary>Chave em Assets.Sprites, carregada por CustomImages.LoadImages().</summary>
        public const string ImageId = "sun_yellow";

        /// <summary>Largura em unidades do mapa. Vizinho de celula fica a ~1.73.</summary>
        private const float Diameter = 2.9f;

        internal static float VisualScale = 1f;

        private static readonly Color FlareTint = new Color(1f, 0.72f, 0.42f);

        private static readonly List<AnimConfig> NoAnims = new List<AnimConfig>();

        /// <summary>O sol esta no grid agora. Lido pelo pathfinding — precisa ser barato.</summary>
        public static bool Present { get; private set; }

        private Image picture;

        public override string Name => MODSTRINGS.UI.STARMAPEXPANDED.SUN.NAME;
        public override EntityLayer Layer => EntityLayer.POI;
        public override List<AnimConfig> AnimConfigs => NoAnims;
        public override bool IsVisible => true;

        /// <summary>Sempre visivel: o sol nao depende de telescopio.</summary>
        public override ClusterRevealLevel IsVisibleInFOW => ClusterRevealLevel.Visible;

        internal static Sprite SunSprite
        {
            get { return Assets.GetSprite(new HashedString(ImageId)); }
        }

        public override Sprite GetUISprite() => SunSprite;

        public static SunEntity Instance { get; private set; }


        // ------------------------------------------------------------------

        /// <summary>
        /// Desenha a imagem do sol. Necessario porque AnimConfigs e vazio: sem isto o
        /// visualizador existe mas fica sem nada visivel.
        ///
        /// O Image fica em vis.animContainer, que ja esta posicionado na celula pelo
        /// ClusterMapScreen — por isso localPosition zero e ancoras centrais.
        /// </summary>
        public override void OnClusterMapIconShown(ClusterRevealLevel levelUsed)
        {
            try
            {
                if (levelUsed != ClusterRevealLevel.Visible) return;
                if (ClusterMapScreen.Instance == null) return;

                Sprite sprite = SunSprite;
                if (sprite == null) return;

                ClusterMapVisualizer vis = ClusterMapScreen.Instance.GetEntityVisAnim(this);
                if (vis == null || vis.animContainer == null) return;

                if (picture == null)
                {
                    GameObject go = new GameObject("SMESunPicture", typeof(RectTransform), typeof(Image));
                    RectTransform rt = go.GetComponent<RectTransform>();
                    rt.SetParent(vis.animContainer, false);
                    rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.localPosition = Vector3.zero;

                    picture = go.GetComponent<Image>();
                    picture.raycastTarget = false;
                    picture.preserveAspect = true;
                }

                picture.sprite = sprite;

                // Escala junto com a resolucao do PNG: arquivo de 302px vira 2.9 unidades,
                // um de 604px tambem 2.9 (so tem mais detalhe).
                float basis = 604f;
                float d = Diameter * VisualScale * (sprite.rect.width / basis);
                picture.rectTransform.sizeDelta =
                    new Vector2(d, d * sprite.rect.height / sprite.rect.width);
                picture.color = VisualScale > 1f ? FlareTint : Color.white;
            }
            catch (Exception e)
            {
                Debug.LogError("[StarMapExpanded] [SUN] falha ao desenhar: " + e);
            }
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Instance = this;
            Present = true;
            RevealOwnCell();
        }

        protected override void OnCleanUp()
        {
            Present = false;
            base.OnCleanUp();
        }

        /// <summary>
        /// Revela a celula do sol.
        ///
        /// Nao e cosmetico: ClusterGrid.HasVisibleAsteroidAtCell exige
        /// GetFOWManager().IsLocationRevealed(cell). Sem isso o patch de bloqueio
        /// nao tem efeito e o foguete atravessa o sol.
        /// </summary>
        private void RevealOwnCell()
        {
            ClusterFogOfWarManager.Instance fow =
                SaveGame.Instance?.GetSMI<ClusterFogOfWarManager.Instance>();
            if (fow == null)
            {
                Debug.LogWarning("[StarMapExpanded] [SUN] FOW indisponivel neste spawn.");
                return;
            }
            fow.RevealLocation(Location, 1, 2);
            
        }

        /// <summary>Avermelha e cresce de leve durante a explosão. Reaproveita o Image.</summary>
        internal static void RefreshVisual()
        {
            SunEntity sun = Instance;
            if (sun == null || sun.picture == null) return;

            VisualScale = SunFlare.IsFlaring ? 1.22f : 1f;
            sun.picture.color = VisualScale > 1f ? FlareTint : Color.white;

            Sprite sprite = sun.picture.sprite;
            if (sprite == null || sprite.rect.width <= 0f) return;

            float d = Diameter * VisualScale * (sprite.rect.width / 604f);
            sun.picture.rectTransform.sizeDelta =
                new Vector2(d, d * sprite.rect.height / sprite.rect.width);

            // SunLabel.RefreshAll();
        }
    }
}