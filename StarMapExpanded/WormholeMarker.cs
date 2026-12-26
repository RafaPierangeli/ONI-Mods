using System;
using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Uma boca de buraco de minhoca no mapa estelar, criada a partir de um PREFAB.
    ///
    /// A IDENTIDADE VEM DA TAG DO PREFAB, não de campo serializado.
    ///
    /// Foi bug real: Variant/IsSecond eram auto-properties. O campo de apoio de uma
    /// auto-property é privado e sem [SerializeField], então o Unity NÃO o copia no
    /// Instantiate. Todo clone nascia com Variant=0/IsSecond=false — as duas bocas
    /// viravam "A da variante 0", o índice ficava com uma só entrada e Twin devolvia
    /// null. Resultado observado: botão morto, linha não desenhada, "parecem
    /// desvinculados".
    ///
    /// Ler a tag elimina a classe do problema: nenhum campo a copiar, e a identidade
    /// sobrevive a save/load por construção.
    /// </summary>
    internal sealed class WormholeMarker : ClusterGridEntity, ISidescreenButtonControl
    {
        internal const string Art = "gt_wormholes_kanim";
        internal const string FrameLight = "white_hole";
        internal const string FrameDark = "wormhole";

        internal int Variant;
        internal bool IsSecond;

        /// <summary>Par = variante. Mantido para não quebrar quem usa Pair.</summary>
        internal int Pair => Variant;

        private List<AnimConfig> anims;
        private static bool warned;

        internal void Configure(int variant, bool isSecond)
        {
            Variant = variant;
            IsSecond = isSecond;
            anims = null;
        }

        public override string Name => WormholeText.Name(Variant, IsSecond);

        /// <summary>Lê variante e lado da tag do prefab. Chamado antes do Register.</summary>
        private void InitFromTag()
        {
            try
            {
                KPrefabID id = GetComponent<KPrefabID>();
                if (id == null) return;

                string tag = id.PrefabTag.Name;
                int v = WormholePrefabs.VariantOf(tag);
                if (v < 0) return;

                Configure(v, WormholePrefabs.IsSecondOf(tag));
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] tag: " + e.Message);
            }
        }

        internal string Frame => Variant == 0 ? FrameLight : FrameDark;

        internal WormholeMarker TwinMark => Wormholes.TwinOf(this);

        internal AxialI Twin
        {
            get
            {
                WormholeMarker t = TwinMark;
                return t != null ? t.Location : Location;
            }
        }

        internal bool Known => WormholeData.Instance != null && WormholeData.Instance.Known(Variant);

        internal bool TwinRevealed
        {
            get
            {
                ClusterGrid grid = ClusterGrid.Instance;
                if (grid == null) return false;
                return grid.GetCellRevealLevel(Twin) == ClusterRevealLevel.Visible;
            }
        }

        // ------------------------------------------------------------------
        // ClusterGridEntity
        // ------------------------------------------------------------------

        //public override string Name => WormholeText.Name(Variant);

        public override EntityLayer Layer => EntityLayer.POI;

        public override List<AnimConfig> AnimConfigs
        {
            get
            {
                if (anims != null) return anims;

                KAnimFile file = Assets.GetAnim(Art);
                if (file == null)
                {
                    if (!warned)
                    {
                        warned = true;
                        Debug.LogError("[StarMapExpanded] [WORMHOLE] kanim não encontrado: " + Art);
                    }
                    anims = new List<AnimConfig>();
                    return anims;
                }

                anims = new List<AnimConfig>
                {
                    new AnimConfig
                    {
                        animFile = file,
                        initialAnim = Frame,
                        playMode = KAnim.PlayMode.Once
                    }
                };
                return anims;
            }
        }

        public override bool IsVisible => true;
        public override ClusterRevealLevel IsVisibleInFOW => ClusterRevealLevel.Peeked;
        public override bool ShowName() => true;

        public override Sprite GetUISprite()
        {
            KAnimFile file = Assets.GetAnim(Art);
            if (file != null)
            {
                Sprite sprite = Def.GetUISpriteFromMultiObjectAnim(file, Frame);
                if (sprite != null) return sprite;
            }
            return base.GetUISprite();
        }

        // ------------------------------------------------------------------
        // Ciclo de vida — ordem importa
        // ------------------------------------------------------------------

        protected override void OnSpawn()
        {
            InitFromTag();       // antes do Register: o índice usa Variant/IsSecond
            base.OnSpawn();      // ClusterGridEntity registra no grid (usa Location)
            Wormholes.Register(this);
            RefreshDescription();
        }

        protected override void OnCleanUp()
        {
            Wormholes.Unregister(this);
            base.OnCleanUp();
        }

        internal void RefreshDescription()
        {
            InfoDescription info = GetComponent<InfoDescription>();
            if (info == null) return;

            info.description = Known
                ? WormholeText.DescriptionKnown(Variant, AxialUtil.GetDistance(Location, Twin))
                : WormholeText.DescriptionUnknown(Variant, ClusterGrid.Instance != null
                    ? ClusterGrid.Instance.numRings : 0);
        }

        // ------------------------------------------------------------------
        // ISidescreenButtonControl
        // ------------------------------------------------------------------

        public string SidescreenTitle => Name;
        public string SidescreenButtonText => WormholeText.ButtonText;

        public string SidescreenButtonTooltip =>
            (Known && TwinRevealed) ? WormholeText.ButtonTooltip : WormholeText.ButtonLocked;

        public bool SidescreenEnabled() => Known && TwinRevealed;
        public bool SidescreenButtonInteractable() => Known && TwinRevealed;

        public void SetButtonTextOverride(ButtonMenuTextOverride textOverride) { }

        public int HorizontalGroupID() => -1;
        public int ButtonSideScreenSortOrder() => 20;

        public void OnSidescreenButtonPressed() => Wormholes.ShowTwin(this);
    }
}