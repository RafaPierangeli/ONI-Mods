using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace StarMapExpanded
{
    internal static class OrbitMotor
    {
        public const bool Diagnostics = true;
        private const float DiagInterval = 10f;

        /// <summary>
        /// Variacoes internas de periodo, em segundos por volta (6 celulas).
        /// Escolhidas para que 3600/T seja inteiro na maioria.
        /// </summary>
        private static readonly float[] SpeedTable =
        {
            100f, 150f, 200f, 240f, 300f, 400f, 450f, 600f, 900f
        };

        private const float DefaultSecondsPerOrbit = 300f;
        private const float MinSecondsPerOrbit = 30f;
        private const float MaxSecondsPerOrbit = 3600f;

        /// <summary>Estado por planeta (chave = WorldContainer.id).</summary>
        private static readonly Dictionary<int, PlanetOrbit> Planets =
            new Dictionary<int, PlanetOrbit>();

        private static readonly ConditionalWeakTable<Clustercraft, OrbitState> States =
            new ConditionalWeakTable<Clustercraft, OrbitState>();

        private static readonly HashSet<string> LoggedPlanets = new HashSet<string>();

        // ==================================================================

        public static void Tick(Clustercraft craft, float dt)
        {
            if (craft.IsNullOrDestroyed()) return;

            ModSettings.MaybeReload();
            ModOptions cfg = ModSettings.Current;
            if (cfg != null && !cfg.EnableOrbit) return;

            if (craft.Status != Clustercraft.CraftStatus.InFlight) return;

            ClusterGrid grid = ClusterGrid.Instance;
            if (grid == null) return;
            GameClock clock = GameClock.Instance;
            if (clock == null) return;

            OrbitState st;
            if (!States.TryGetValue(craft, out st))
            {
                st = new OrbitState();
                States.Add(craft, st);
            }

            if (st.Selector.IsNullOrDestroyed())
            {
                st.Selector = craft.GetComponent<ClusterDestinationSelector>();
                if (st.Selector == null) return;
            }

                        // Portao 1: so orbita quando parado no destino.
            if (craft.Location != st.Selector.GetDestination())
            {
                // Limpa o vínculo: ao estacionar, ele se liga ao planeta que estiver ao lado,
                // não ao que o adotou antes de partir.
                st.WorldId = -1;
                Diag(st, craft, "em viagem / com ordem", dt);
                return;
            }

            // Portao 2: precisa de planeta numa vizinha.
            ClusterGridEntity planet = ResolvePlanet(grid, craft.Location, st.WorldId);
            if (planet == null)
            {
                Diag(st, craft, "sem planeta adjacente", dt);
                return;
            }

            WorldContainer world = planet.GetComponent<WorldContainer>();
            st.WorldId = world.id;
            if (world == null) return;

            ProcessPlanet(grid, clock, planet, world.id, st, dt);
        }

        // ==================================================================

        /// <summary>Uma chamada por segundo e por planeta; os demais foguetes do mesmo planeta sao deduplicados.</summary>
        private static void ProcessPlanet(ClusterGrid grid, GameClock clock, ClusterGridEntity planet,
                                          int worldId, OrbitState st, float dt)
        {
            PlanetOrbit po;
            if (!Planets.TryGetValue(worldId, out po))
            {
                po = new PlanetOrbit { WorldId = worldId };
                Planets.Add(worldId, po);
            }

            if (po.Center != planet.Location || po.ConfigVersion != ModSettings.Version)
                Configure(po, planet);

            double t = clock.GetTime();

            // Outro foguete ja processou este planeta neste mesmo segundo.
            if (t == po.LastTime) return;
            po.LastTime = t;

            double perCell = po.SecondsPerOrbit / 6.0;
            if (perCell <= 0.0001) return;

            int step = (int)Math.Floor(t / perCell);

            // Primeiro tick deste planeta: registra a fase sem mover ninguem.
            if (po.LastStep == int.MinValue)
            {
                po.LastStep = step;
                return;
            }

            if (step == po.LastStep)
            {
                Diag(st, po, "acumulando", dt);
                return;
            }
            po.LastStep = step;

            // ---- Passo de orbita: cada foguete avanca 1 celula, offset preservado ----
            foreach (Clustercraft c in Components.Clustercrafts)
            {
                if (c == null) continue;
                if (c.Status != Clustercraft.CraftStatus.InFlight) continue;

                ClusterDestinationSelector sel = c.GetComponent<ClusterDestinationSelector>();
                if (sel == null) continue;

                if (c.Location != sel.GetDestination()) continue;                 // viajando
                if (AxialUtil.GetDistance(c.Location, po.Center) != 1) continue;   // fora do anel

                int idx = po.Ring.IndexOf(c.Location);
                if (idx < 0) continue;

                int next = NextValid(grid, po, idx);
                if (next < 0) continue;   // bloqueado: fica parado e tenta no proximo passo

                AxialI target = po.Ring[next];

                c.Location = target;
                c.positionDirty = true;
                sel.SetDestination(target);
            }
        }

        // ==================================================================

        private static void Configure(PlanetOrbit po, ClusterGridEntity planet)
        {
            po.Center = planet.Location;
            if (po.Ring == null) po.Ring = new List<AxialI>(6);
            BuildRing(po.Center, po.Ring);

            float period;
            int direction;
            string key;
            ResolveParams(planet, out period, out direction, out key);

            po.SecondsPerOrbit = period;
            po.Direction = direction;
            po.ConfigVersion = ModSettings.Version;
            po.LastStep = int.MinValue;   // reancora a fase ao mudar de celula ou config

            if (Diagnostics && key != null)
            {
                string sig = key + "|" + period.ToString("0") + "|" + direction;
                if (LoggedPlanets.Add(sig))
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ORB] planeta '" + key
                        + "' periodo=" + period.ToString("0") + "s dir="
                        + (direction > 0 ? "horario" : "anti-horario")
                        + "  (" + (period / 6f).ToString("0.0") + "s/celula, "
                        + (3600f / period).ToString("0.#") + " celulas/ciclo)");
                }
            }
        }

        /// <summary>Proxima celula valida a partir de idx, andando no sentido do planeta.</summary>
        private static int NextValid(ClusterGrid grid, PlanetOrbit po, int idx)
        {
            int n = po.Ring.Count;
            int next = idx + po.Direction;
            if (next >= n) next -= n;
            if (next < 0) next += n;

            AxialI cell = po.Ring[next];
            if (!grid.IsValidCell(cell)) return -1;
            if (!grid.IsCellVisible(cell)) return -1;
            if (GetAsteroidAt(grid, cell) != null) return -1;

            return next;
        }

        /// <summary>
        /// Periodo e sentido do planeta.
        /// Precedencia: hash do worldName -> valor uniforme do config -> override pontual.
        /// </summary>
        private static void ResolveParams(ClusterGridEntity planet, out float period, out int direction, out string key)
        {
            period = DefaultSecondsPerOrbit;
            direction = 1;
            key = null;

            WorldContainer world = planet.GetComponent<WorldContainer>();
            if (world != null) key = NormalizeWorldName(world.worldName);

            if (key != null)
            {
                uint h = HashName(key);
                period = SpeedTable[(int)(h % (uint)SpeedTable.Length)];
                direction = ((h >> 20) & 1u) == 0u ? 1 : -1;
            }

            ModOptions cfg = ModSettings.Current;
            if (cfg != null)
            {
                if (cfg.UseUniformSpeed) period = cfg.UniformSecondsPerOrbit;
                if (cfg.UseUniformDirection)
                    direction = (cfg.UniformDirection == OrbitDirection.CounterClockwise) ? -1 : 1;

                PlanetOrbitOverride ov;
                if (key != null && cfg.PlanetOverrides != null
                    && cfg.PlanetOverrides.TryGetValue(key, out ov) && ov != null)
                {
                    if (ov.SecondsPerOrbit > 0f) period = ov.SecondsPerOrbit;
                    if (ov.Direction != 0) direction = ov.Direction > 0 ? 1 : -1;
                }
            }

            period = Mathf.Clamp(period, MinSecondsPerOrbit, MaxSecondsPerOrbit);
        }

        /// <summary>"expansion1::worlds/X" -> "X".</summary>
        internal static string NormalizeWorldName(string worldName)
        {
            if (string.IsNullOrEmpty(worldName)) return null;

            int slash = worldName.LastIndexOf('/');
            string s = (slash >= 0) ? worldName.Substring(slash + 1) : worldName;

            int colon = s.IndexOf("::", StringComparison.Ordinal);
            if (colon >= 0) s = s.Substring(colon + 2);

            return s.Length > 0 ? s : null;
        }

        internal static uint HashName(string s)
        {
            uint h = 2166136261u;
            for (int i = 0; i < s.Length; i++)
            {
                h ^= (uint)s[i];
                h *= 16777619u;
            }
            h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
            return h;
        }

                /// <summary>
        /// Planeta ao qual este foguete pertence.
        ///
        /// Se preferredWorldId >= 0, devolve APENAS esse planeta ou null. Nunca cai em
        /// "outro asteroide vizinho": era esse o fallback que sequestrava um foguete
        /// estacionado esperando pousar em B quando o planeta A (de onde ele tinha saído)
        /// encostava nele. ProcessPlanet então o girava no anel de A e reescrevia o destino
        /// dele para uma célula de A — a viagem para B era cancelada sem nenhum erro.
        ///
        /// Com preferredWorldId < 0 (consulta externa, TryGetOrbitInfo) o fallback vale.
        /// </summary>
        private static ClusterGridEntity ResolvePlanet(ClusterGrid grid, AxialI cell, int preferredWorldId)
        {
            ClusterGridEntity first = null;
            List<AxialI> dirs = AxialI.DIRECTIONS;

            for (int i = 0; i < dirs.Count; i++)
            {
                AxialI n = cell + dirs[i];
                if (!grid.IsValidCell(n)) continue;
                if (!grid.IsCellVisible(n)) continue;

                ClusterGridEntity e = GetAsteroidAt(grid, n);
                if (e == null) continue;

                if (preferredWorldId >= 0)
                {
                    WorldContainer w = e.GetComponent<WorldContainer>();
                    if (w != null && w.id == preferredWorldId) return e;
                    continue;                       // vinculado a outro: ignora
                }

                if (first == null) first = e;
            }

            return (preferredWorldId >= 0) ? null : first;
        }

        private static ClusterGridEntity GetAsteroidAt(ClusterGrid grid, AxialI cell)
        {
            if (!grid.IsValidCell(cell)) return null;
            List<ClusterGridEntity> list = grid.GetEntitiesOnCell(cell);
            for (int i = 0; i < list.Count; i++)
            {
                ClusterGridEntity e = list[i];
                if (e != null && e.Layer == EntityLayer.Asteroid) return e;
            }
            return null;
        }

        /// <summary>Anel de raio 1: center + cada direcao. Indice crescente = horario.</summary>
        private static void BuildRing(AxialI center, List<AxialI> ring)
        {
            ring.Clear();
            List<AxialI> dirs = AxialI.DIRECTIONS;
            for (int i = 0; i < dirs.Count; i++)
                ring.Add(center + dirs[i]);
        }

        // ==================================================================
        // API de consulta (hover / card)
        // ==================================================================

        public static void GetPlanetParams(ClusterGridEntity planet, out float period, out int direction)
        {
            period = DefaultSecondsPerOrbit;
            direction = 1;
            if (planet == null) return;

            WorldContainer world = planet.GetComponent<WorldContainer>();
            if (world == null) return;

            PlanetOrbit po;
            if (Planets.TryGetValue(world.id, out po)
                && po.Center == planet.Location
                && po.ConfigVersion == ModSettings.Version)
            {
                period = po.SecondsPerOrbit;
                direction = po.Direction;
                return;
            }

            string key;
            ResolveParams(planet, out period, out direction, out key);
        }

        /// <summary>Segundos ate a proxima rotacao do planeta. Derivado do relogio, sem acumulador.</summary>
        public static float SecondsToNextStep(ClusterGridEntity planet)
        {
            GameClock clock = GameClock.Instance;
            if (clock == null || planet == null) return 0f;

            float period;
            int direction;
            GetPlanetParams(planet, out period, out direction);

            double perCell = period / 6.0;
            if (perCell <= 0.0001) return 0f;

            double t = (double)clock.GetTime();
            double rem = perCell - (t % perCell);
            if (rem < 0.0) rem = 0.0;
            return (float)rem;
        }

        public static bool TryGetOrbitInfo(Clustercraft craft, out AxialI anchor, out float period,
                                           out int direction, out float secondsToNextStep,
                                           out ClusterGridEntity planet)
        {
            anchor = AxialI.INVALID;
            period = 0f;
            direction = 1;
            secondsToNextStep = 0f;
            planet = null;

            if (craft.IsNullOrDestroyed()) return false;
            if (craft.Status != Clustercraft.CraftStatus.InFlight) return false;

            ClusterGrid grid = ClusterGrid.Instance;
            if (grid == null) return false;

            ClusterDestinationSelector sel = craft.GetComponent<ClusterDestinationSelector>();
            if (sel == null) return false;
            if (craft.Location != sel.GetDestination()) return false;

            ClusterGridEntity adj = ResolvePlanet(grid, craft.Location, -1);
            if (adj == null) return false;

            anchor = adj.Location;
            planet = adj;
            GetPlanetParams(adj, out period, out direction);
            secondsToNextStep = SecondsToNextStep(adj);
            return true;
        }

        // ==================================================================

        private static void Diag(OrbitState st, Clustercraft craft, string verdict, float dt)
        {
            if (!Diagnostics) return;
            st.DiagTimer += dt;
            if (st.DiagTimer < DiagInterval) return;
            st.DiagTimer = 0f;
            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ORB] " + craft.Name
                + " loc=" + Fmt(craft.Location) + " -> " + verdict);
        }

        private static void Diag(OrbitState st, PlanetOrbit po, string verdict, float dt)
        {
            if (!Diagnostics) return;
            st.DiagTimer += dt;
            if (st.DiagTimer < DiagInterval) return;
            st.DiagTimer = 0f;
            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ORB] planeta " + po.WorldId
                + " centro=" + Fmt(po.Center) + " T=" + po.SecondsPerOrbit.ToString("0") + "s -> " + verdict);
        }

        private static string Fmt(AxialI v)
        {
            return v == AxialI.INVALID ? "n/a" : "(" + v.R + "," + v.Q + ")";
        }
    }
}