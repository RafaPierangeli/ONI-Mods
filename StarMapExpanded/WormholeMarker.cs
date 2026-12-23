using System;
using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Uma boca de buraco de minhoca no mapa estelar.
    ///
    /// Arte por KANIM, igual ao Gravitas: um arquivo com os dois quadros, e o
    /// marcador escolhe qual tocar. Não há PNG fatiado nem Image montada à mão.
    ///
    /// ⚠ Se o seu kanim tiver outro nome de arquivo ou outros nomes de quadro,
    /// mude SÓ as três constantes abaixo.
    /// </summary>
    internal sealed class WormholeMarker : ClusterGridEntity, ISidescreenButtonControl
    {
        /// <summary>Nome do arquivo .kanim (sem extensão).</summary>
        internal const string Art = "gt_wormholes_kanim";

        /// <summary>Quadro do par CLARO (variante 0 — vanilla).</summary>
        internal const string FrameLight = "white_hole";

        /// <summary>Quadro do par ESCURO (variante 1 — só no CGM).</summary>
        internal const string FrameDark = "wormhole";

        internal int Pair;
        internal bool IsB;
        internal int Variant;

        private List<AnimConfig> anims;
        private static bool warned;

        internal void Init(int pair, bool isB, int variant, AxialI hex)
        {
            Pair = pair;
            IsB = isB;
            Variant = variant;
            m_location = hex;
        }

        /// <summary>Quadro a tocar conforme a variante.</summary>
        internal string Frame => Variant == 0 ? FrameLight : FrameDark;

        private WormholeData Data => WormholeData.Instance;

        internal AxialI Twin =>
            Data != null && Pair >= 0 && Pair < Data.Count ? Data.Twin(Pair, Location) : Location;

        internal bool Known =>
            Data != null && Pair >= 0 && Pair < Data.Count && Data.known[Pair];

        /// <summary>A gêmea está fora do fog of war? (D14)</summary>
        internal bool TwinRevealed
        {
            get
            {
                if (ClusterGrid.Instance == null) return false;
                return ClusterGrid.Instance.GetCellRevealLevel(Twin) == ClusterRevealLevel.Visible;
            }
        }

        // ------------------------------------------------------------------
        // ClusterGridEntity
        // ------------------------------------------------------------------

        public override string Name => WormholeText.Name(Variant);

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
                        Debug.LogError("[StarMapExpanded] [WORMHOLE] kanim não encontrado: " + Art
                            + " — confira o arquivo em anim\\ e o nome em WormholeMarker.Art");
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