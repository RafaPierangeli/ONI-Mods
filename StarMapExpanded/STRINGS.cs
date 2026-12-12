using STRINGS;

namespace StarMapExpanded
{
    /// <summary>
    /// Chaves de tradução do mod.
    ///
    /// LocalisationUtil.Translate(typeof(MODSTRINGS), true) — chamado no patch de
    /// Localization.Initialize — registra cada LocString como
    /// STRINGS.<caminho das classes aninhadas>.<campo>, e a partir daí o texto vem do
    /// arquivo translations/pt.po.
    ///
    /// REGRA: aqui é o INGLÊS (idioma-fonte). Português vive SÓ no .po.
    /// Se uma chave não resolver, o LocString devolve o próprio texto em inglês —
    /// nunca fica vazio e nunca quebra.
    ///
    /// A hierarquia de classes espelha o caminho da chave:
    ///   UI.STARMAPEXPANDED.HOVER.ROUTE  ->  STRINGS.UI.STARMAPEXPANDED.HOVER.ROUTE
    /// </summary>
    public static class MODSTRINGS
    {
        public static class UI
        {
            public static class STARMAPEXPANDED
            {

                public static class NOTIFY
                {
                    // O .po já é gerado pelo PLib: compila, roda uma vez e traduz o msgstr.
                    public static LocString IDLE_TITLE =
                        "Awaiting orders: {0}";

                    public static LocString IDLE_FALLBACK =
                        "A rocket is awaiting orders in orbit.";

                    public static LocString IDLE_TOOLTIP = "<b>{0}</b> is parked in orbit with no destination set.{1} " + "Click to open the star map on the rocket.";
                    public static LocString IDLE_ORBITING =
                        " Currently orbiting {0}.";

                    // ---- Eventos do mapa estelar ----
                    public static LocString PLANET_MOVED_TITLE =
                        "Planet {0} just moved on the star map";
                    public static LocString PLANET_MOVED_TOOLTIP =
                        "<b>{0}</b> advanced one cell. Click to open the star map on the planet.";

                    public static LocString PLANET_ORBIT_TITLE =
                        "Planet {0}: orbit just rotated";
                    public static LocString PLANET_ORBIT_TOOLTIP =
                        "A rocket orbit around <b>{0}</b> advanced one cell. " +
                        "Click to open the star map on the planet.";
                                            // ---- Chuva de meteoros a caminho ----
                    public static LocString METEOR_TITLE =
                        "Meteor shower approaching {0}";
                    public static LocString METEOR_TOOLTIP =
                        "A meteor shower is heading for <b>{0}</b> and will arrive in " +
                        "{1} s. Click to open the star map on the planet.";

                        public static LocString METEOR_FALLBACK =
                        "A meteor shower is on its way to a planet.";

                                            public static LocString FIELD_TITLE =
                        "Mining field detected near {0}";

                    public static LocString FIELD_TOOLTIP =
                        "<b>{0}</b> was left behind by an intercepted meteor near <b>{1}</b>.\n" +
                        "Harvestable mass: {2} t.\n" +
                        "Click to open the star map on the field.";
                }

                public static class HOVER
                {
                    // ---- Rota: deslocamento do planeta no mapa estelar ----
                    public static LocString ROUTE =
                        "Route: {0}, next step in {1} s";
                    public static LocString ROUTE_BLOCKED =
                        "Route: {0}, next step in {1} s (blocked)";
                    public static LocString ROUTE_UNKNOWN =
                        "Route: unknown (planet not discovered)";

                    public static LocString PATTERN_CIRCLE = "Circle";
                    public static LocString PATTERN_BACK_AND_FORTH = "Back and forth";

                    // ---- Órbita: giro dos foguetes em volta do planeta ----
                    public static LocString ORBIT =
                        "Orbit: {0} s / orbit, {1}";
                    public static LocString DIR_CLOCKWISE = "clockwise";
                    public static LocString DIR_COUNTERCLOCKWISE = "counter-clockwise";

                    // ---- Próximo passo dos foguetes ----
                    public static LocString NEXT_STEP =
                        "Next step in {0} s";

                    public static LocString NEXT_STEP_DIR =
                    "Next step in {0} s / {1}";
                    public static LocString NEXT_STEP_ONE_ROCKET =
                        "Next step in {0} s ({1} rocket)";
                    public static LocString NEXT_STEP_MANY_ROCKETS =
                        "Next step in {0} s ({1} rockets)";

                    // ---- Hover num foguete ----
                    public static LocString IN_ORBIT_OF = "In orbit of {0}";
                }
            }
        }
    }
}