using System.Collections.Generic;
using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace StarMapExpanded
{
        public enum OrbitDirection
        {
                Clockwise = 0,
                CounterClockwise = 1
        }

        [JsonObject]
        [ConfigFile("config.json", true)]
        public class ModOptions
        {
                // ---------------- Foguetes ----------------

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.ORBITA.ENABLE_ORBIT_TITLE",
                "MODSTRINGS.MODOPTIONS.ORBITA.ENABLE_ORBIT_TOOLTIP",
                "MODSTRINGS.MODOPTIONS.ORBITA.CATEGORY")]
                public bool EnableOrbit { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.ORBITA.UNIFORM_SPEED_TITLE",
                        "MODSTRINGS.MODOPTIONS.ORBITA.UNIFORM_SPEED_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.ORBITA.CATEGORY")]
                public bool UseUniformSpeed { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.ORBITA.SECONDS_PER_ORBIT_TITLE",
                        "MODSTRINGS.MODOPTIONS.ORBITA.SECONDS_PER_ORBIT_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.ORBITA.CATEGORY", Format = "F0")]
                [Limit(60, 1800, 1f)]
                public float UniformSecondsPerOrbit { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.ORBITA.UNIFORM_DIRECTION_TITLE",
                        "MODSTRINGS.MODOPTIONS.ORBITA.UNIFORM_DIRECTION_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.ORBITA.CATEGORY")]
                public bool UseUniformDirection { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.ORBITA.DIRECTION_TITLE",
                        "MODSTRINGS.MODOPTIONS.ORBITA.DIRECTION_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.ORBITA.CATEGORY")]
                public OrbitDirection UniformDirection { get; set; }

                // ---------------- Planetas ----------------
                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.PLANETAS.ENABLE_MOTION_TITLE",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.ENABLE_MOTION_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.CATEGORY")]
                public bool EnablePlanetMotion { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.PLANETAS.AUTO_INCLUDE_EXPANDED_RING_TITLE",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.AUTO_INCLUDE_EXPANDED_RING_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.CATEGORY")]
                public bool AutoIncludeExpandedRing { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.PLANETAS.UNIFORM_SPEED_TITLE",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.UNIFORM_SPEED_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.CATEGORY")]
                public bool PlanetUseUniformSpeed { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.PLANETAS.STEP_SECONDS_TITLE",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.STEP_SECONDS_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.CATEGORY", Format = "F0")]
                [Limit(10, 7200, 1f)]
                public int PlanetStepSeconds { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.PLANETAS.UNIFORM_DIRECTION_TITLE",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.UNIFORM_DIRECTION_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.CATEGORY")]
                public bool PlanetUseUniformDirection { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.PLANETAS.DIRECTION_TITLE",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.DIRECTION_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.PLANETAS.CATEGORY")]
                public OrbitDirection PlanetUniformDirection { get; set; }

                // ---------------- Debug ----------------
                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.DEBUG.IMPACTOR_ETA_TITLE",
                        "MODSTRINGS.MODOPTIONS.DEBUG.IMPACTOR_ETA_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.DEBUG.CATEGORY", Format = "F0")]
                [Limit(0, 6000, 1f)]
                public float DebugImpactorEta { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.DEBUG.RESTORE_TITLE",
                "MODSTRINGS.MODOPTIONS.DEBUG.RESTORE_TOOLTIP",
                "MODSTRINGS.MODOPTIONS.DEBUG.CATEGORY")]
                public bool DebugRestorePlanetsToBirth { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.DEBUG.VERBOSE_LOGS_TITLE",
                        "MODSTRINGS.MODOPTIONS.DEBUG.VERBOSE_LOGS_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.DEBUG.CATEGORY")]
                public bool VerboseLogs { get; set; }

                // ---------------- Notifications ----------------
                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.NOTIFICATIONS.IDLE_ROCKETS_TITLE",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.IDLE_ROCKETS_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.CATEGORY")]
                public bool NotifyIdleRockets { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.NOTIFICATIONS.IDLE_DELAY_TITLE",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.IDLE_DELAY_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.CATEGORY", Format = "F0")]
                [Limit(4f, 120f, 1f)]
                public float IdleNotifySeconds { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.NOTIFICATIONS.PLANET_MOVED_TITLE",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.PLANET_MOVED_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.CATEGORY")]
                public bool NotifyPlanetMoved { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.NOTIFICATIONS.ORBIT_ROTATED_TITLE",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.ORBIT_ROTATED_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.CATEGORY")]
                public bool NotifyOrbitRotated { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.NOTIFICATIONS.COOLDOWN_TITLE",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.COOLDOWN_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.CATEGORY", Format = "F0")]
                [Limit(0f, 300f, 1f)]
                public float PlanetNotifyCooldownSeconds { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.NOTIFICATIONS.METEOR_SHOWERS_TITLE",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.METEOR_SHOWERS_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.CATEGORY")]
                public bool NotifyMeteorShowers { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.NOTIFICATIONS.METEOR_LEAD_TIME_TITLE",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.METEOR_LEAD_TIME_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.CATEGORY", Format = "F0")]
                [Limit(10f, 6000f, 1f)]
                public float MeteorAlertSeconds { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.NOTIFICATIONS.NEW_FIELD_TITLE",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.NEW_FIELD_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.CATEGORY")]
                public bool NotifyNewMiningField { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.NOTIFICATIONS.MINIDEMOLIOR_SPAWN_TITLE",
                "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.MINIDEMOLIOR_SPAWN_TOOLTIP",
                "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.CATEGORY")]
                public bool NotifyMiniDemoliorSpawn { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.NOTIFICATIONS.MINIDEMOLIOR_IMPACT_TITLE",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.MINIDEMOLIOR_IMPACT_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.NOTIFICATIONS.CATEGORY")]
                public bool NotifyMiniDemoliorImpact { get; set; }

                // ---------------- Avancado (nao aparece no menu) ----------------
                /// <summary>
                /// Override por planeta, chaveado pelo nome curto do worldName
                /// (ex.: "VanillaSandstoneDefault"). Valores 0 ou -1 = automatico.
                /// </summary>
                [JsonProperty]
                public Dictionary<string, PlanetOrbitOverride> PlanetOverrides { get; set; }

                /// <summary>Override do MOVIMENTO do planeta. Pattern: 0 = vai e volta, 1 = anel.</summary>
                [JsonProperty]
                public Dictionary<string, PlanetMotionOverride> PlanetMotions { get; set; }

                // ---------------- POIs e mineração ----------------
                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.POIS.FINITE_TITLE",
                        "MODSTRINGS.MODOPTIONS.POIS.FINITE_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.POIS.CATEGORY")]
                public bool FinitePOIs { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.POIS.REMOVE_EXHAUSTED_TITLE",
                        "MODSTRINGS.MODOPTIONS.POIS.REMOVE_EXHAUSTED_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.POIS.CATEGORY")]
                public bool RemoveExhaustedFields { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.POIS.REMOVE_NATURAL_TITLE",
                        "MODSTRINGS.MODOPTIONS.POIS.REMOVE_NATURAL_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.POIS.CATEGORY")]
                public bool RemoveExhaustedNaturalFields { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.POIS.SPAWN_ON_KILL_TITLE",
                        "MODSTRINGS.MODOPTIONS.POIS.SPAWN_ON_KILL_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.POIS.CATEGORY")]
                public bool SpawnMiningFieldOnKill { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.POIS.CHANCE_TITLE",
                        "MODSTRINGS.MODOPTIONS.POIS.CHANCE_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.POIS.CATEGORY", Format = "F0")]
                [Limit(0f, 100f, 1f)]
                public float SpawnChancePercent { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.POIS.CAPACITY_TITLE",
                        "MODSTRINGS.MODOPTIONS.POIS.CAPACITY_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.POIS.CATEGORY", Format = "F0")]
                [Limit(0.5f, 50f, 1f)]
                public float MeteorFieldCapacityTons { get; set; }

                // ---------------- Orbita (cont.) ----------------
                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.ORBITA.MINING_IGNORE_ORBIT_TITLE",
                        "MODSTRINGS.MODOPTIONS.ORBITA.MINING_IGNORE_ORBIT_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.ORBITA.CATEGORY")]
                public bool IgnoreOrbitWhileMining { get; set; }

                // ---------------- Mini demolidor ----------------
                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.ACTIVE_TITLE",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.ACTIVE_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.CATEGORY")]
                public bool EnableMiniDemolior { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.CHANCE_TITLE",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.CHANCE_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.CATEGORY", Format = "F0")]
                [Limit(0f, 100f, 1f)]
                public float MiniDemoliorChancePercent { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.MAX_SIMULTANEOUS_TITLE",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.MAX_SIMULTANEOUS_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.CATEGORY")]
                [Limit(1, 5)]
                public int MiniDemoliorMaxSimultaneous { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.GRACE_TITLE",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.GRACE_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.CATEGORY")]
                [Limit(0, 100)]
                public int MiniDemoliorGraceCycles { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.RADIUS_TITLE",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.RADIUS_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.CATEGORY")]
                [Limit(5, 25)]
                public int MiniDemoliorImpactRadius { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.TEMP_MIN_TITLE",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.TEMP_MIN_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.CATEGORY", Format = "F2")]
                [Limit(-50f, 1000f)]
                public float MiniDemoliorImpactTempMinC { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.TEMP_MAX_TITLE",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.TEMP_MAX_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.MINIDEMOLIDOR.CATEGORY", Format = "F2")]
                [Limit(500f, 2500f)]
                public float MiniDemoliorImpactTempMaxC { get; set; }

                // ---------------- Mapa estelar (StarMap Expanded) ----------------
                [JsonProperty]
                [RestartRequired]
                [Option("MODSTRINGS.MODOPTIONS.STARMAP.SUN_TITLE",
                        "MODSTRINGS.MODOPTIONS.STARMAP.SUN_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.STARMAP.CATEGORY")]
                public bool EnableSun { get; set; }

                [JsonProperty]
                [RestartRequired]
                [Option("MODSTRINGS.MODOPTIONS.STARMAP.WORMHOLES_TITLE",
                        "MODSTRINGS.MODOPTIONS.STARMAP.WORMHOLES_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.STARMAP.CATEGORY")]
                public bool EnableWormholes { get; set; }

                [Option("MODSTRINGS.MODOPTIONS.STARMAP.SKYREADINGS_TITLE",
        "MODSTRINGS.MODOPTIONS.STARMAP.SKYREADINGS_TOOLTIP",
        "MODSTRINGS.MODOPTIONS.STARMAP.CATEGORY")]   // use a categoria que você já tem
                public bool ShowSkyReadings { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.STARMAP.FLARES_TITLE",
        "MODSTRINGS.MODOPTIONS.STARMAP.FLARES_TOOLTIP",
        "MODSTRINGS.MODOPTIONS.STARMAP.CATEGORY")]
                public bool EnableSolarFlares { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.STARMAP.WORMHOLE_PAIRS_TITLE",
                "MODSTRINGS.MODOPTIONS.STARMAP.WORMHOLE_PAIRS_TOOLTIP",
                "MODSTRINGS.MODOPTIONS.STARMAP.CATEGORY")]
                [Limit(1f, 2f, 1f)]
                public int WormholePairs { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.TEMPORALTEAR.RESCUE_CREW_TITLE",
                        "MODSTRINGS.MODOPTIONS.TEMPORALTEAR.RESCUE_CREW_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.STARMAP.CATEGORY")]
                public bool RescueTearCrew { get; set; }

                [JsonProperty]
                [Option("MODSTRINGS.MODOPTIONS.DEBUG.REROLL_TITLE",
                        "MODSTRINGS.MODOPTIONS.DEBUG.REROLL_TOOLTIP",
                        "MODSTRINGS.MODOPTIONS.DEBUG.CATEGORY")]
                public bool ForceRerollRoutes { get; set; }


                public ModOptions()
                {
                        EnableOrbit = true;
                        UseUniformSpeed = false;
                        UniformSecondsPerOrbit = 300f;
                        UseUniformDirection = false;
                        UniformDirection = OrbitDirection.Clockwise;

                        EnablePlanetMotion = true;
                        AutoIncludeExpandedRing = true;
                        PlanetUseUniformSpeed = false;
                        PlanetStepSeconds = 1800;
                        PlanetUseUniformDirection = false;
                        PlanetUniformDirection = OrbitDirection.Clockwise;

                        FinitePOIs = false;
                        RemoveExhaustedFields = true;
                        RemoveExhaustedNaturalFields = false;
                        SpawnMiningFieldOnKill = true;
                        SpawnChancePercent = 50f;
                        MeteorFieldCapacityTons = 8f;
                        NotifyNewMiningField = true;
                        IgnoreOrbitWhileMining = false;


                        EnableMiniDemolior = true;
                        MiniDemoliorChancePercent = 1f;
                        MiniDemoliorMaxSimultaneous = 2;
                        MiniDemoliorGraceCycles = 100;
                        MiniDemoliorImpactRadius = 10;
                        MiniDemoliorImpactTempMinC = 150f;
                        MiniDemoliorImpactTempMaxC = 2000f;

                        DebugImpactorEta = 0f;
                        DebugRestorePlanetsToBirth = false;
                        ForceRerollRoutes = false;
                        VerboseLogs = false;

                        NotifyIdleRockets = true;
                        IdleNotifySeconds = 10f;
                        NotifyPlanetMoved = true;
                        NotifyOrbitRotated = true;
                        PlanetNotifyCooldownSeconds = 0f;
                        NotifyMeteorShowers = true;
                        MeteorAlertSeconds = 1200f;
                        NotifyMiniDemoliorSpawn = true;
                        NotifyMiniDemoliorImpact = true;

                        EnableSun = false;
                        EnableWormholes = true;
                        ShowSkyReadings = true;
                        EnableSolarFlares = true;
                        WormholePairs = 1;
                        RescueTearCrew = true;

                        PlanetOverrides = new Dictionary<string, PlanetOrbitOverride>();
                        PlanetMotions = new Dictionary<string, PlanetMotionOverride>();


                }
        }

        [JsonObject]
        public class PlanetOrbitOverride
        {
                [JsonProperty] public float SecondsPerOrbit { get; set; }
                [JsonProperty] public int Direction { get; set; }
        }

        [JsonObject]
        public class PlanetMotionOverride
        {
                // Sentinela de "automatico": cada campo e opcional e independente.
                // Apagar a entrada do dicionario (ou zerar tudo) volta ao padrao.

                /// <summary>Segundos por passo. 0 = automatico.</summary>
                [JsonProperty] public float SecondsPerStep { get; set; }

                /// <summary>1 = horario, -1 = anti-horario, 0 = automatico.</summary>
                [JsonProperty] public int Direction { get; set; }

                /// <summary>0 = vai e volta, 1 = anel, -1 = automatico.</summary>
                [JsonProperty] public int Pattern { get; set; } = -1;

                /// <summary>0..5 forca o eixo/inicio. -1 = automatico.</summary>
                [JsonProperty] public int Axis { get; set; } = -1;

                /// <summary>0..1 forca a defasagem. -1 = automatico.</summary>
                [JsonProperty] public float Phase { get; set; } = -1f;
        }
}