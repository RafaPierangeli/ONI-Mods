using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace StarMapExpanded
{
    internal static class OrbitMotor
    {

        /// <summary>
        /// A opção do menu, exatamente como o Tick a lê.
        ///
        /// As funções de CONSULTA não tinham este portão, então cards e tooltips
        /// continuavam contando tempo de órbita com a órbita desligada: o Tick não gira
        /// nada, mas a UI prometia um passo que nunca chega.
        /// </summary>
        private static bool OrbitOn
        {
            get
            {
                ModOptions cfg = ModSettings.Current;
                return cfg == null || cfg.EnableOrbit;
            }
        }

        public static bool Diagnostics
        {
            get
            {
                ModOptions cfg = ModSettings.Current;
                return cfg != null && cfg.VerboseLogs;
            }
        }
        private const float DiagInterval = 10f;

        /// <summary>Variações internas de período, em segundos por volta (6 células).</summary>
        private static readonly float[] SpeedTable =
        {
            150f, 240f, 300f, 360f, 450f, 600f, 750f,900f
        };

        private const float DefaultSecondsPerOrbit = 300f;
        private const float MinSecondsPerOrbit = 30f;
        private const float MaxSecondsPerOrbit = 3600f;

        private static readonly Dictionary<int, PlanetOrbit> Planets =
            new Dictionary<int, PlanetOrbit>();
        private static readonly ConditionalWeakTable<Clustercraft, OrbitState> States =
            new ConditionalWeakTable<Clustercraft, OrbitState>();
        private static readonly HashSet<string> LoggedPlanets = new HashSet<string>();

        // ==================================================================

        public static void OnSaveLoaded()
        {
            Planets.Clear();
            LoggedPlanets.Clear();
        }

        /// <summary>
        /// Foguete ocupado = não orbita e não é arrastado.
        ///
        /// Duas condições, ambas verificadas no próprio foguete (nenhuma heurística de célula):
        ///
        ///   1) Acoplado a POI — estação, campo de mineração, relicário. Ocupa a camada POI.
        ///   2) Tags que o JOGO mantém enquanto o estado durar:
        ///        GameTags.RocketDrilling            — ResourceHarvestModule, no Enter/Exit de
        ///                                             not_grounded.drilling.
        ///        GameTags.RocketCollectingResources — RocketModuleHexCellCollector, no
        ///                                             Toggle("ToggleCollectingTag", ...) de
        ///                                             space.collecting.
        ///
        /// O ponto decisivo é que as duas tags são removidas SOZINHAS quando o estado acaba.
        /// Era o que faltava: a versão por "existe algo na célula" travava para sempre, porque
        /// RocketModuleHexCellCollector.RefreshHexCellInventoryChangeCallbacks cria
        /// StarmapHexCellInventory em cada célula visitada e nunca o destrói.
        /// </summary>
        internal static bool IsBusy(ClusterGrid grid, Clustercraft c)
        {
            string ignored;
            return IsBusy(grid, c, out ignored);
        }


        internal static bool IsBusy(ClusterGrid grid, Clustercraft c, out string reason)
        {
            reason = null;

            if (grid == null || c.IsNullOrDestroyed()) return false;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null) return false;

            // ---- Quem está pedindo o bloqueio? ----
            //   config ligada  -> vale para todos os foguetes
            //   config desligada -> só vale para quem tem o módulo de ancoragem
            bool byConfig = cfg.IgnoreOrbitWhileMining;
            bool byModule = OrbitAnchorModule.AnyOn(c);

            if (!byConfig && !byModule) return false;

            string via = byConfig ? "config" : "modulo";

            // // ---- 1) Acoplado a algo do mapa ----
            // if (grid.GetVisibleEntityOfLayerAtCell(c.Location, EntityLayer.POI) != null)
            // {
            //     reason = "acoplado a POI (" + via + ")";
            //     return true;
            // }

            // ---- 1) Acoplado a uma estação espacial do SGT ----
            //
            // NÃO É MAIS "qualquer POI". O Sol e os buracos de minhoca nossos também
            // ocupam EntityLayer.POI, e prender o foguete neles congela a órbita e deixa
            // o planeta seguir sem ele (o anel passa pela célula do sol e o foguete
            // fica para trás). O bloqueio agora é por PREFAB ID: só as estações.
            ClusterGridEntity poi = grid.GetVisibleEntityOfLayerAtCell(c.Location, EntityLayer.POI);
            if (poi != null && IsDockedWorkPoi(poi))
            {
                reason = "acoplado a " + poi.PrefabID() + " (" + via + ")";
                return true;
            }

            // ---- 2) Trabalhando: tags do próprio foguete ----
            KPrefabID kpid = c.GetComponent<KPrefabID>();
            if (kpid != null)
            {
                if (kpid.HasTag(GameTags.RocketDrilling))
                {
                    reason = "perfurando (" + via + ")";
                    return true;
                }

                if (kpid.HasTag(GameTags.RocketCollectingResources))
                {
                    reason = "colhendo (" + via + ")";
                    return true;
                }
            }

            return false;
        }

                /// <summary>
        /// POIs que prendem o foguete e bloqueiam a órbita: as estações espaciais do mod
        /// Rocket Expanded (SGT). Lista por prefab id, e não por camada, porque o Sol e os
        /// buracos de minhoca nossos também são EntityLayer.POI — e NÃO podem prender.
        ///
        /// Se a estação do SGT usar outro id, o log (VerboseLogs) mostra o id real na
        /// primeira vez que um foguete parar em cima dela: é só acrescentar aqui.
        /// </summary>
        private static readonly HashSet<string> DockedWorkPoiIds = new HashSet<string>
        {
            "RTB_SpaceStationOrbitalSmall",
            "RTB_StationConstructionSite",
        };

        /// <summary>Ids de POI já vistos sob um foguete, para não repetir o log.</summary>
        private static readonly HashSet<string> LoggedPoiIds = new HashSet<string>();

        private static bool IsDockedWorkPoi(ClusterGridEntity e)
        {
            if (e == null) return false;

            // Nossos: nunca prendem (o anel de órbita pode passar por eles).
            if (e is SunEntity) return false;
            if (e is WormholeMarker) return false;

            string id = e.PrefabID().ToString();
            if (DockedWorkPoiIds.Contains(id)) return true;

            if (Diagnostics && LoggedPoiIds.Add(id))
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[ORB] POI sob foguete que NAO bloqueia: '" + id
                    + "' — se for uma estação do SGT, acrescente em DockedWorkPoiIds.");
            }

            return false;
        }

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

            // Portão 1: só orbita quando parado no destino.
            if (craft.Location != st.Selector.GetDestination())
            {

                st.WorldId = -1;
                if (cfg.VerboseLogs) Diag(st, craft, "em viagem / com ordem", dt);
                return;
            }

            // Portão 2: ocupado (acoplado, perfurando ou colhendo) não orbita.
            string busy;
            if (IsBusy(grid, craft, out busy))
            {
                if (cfg.VerboseLogs) Diag(st, craft, "parado: " + busy, dt);
                return;
            }

            ClusterGridEntity planet = ResolvePlanet(grid, craft.Location, st.WorldId);
            if (planet == null)
            {
                // Não achou o vinculado: se está parado há tempo sem vínculo, adota o vizinho.
                if (st.WorldId >= 0) { st.WorldId = -1; return; }

                planet = ResolvePlanet(grid, craft.Location, -1);
                if (planet == null)
                {
                    if (cfg.VerboseLogs) Diag(st, craft, "sem planeta adjacente", dt);
                    return;
                }
            }

            WorldContainer world = planet.GetComponent<WorldContainer>();
            if (world == null) return;
            st.WorldId = world.id;

            ProcessPlanet(grid, clock, planet, world.id, st, dt);
        }

        public static void OnPlanetMoved(ClusterGrid grid, AxialI oldCenter, AxialI newCenter, int worldId)
        {
            if (grid == null) return;

            foreach (Clustercraft c in Components.Clustercrafts)
            {
                if (c == null) continue;
                if (c.Status != Clustercraft.CraftStatus.InFlight) continue;

                ClusterDestinationSelector sel = c.GetComponent<ClusterDestinationSelector>();
                if (sel == null) continue;

                if (IsBusy(grid, c)) continue;

                AxialI loc = c.Location;
                bool parked = (loc == sel.GetDestination());

                // ==========================================================
                // CASO 1 — o planeta andou PARA DENTRO da célula do foguete.
                // Restrito por definição: só é verdade para quem está exatamente na
                // célula nova. Não há risco de alcançar objeto distante.
                // ==========================================================
                if (loc == newCenter)
                {
                    int s = (AxialUtil.GetDistance(loc, oldCenter) == 1)
                        ? DirectionIndex(loc - oldCenter)
                        : -1;

                    AxialI ideal = (s >= 0)
                        ? newCenter + AxialI.DIRECTIONS[s]
                        : AxialI.INVALID;

                    AxialI free = RingCellNear(grid, newCenter, ideal != AxialI.INVALID ? ideal : loc);
                    if (free == AxialI.INVALID) continue;

                    if (Diagnostics)
                    {
                        UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX + "[ORB] "
                            + c.Name + " evacuado de " + Fmt(loc) + " para " + Fmt(free)
                            + (parked ? "" : " (em trânsito, destino preservado)"));
                    }

                    c.Location = free;
                    c.positionDirty = true;

                    if (parked) sel.SetDestination(free);
                    ClusterPathTools.Recompute(c.GetComponent<ClusterTraveler>(), false);
                    continue;
                }

                // ==========================================================
                // CASO 3 — esperando pousar.
                //
                // Estado vanilla: InFlight + GetOrbitAsteroid() != null +
                // Destination == asteroide.Location (o mesmo predicado de
                // BuildingStatusItems.WaitingToLand). Na prática: Location numa célula do
                // ANEL, destino no CENTRO do planeta.
                //
                // Detectado com o vocabulário PÓS-movimento, porque RetargetWorldDestinations
                // já trocou o destino para newCenter antes de chegarmos aqui.
                //
                // O DESTINO NÃO É TOCADO. Ele continua sendo o centro do planeta — é isso que
                // define "esperando pousar". Apontar para uma célula do anel faria o foguete
                // contar como "parked" e a rotação de órbita o capturaria: o oposto do que
                // queremos.
                //
                // NOMES PRÓPRIOS (waitIdeal / waitTarget / waitSlot): o Caso 2 declara
                // 'target' no escopo do laço, e C# proíbe um bloco interno declarar o mesmo
                // nome de uma variável do escopo externo (CS0136).
                // ==========================================================
                if (sel.GetDestination() == newCenter && AxialUtil.GetDistance(loc, oldCenter) == 1)
                {
                    int waitSlot = DirectionIndex(loc - oldCenter);

                    AxialI waitIdeal = (waitSlot >= 0)
                        ? newCenter + AxialI.DIRECTIONS[waitSlot]
                        : AxialI.INVALID;

                    AxialI waitTarget = waitIdeal;

                    if (waitTarget == AxialI.INVALID
                        || AxialUtil.GetDistance(waitTarget, newCenter) != 1
                        || !IsRingCell(grid, waitTarget))
                    {
                        waitTarget = RingCellNear(grid, newCenter,
                            waitIdeal != AxialI.INVALID ? waitIdeal : loc);
                    }

                    if (waitTarget == AxialI.INVALID || waitTarget == loc) continue;

                    if (Diagnostics)
                    {
                        UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ORB] " + c.Name
                            + " esperando pousar: " + Fmt(loc) + " -> " + Fmt(waitTarget)
                            + " (destino preservado em " + Fmt(newCenter) + ")");
                    }

                    c.Location = waitTarget;
                    c.positionDirty = true;
                    ClusterPathTools.Recompute(c.GetComponent<ClusterTraveler>(), false);
                    continue;
                }

                // ==========================================================
                // CASO 2 — translação do anel.
                //
                // A GUARDA ABAIXO É OBRIGATÓRIA. Sem ela, "parked" é verdadeiro para
                // qualquer foguete ocioso em qualquer lugar do mapa, e o fallback o
                // teletransporta para o anel deste planeta. Foi exatamente o que
                // produziu o log "slot -1: (6,-3) -> (0,-1)".
                // ==========================================================
                if (!parked) continue;
                if (AxialUtil.GetDistance(loc, oldCenter) != 1) continue;

                int slot = DirectionIndex(loc - oldCenter);
                if (slot < 0) continue;

                AxialI target = newCenter + AxialI.DIRECTIONS[slot];

                // Se o foguete estava no slot para onde o planeta foi, a célula ideal cai a
                // distância 2 do centro — fora do anel. Aí a célula do anel mais próxima
                // DESSE PONTO IDEAL (nunca da posição antiga).
                if (AxialUtil.GetDistance(target, newCenter) != 1 || !IsRingCell(grid, target))
                    target = RingCellNear(grid, newCenter, target);

                if (target == AxialI.INVALID || target == loc) continue;

                if (Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ORB] " + c.Name
                        + " slot " + slot + ": " + Fmt(loc) + " -> " + Fmt(target));
                }

                c.Location = target;
                c.positionDirty = true;
                sel.SetDestination(target);
                ClusterPathTools.Recompute(c.GetComponent<ClusterTraveler>(), false);
            }
        }
        /// <summary>Índice do vetor unitário em AxialI.DIRECTIONS. -1 se NÃO for unitário.</summary>
        private static int DirectionIndex(AxialI delta)
        {
            List<AxialI> dirs = AxialI.DIRECTIONS;
            for (int i = 0; i < dirs.Count; i++)
                if (dirs[i] == delta) return i;
            return -1;
        }



        private static void ProcessPlanet(ClusterGrid grid, GameClock clock, ClusterGridEntity planet,
                                          int worldId, OrbitState st, float dt)
        {
            ModOptions cfg = ModSettings.Current;
            PlanetOrbit po;
            if (!Planets.TryGetValue(worldId, out po))
            {
                po = new PlanetOrbit { WorldId = worldId };
                Planets.Add(worldId, po);
            }

            if (po.Center != planet.Location || po.ConfigVersion != ModSettings.Version)
                Configure(po, planet);

            double t = clock.GetTime();

            if (t == po.LastTime) return;
            po.LastTime = t;

            double perCell = po.SecondsPerOrbit / 6.0;
            if (perCell <= 0.0001) return;

            int step = (int)Math.Floor(t / perCell);

            if (po.LastStep == int.MinValue)
            {
                po.LastStep = step;
                return;
            }

            if (step == po.LastStep && cfg.VerboseLogs)
            {
                Diag(st, po, "acumulando", dt);
                return;
            }

            po.LastStep = step;

            int rotated = 0;

            foreach (Clustercraft c in Components.Clustercrafts)
            {
                if (c == null) continue;
                if (c.Status != Clustercraft.CraftStatus.InFlight) continue;

                ClusterDestinationSelector sel = c.GetComponent<ClusterDestinationSelector>();
                if (sel == null) continue;
                if (IsBusy(grid, c)) continue;
                if (c.Location != sel.GetDestination()) continue;              // viajando
                if (AxialUtil.GetDistance(c.Location, po.Center) != 1) continue; // fora do anel

                int idx = po.Ring.IndexOf(c.Location);
                if (idx < 0) continue;

                int next = NextValid(grid, po, idx);
                if (next < 0) continue;   // bloqueado: tenta no próximo passo

                AxialI target = po.Ring[next];
                c.Location = target;
                c.positionDirty = true;
                sel.SetDestination(target);

                rotated++;
            }
            if (rotated > 0) PlanetActivityNotifier.OrbitRotated(planet);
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
            po.LastStep = int.MinValue;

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

        /// <summary>"expansion1::worlds/X" → "X".</summary>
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
        /// "outro asteroide vizinho": era esse fallback que sequestrava um foguete parqueado
        /// esperando pousar em B quando o planeta A (de onde ele tinha saído) encostava nele.
        /// ProcessPlanet então o girava no anel de A e reescrevia o destino dele para uma
        /// célula de A — a viagem para B era cancelada sem nenhum erro no log.
        ///
        /// Com preferredWorldId < 0 o fallback vale (adoção inicial).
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
                    continue;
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

        /// <summary>Anel de raio 1: center + cada direção. Índice crescente = horário.</summary>
        private static void BuildRing(AxialI center, List<AxialI> ring)
        {
            ring.Clear();
            List<AxialI> dirs = AxialI.DIRECTIONS;
            for (int i = 0; i < dirs.Count; i++)
                ring.Add(center + dirs[i]);
        }

        // ==================================================================
        /// <summary>Célula utilizável do anel: válida e sem asteroide. Foguetes podem empilhar.</summary>
        internal static bool IsRingCell(ClusterGrid grid, AxialI cell)
        {
            if (grid == null) return false;
            if (!grid.IsValidCell(cell)) return false;
            if (grid.GetAsteroidAtCell(cell) != null) return false;
            return true;
        }

        internal static AxialI RingCellNear(ClusterGrid grid, AxialI center, AxialI from)
        {
            if (grid == null) return AxialI.INVALID;

            // CASO DEGENERADO: from == center empata as seis células do anel em distância 1
            // e o laço devolve AxialI.DIRECTIONS[0] — direção fixa, sem relação com o
            // foguete. Se esta linha aparecer no log, o chamador passou o alvo errado.
            if (from == center && Diagnostics)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[ORB] RingCellNear com from == center em " + Fmt(center)
                    + "; escolha arbitrária.");
            }

            AxialI best = AxialI.INVALID;
            int bestD = int.MaxValue;

            List<AxialI> dirs = AxialI.DIRECTIONS;
            for (int i = 0; i < dirs.Count; i++)
            {
                AxialI n = center + dirs[i];
                if (!IsRingCell(grid, n)) continue;

                int d = AxialUtil.GetDistance(n, from);
                if (d < bestD) { bestD = d; best = n; }
            }
            return best;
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

        public static float SecondsToNextStep(ClusterGridEntity planet)
        {
            if (!OrbitOn) return 0f;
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

            if (!OrbitOn) return false;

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
            st.DiagTimer += dt;
            if (st.DiagTimer < DiagInterval) return;
            st.DiagTimer = 0f;
            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ORB] " + craft.Name
                + " loc=" + Fmt(craft.Location) + " -> " + verdict);
        }

        private static void Diag(OrbitState st, PlanetOrbit po, string verdict, float dt)
        {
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