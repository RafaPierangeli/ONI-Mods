
namespace StarMapExpanded
{
    /// <summary>
    /// Textos do buraco de minhoca, seguindo a árvore do mod.
    /// Inglês na fonte; o .po traz o pt-BR.
    /// </summary>
    internal static class WormholeText
    {
        /// <summary>
        /// Nome de cada boca. Distinto por VARIANTE e por LADO, porque no toolbox do CGM
        /// as quatro aparecem como POIs separados e precisam de nomes distinguíveis.
        ///
        /// Variante 0 = par claro ("White"). Variante 1 = par escuro, sem a palavra
        /// "black" — usado apenas "1" e "2". Se preferir simetria sem cor, troque aqui por
        /// "Wormhole Deep 1/2"; o resto do código não depende do texto.
        /// </summary>
        internal static string Name(int variant, bool isSecond)
        {
            if (variant == 0) return isSecond ? MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.NAME_LIGHT2 : MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.NAME_LIGHT;
            return isSecond ? MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.NAME_DARK2 : MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.NAME_DARK;
        }

        /// <summary>Compatibilidade com chamadas que não conhecem o lado.</summary>
        internal static string Name(int variant) => Name(variant, false);
        // internal static string Name(int variant) =>
        //     variant == 0 ? MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.NAME_LIGHT : MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.NAME_DARK;

            internal static string Description(int variant, bool known, int hexes) =>
            string.Format((string)(known
                ? (variant == 0 ? MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.DESC_KNOWN_LIGHT : MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.DESC_KNOWN_DARK)
                : (variant == 0 ? MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.DESC_UNKNOWN_LIGHT : MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.DESC_UNKNOWN_DARK)), hexes);

        /// <summary>{0}: hexes até a boca gêmea.</summary>
        internal static string DescriptionUnknown(int variant, int rings) =>
            string.Format((string)(variant == 0 ? MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.DESC_UNKNOWN_LIGHT : MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.DESC_UNKNOWN_DARK),
                rings);

        internal static string DescriptionKnown(int variant, int distance) =>
            string.Format((string)(variant == 0 ? MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.DESC_KNOWN_LIGHT : MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.DESC_KNOWN_DARK),
                distance);

        internal static string Blocked => MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.NOTIFY_BLOCKED;

        /// <summary>{0}: nome do foguete.</summary>
        internal static string Arrived(string craft) =>
            string.Format(MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.NOTIFY_ARRIVED, craft);

            internal static string ButtonText => MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.BUTTON_SHOW_TWIN;
        internal static string ButtonTooltip => MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.BUTTON_SHOW_TWIN_TOOLTIP;
        internal static string ButtonLocked => MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.BUTTON_LOCKED_TOOLTIP;
    }
}