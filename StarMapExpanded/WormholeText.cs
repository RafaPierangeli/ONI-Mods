
namespace StarMapExpanded
{
    /// <summary>
    /// Textos do buraco de minhoca, seguindo a árvore do mod.
    /// Inglês na fonte; o .po traz o pt-BR.
    /// </summary>
    internal static class WormholeText
    {
        internal static string Name(int variant) =>
            variant == 0 ? MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.NAME_LIGHT : MODSTRINGS.UI.STARMAPEXPANDED.WORMHOLE.NAME_DARK;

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