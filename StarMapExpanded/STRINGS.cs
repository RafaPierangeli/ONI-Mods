using STRINGS;

namespace StarMapExpanded
{
    public static class MODSTRINGS
    {
        public static class UI
        {
            public static class STARMAPEXPANDED
            {
                public static class WORMHOLE
                {
                    public static LocString NAME_LIGHT = "Wormhole White";
                    public static LocString NAME_DARK = "Wormhole";

                    public static LocString NAME_LIGHT2 = "Wormhole White 2";
                    public static LocString NAME_DARK2 = "Wormhole 2";

                    /// <summary>{0}: alcance máximo do mapa.</summary>
                    public static LocString DESC_UNKNOWN_LIGHT =
                        "A tear in space. Where it leads is unknown.\n\n"
                        + "A rocket carrying an Orbit Anchor can enter and comes out at its twin, "
                        + "as far as {0} hexes away, without burning fuel.";

                    public static LocString DESC_UNKNOWN_DARK = DESC_UNKNOWN_LIGHT;

                    /// <summary>{0}: distância até a boca gêmea.</summary>
                    public static LocString DESC_KNOWN_LIGHT =
                        "A tear in space. It leads to its twin, {0} hexes away.\n\n"
                        + "Travel is free and instant; the twin works the same way back.";

                    public static LocString DESC_KNOWN_DARK = DESC_KNOWN_LIGHT;

                    public static LocString NOTIFY_BLOCKED = "The rocket cannot enter a wormhole";

                    /// <summary>{0}: o foguete.</summary>
                    public static LocString NOTIFY_ARRIVED = "{0} came out of a wormhole";

                    public static LocString BUTTON_SHOW_TWIN = "Show the other mouth";
                    public static LocString BUTTON_SHOW_TWIN_TOOLTIP =
                        "Selects the wormhole this one leads to.";

                    public static LocString BUTTON_LOCKED_TOOLTIP =
                        "Send a rocket through first.";

                    public static LocString ENTER = "Enter the wormhole";
                    public static LocString ENTER_TOOLTIP =
                        "Sends the rocket through to the other mouth. Instant, and it burns no fuel.";
                    public static LocString ENTER_LOCKED =
                        "Needs an Orbit Anchor on the rocket, and the rocket must be on a wormhole.";
                }
                public static class SUN
                {
                    // Inglês na fonte. O .po traz o pt-BR — mesma lógica do bloco NOTIFY.
                    public static LocString NAME = "Sun";
                    public static LocString DESCRIPTION = "A star at the centre of the starmap.";
                }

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
                        "A rocket orbit around <b>{0}</b> advanced one cell. Click to open the star map on the planet.";
                    // ---- Chuva de meteoros a caminho ----
                    public static LocString METEOR_TITLE =
                        "Meteor shower approaching {0}";
                    public static LocString METEOR_TOOLTIP =
                        "A meteor shower is heading for <b>{0}</b> and will arrive in <b>{1}</b>.\n Click to open the star map on the planet.";

                    public static LocString METEOR_FALLBACK =
                    "A meteor shower is on its way to a planet.";

                    public static LocString FIELD_TITLE = "Mining field detected near {0}";

                    public static LocString FIELD_TOOLTIP =
                        "<b>{0}</b> was left behind by an intercepted meteor.\n Harvestable mass: {1} t.\nClick to open the star map on the field.";

                    public static LocString FIELD_TITLE_NO_PLANET = "Mining field detected";


                    // ---- Mini-demolidor -------------------------------------------------
                    public static LocString MINIDEMOLIOR_SPAWN_TITLE = "Mini-Demolior inbound: {0}";

                    public static LocString MINIDEMOLIOR_SPAWN_TOOLTIP = "<b>A mini-demolior</b> is en route to <b>{0}</b>.\nImpact radius: <b>{1}</b> cells.\nArrival in: <b>{2}</b>.\nClick to track it on the starmap.";

                    public static LocString MINIDEMOLIOR_IMPACT_TITLE = "Impact on {0}";

                    public static LocString MINIDEMOLIOR_IMPACT_TOOLTIP = "<b>A mini-demolior struck {0}.</b>\nCrater of <b>{1}</b> cells.\nClick to go to the site.";

                    public static LocString MINIDEMOLIOR_IMPACT_TOOLTIP_PLAIN = "A mini-demolior struck the surface. Click to go to the crater.";

                    //----Rockets Idle --------

                    public static LocString ROCKET_IDLE_TITLE = "RocketAwaiting orders: {0}";
                    public static LocString ROCKET_IDLE_TOOLTIP = "<b>{0}</b> is parked in orbit with no destination set. Click to open the star map on the rocket.";
                    public static LocString ROCKET_IDLE_FALLBACK = "A rocket is awaiting orders in orbit.";

                    public static LocString FLARES_TITLE = "Solar flares";
                    public static LocString FLARES_TOOLTIP =
                        "Every few cycles the sun flares up and worlds closer to it get more sunlight for a short while.\n The light set in the cluster editor is the baseline; flares only multiply it and write nothing.";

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

        public static class MODOPTIONS
        {
            public static class ORBITA
            {
                public static LocString CATEGORY = "Rocket orbits";

                public static LocString ENABLE_ORBIT_TITLE = "Rocket orbit";
                public static LocString ENABLE_ORBIT_TOOLTIP =
                    "On: a rocket parked in a planet's ring rotates around it. \nOff: rockets stay where they are.";

                public static LocString UNIFORM_SPEED_TITLE = "Use the same speed for every planet";
                public static LocString UNIFORM_SPEED_TOOLTIP =
                    "On: every planet uses the speed below. Off: each planet gets its own speed, \nalways the same in any save.";

                public static LocString SECONDS_PER_ORBIT_TITLE = "Seconds per orbit";
                public static LocString SECONDS_PER_ORBIT_TOOLTIP =
                    "Time for a rocket to complete one full turn around the ring (6 cells). \nOnly used when 'Use the same speed for every planet' is on.";

                public static LocString UNIFORM_DIRECTION_TITLE = "Use the same direction for every planet";
                public static LocString UNIFORM_DIRECTION_TOOLTIP =
                    "On: every rocket rotates in the direction below. Off: each planet gets its \nown direction, always the same in any save.";

                public static LocString DIRECTION_TITLE = "Rotation direction";
                public static LocString DIRECTION_TOOLTIP =
                    "Only used when 'Use the same direction for every planet' is on.";

                public static LocString MINING_IGNORE_ORBIT_TITLE =
                    "A mining rocket does not follow the orbit";
                public static LocString MINING_IGNORE_ORBIT_TOOLTIP =
                    "On: a rocket sitting on top of a mining field is not dragged by planet \nmovement or ring rotation. Off: it follows the planet even while mining.";
            }

            public static class PLANETAS
            {
                public static LocString CATEGORY = "Planets";

                public static LocString ENABLE_MOTION_TITLE = "Planets in motion";
                public static LocString ENABLE_MOTION_TOOLTIP =
                    "On: planets drift slowly across the star map, carrying orbiting rockets \nwith them. Off: planets stay still.";

                public static LocString AUTO_INCLUDE_EXPANDED_RING_TITLE = "Auto-include expanded ring";
                public static LocString AUTO_INCLUDE_EXPANDED_RING_TOOLTIP =
                    "On: planets route includes the expanded ring.";

                public static LocString UNIFORM_SPEED_TITLE = "Same speed for every planet";
                public static LocString UNIFORM_SPEED_TOOLTIP =
                    "On: every planet uses 'Seconds per planet step'. Off: each planet gets its \nown timing, always the same in any save.";

                public static LocString STEP_SECONDS_TITLE = "Seconds per planet step";
                public static LocString STEP_SECONDS_TOOLTIP =
                    "Interval between each cell a planet moves. 1800 = 3 cycles. \nOnly used when 'Same speed for every planet' is on.";

                public static LocString UNIFORM_DIRECTION_TITLE = "All planets in the same direction";
                public static LocString UNIFORM_DIRECTION_TOOLTIP =
                    "On: every planet travels its route in the direction below, which reduces \nconflicts between neighbouring orbits. Off: each planet gets its own direction.";

                public static LocString DIRECTION_TITLE = "Planet direction";
                public static LocString DIRECTION_TOOLTIP =
                    "Only used when 'All planets in the same direction' is on.";
            }

            public static class DEBUG
            {
                public static LocString CATEGORY = "Debug - Only Testing and development";

                public static LocString IMPACTOR_ETA_TITLE = "Debug: impactor Mini Demolior/Demolior (s)";
                public static LocString IMPACTOR_ETA_TOOLTIP =
                    "Testing only. Any value above 0 applies this ETA to the impactor in flight \non the next second. Change the value to fire it again. 0 = off.";

                public static LocString REROLL_TITLE = "Reroll planet routes";
                public static LocString REROLL_TOOLTIP = "Deletes recorded routes and randomly generates new ones for all planets.\nThe starting position of each planet is PRESERVED: the new routes will always pass through it.\n\nUse this when changing the generation rules (for example, enabling the expanded ring) and you want existing planets to follow the new rules.\n\nDisable it afterward: this option only takes effect once per activation.";
                public static LocString RESTORE_TITLE = "Backup planet positions to birth";
                public static LocString RESTORE_TOOLTIP = "Backs up the current positions of all planets to their birth locations.\nUse to unlock a route or before uninstalling the mod.\nUncheck afterwards: the option applies only once activated.";
                public static LocString VERBOSE_LOGS_TITLE = "Verbose logging";
                public static LocString VERBOSE_LOGS_TOOLTIP = "Writes diagnostic messages to the Player.log. Leave this off unless you are \nreporting a bug — it is the first thing support will ask you to enable.";
            }

            public static class NOTIFICATIONS
            {
                public static LocString CATEGORY = "Notifications";

                public static LocString IDLE_ROCKETS_TITLE = "Notify idle rockets";
                public static LocString IDLE_ROCKETS_TOOLTIP =
                    "Shows an alert when a rocket is parked in orbit with no destination set. \nClicking the alert opens the star map on that rocket.";

                public static LocString IDLE_DELAY_TITLE = "Idle notification delay (s)";
                public static LocString IDLE_DELAY_TOOLTIP =
                    "How long a rocket must sit idle before the alert appears. \nAvoids alerts during short manoeuvres.";

                public static LocString PLANET_MOVED_TITLE = "Notify planet movement";
                public static LocString PLANET_MOVED_TOOLTIP =
                    "Shows an alert each time a planet advances one cell on the star map. \nClicking it opens the star map on that planet.";

                public static LocString ORBIT_ROTATED_TITLE = "Notify planet orbit rotation";
                public static LocString ORBIT_ROTATED_TOOLTIP =
                    "Shows an alert each time a rocket orbit around a planet advances one cell. \nClicking it opens the star map on that planet.";

                public static LocString COOLDOWN_TITLE = "Planet notification cooldown (s)";
                public static LocString COOLDOWN_TOOLTIP =
                    "Minimum seconds between two alerts of the same type for the same planet. \n0 = notify every event.";

                public static LocString METEOR_SHOWERS_TITLE = "Notify incoming meteor showers";
                public static LocString METEOR_SHOWERS_TOOLTIP =
                    "Shows an alert when a meteor shower is heading for a planet and is about \nto arrive. Clicking it opens the star map on that planet.";

                public static LocString METEOR_LEAD_TIME_TITLE = "Meteor alert lead time (s)";
                public static LocString METEOR_LEAD_TIME_TOOLTIP =
                    "How many seconds before impact the alert appears.";

                public static LocString NEW_FIELD_TITLE = "Notify new mining field";
                public static LocString NEW_FIELD_TOOLTIP =
                    "Shows an alert when an intercepted meteor leaves a mining field. \nClicking it opens the star map on that field.";

                public static LocString MINIDEMOLIOR_SPAWN_TITLE = "Notify Mini Demolior launch";
                public static LocString MINIDEMOLIOR_SPAWN_TOOLTIP =
                    "Shows an alert when a Mini Demolior is launched from the starting planet. \nClicking it opens the star map on that Mini Demolior.";
                public static LocString MINIDEMOLIOR_IMPACT_TITLE = "Notify Mini Demolior impact";
                public static LocString MINIDEMOLIOR_IMPACT_TOOLTIP =
                    "Shows an alert when a Mini Demolior impacts a planet. \nClicking it opens the star map on that crater.";
            }

            public static class POIS
            {
                public static LocString CATEGORY = "Mining fields";

                public static LocString FINITE_TITLE = "Finite mining fields";
                public static LocString FINITE_TOOLTIP =
                    "On: no mining field ever replenishes; capacity only goes down. \nOff: game default. Meteor fields are ALWAYS finite, with or without this option.";

                public static LocString REMOVE_EXHAUSTED_TITLE =
                    "Meteor fields vanish when exhausted";
                public static LocString REMOVE_EXHAUSTED_TOOLTIP =
                    "On: when a meteor field reaches zero it disappears from the map. \nOff: it stays in the cell, empty and minable. Natural map fields are \nNEVER removed.";

                public static LocString REMOVE_NATURAL_TITLE =
                "Natural fields vanish when empty";
                public static LocString REMOVE_NATURAL_TOOLTIP =
                    "On: a natural mining field also disappears when its mass runs out. " +
                    "Off: game default — it stays and refills over time. Warning: a removed " +
                    "field takes with it the artifact it could still provide, and the map " +
                    "stops renewing that resource.";

                public static LocString SPAWN_ON_KILL_TITLE = "Shot meteors leave a mining field";
                public static LocString SPAWN_ON_KILL_TOOLTIP =
                    "On: a meteor destroyed in space leaves minable debris in the cell where it \ndied. Off: nothing is generated.";

                public static LocString CHANCE_TITLE = "Field spawn chance (%)";
                public static LocString CHANCE_TOOLTIP =
                    "Chance that a shot meteor leaves a field. 100 = always, 0 = never. \nThe roll happens at the moment of the kill.";

                public static LocString CAPACITY_TITLE = "Field capacity (tons)";
                public static LocString CAPACITY_TOOLTIP =
                    "Total minable mass of the generated field. Natural game fields hold 30 to \n90 t; the default here is deliberately lower: it is a reward, not a jackpot. \nIt also clears the bonus resources the prefab would bring.";
            }

            public static class MINIDEMOLIDOR
            {
                public static LocString CATEGORY =
                    "Mini Demolior - Prehistoric Planet Pack DLC only";

                public static LocString ACTIVE_TITLE = "Mini Demolior";
                public static LocString ACTIVE_TOOLTIP =
                    "When enabled, Mini Demolior appear on the star map heading for the starting \nplanet. On impact they carve a crater of hot material and destroy whatever \n stood in that spot. Destroying one may leave a mining field behind.";

                public static LocString CHANCE_TITLE = "Chance per cycle (%)";
                public static LocString CHANCE_TOOLTIP =
                    "Chance of attempting a launch each cycle. 1 = roughly one every 100 cycles. \n 0 = off. The roll happens once per cycle, never per second.";

                public static LocString MAX_SIMULTANEOUS_TITLE = "Maximum simultaneous";
                public static LocString MAX_SIMULTANEOUS_TOOLTIP =
                    "How many Mini Demolior can be in flight at once. If a game Demolior is in \n flight, no new one is launched until it is resolved.";

                public static LocString GRACE_TITLE = "Initial grace period (cycles)";
                public static LocString GRACE_TOOLTIP =
                    "Cycles before the first Mini Demolior can appear. If the map has a game \n Demolior, the grace period only starts counting after it is defeated. \n 0 = can appear from the first cycle.";

                public static LocString RADIUS_TITLE = "Impact radius (cells)";
                public static LocString RADIUS_TOOLTIP =
                    "Crater radius. 5 = localised damage; 25 = devastates an entire region. " +
                    "The impact never reaches the planet's core.";

                public static LocString TEMP_MIN_TITLE = "Minimum crater temperature (C)";
                public static LocString TEMP_MIN_TOOLTIP =
                    "Lower bound for the temperature of the generated material. High values can \nturn into magma and get out of control. Each impact rolls a value between \n the minimum and the maximum.";

                public static LocString TEMP_MAX_TITLE = "Maximum crater temperature (C)";
                public static LocString TEMP_MAX_TOOLTIP =
                    "Upper bound for the temperature of the generated material.";
            }

            public static class TEMPORALTEAR
            {
                public static LocString CATEGORY = "Temporal Tear";

                public static LocString RESCUE_CREW_TITLE = "Rescue Duplicants from Temporal Tear";
                public static LocString RESCUE_CREW_TOOLTIP =
                    "On: a Temporal Tear does not kill the Duplicants. \n Off: game default, Duplicants are killed and the Rocket is destroyed.";
            }

            public static class STARMAP
            {
                public static LocString CATEGORY = "StarMap";

                public static LocString SUN_TITLE = "Generate a Sun in center of starmap";
                public static LocString SUN_TOOLTIP = "Place a solar star at the center of the star map and move the planets away from the center.\nThis only applies to new maps: existing saves will not change.\nRockets, meteors, and mini-demolishers do not pass through the sun.";

                public static LocString SKYREADINGS_TITLE = "Starmap sky readings";
                public static LocString SKYREADINGS_TOOLTIP =
                    "Shows each world's peak sunlight and cosmic radiation under its name on the starmap.";

                public static LocString FLARES_TITLE = "Solar flares";
                public static LocString FLARES_TOOLTIP =
                    "Every few cycles the sun flares up: worlds closer to it get more sunlight for a short while.\n" +
                    "The light you set in the cluster editor is the baseline; flares multiply on top of it and write nothing.\n" +
                    "Save-safe: turning it off or removing the mod leaves no trace.";

                    public static LocString WORMHOLES_TITLE = "Enable Worm Holes";
                    public static LocString WORMHOLES_TOOLTIP = "Enable Worm Holes";


                public static LocString WORMHOLE_PAIRS_TITLE = "Wormhole pairs";
                public static LocString WORMHOLE_PAIRS_TOOLTIP =
                    "How many wormhole pairs a new colony starts with. 1: one light pair. "
                    + "2: one light and one dark pair. Also seeds the Cluster Generation "
                    + "Manager starmap so you can move or delete them there.";
            }
        }
    }
}