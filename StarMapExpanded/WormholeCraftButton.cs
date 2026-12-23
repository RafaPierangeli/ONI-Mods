using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Botão "Enter the wormhole" no painel do foguete, no mapa estelar.
    ///
    /// Mora no GameObject do Clustercraft, e não no OrbitAnchorModule, porque o que
    /// o mapa estelar seleciona é a entidade Craft: é dela que a sidescreen do
    /// foguete monta os botões. O módulo continua sendo a autoridade — a permissão
    /// vem de Wormholes.CanEnter, que consulta OrbitAnchorModule.AnyOn.
    ///
    /// Não precisa assinar evento algum: o setter de ClusterGridEntity.Location
    /// chama SendClusterLocationChangedEvent, que chama DetailsScreen.Refresh quando
    /// o objeto está selecionado. O foguete só chega na boca movendo a Location, logo
    /// o botão habilita no instante da chegada.
    ///
    /// Enabled  = aparece (tem módulo e está no espaço)
    /// Interactable = clicável (também está parado numa boca)
    /// Essa separação é de propósito: mostra o recurso ao jogador antes de ele
    /// estar disponível, em vez de esconder e deixar a descoberta ao acaso.
    /// </summary>
    internal sealed class WormholeCraftButton : KMonoBehaviour, ISidescreenButtonControl
    {
        private Clustercraft craft;

        internal Clustercraft Craft
        {
            get
            {
                if (craft == null) craft = GetComponent<Clustercraft>();
                return craft;
            }
        }

        /// <summary>Pode haver travessia: espaço + módulo.</summary>
        private bool Applicable()
        {
            try
            {
                Clustercraft c = Craft;
                if (c == null) return false;
                if (c.Status != Clustercraft.CraftStatus.InFlight) return false;
                return OrbitAnchorModule.AnyOn(c);
            }
            catch { return false; }
        }

        public string SidescreenTitle => MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.NAME_LIGHT;

        public string SidescreenButtonText =>
            MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.ENTER;

        public string SidescreenButtonTooltip
        {
            get
            {
                Clustercraft c = Craft;
                return c != null && Wormholes.CanEnter(c, c.Location)
                    ? MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.ENTER_TOOLTIP
                    : MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.ENTER_LOCKED;
            }
        }

        /// <summary>O botão aparece quando o foguete tem o módulo e está no espaço.</summary>
        public bool SidescreenEnabled() => Applicable();

        /// <summary>E fica clicável só quando ele está parado numa boca.</summary>
        public bool SidescreenButtonInteractable()
        {
            Clustercraft c = Craft;
            return c != null && Wormholes.CanEnter(c, c.Location);
        }

        public void OnSidescreenButtonPressed()
        {
            Clustercraft c = Craft;
            if (c == null) return;
            if (!Wormholes.CanEnter(c, c.Location)) return;

            WormholeTeleport.Send(c, c.Location);
        }

        public void SetButtonTextOverride(ButtonMenuTextOverride textOverride) { }

        public int HorizontalGroupID() => -1;

        public int ButtonSideScreenSortOrder() => 25;
    }
}