using System;
using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    internal static class PlanetMover
    {

        public const int RouteVersion = 3;

        public const int MinPlanetSeparation = 3;

        private const int Amplitude = 2;

        private static readonly int[] StepTable =
        {
            1200, 1500, 1800, 2100, 2400, 3000, 3600
        };

        private static readonly Dictionary<int, PlanetMotion> Motions =
            new Dictionary<int, PlanetMotion>();

        private static readonly List<WorldContainer> Sorted = new List<WorldContainer>(16);

        private static readonly Comparison<WorldContainer> ById =
            (a, b) => a.id.CompareTo(b.id);

        private static bool rerolledThisSession;

        private static bool warnedNoDb;

        private static int meteorChecksLeft = 3;
        private static float nextMeteorCheck = -1f;

        // ==================================================================

        public static void Tick()
        {
            ModSettings.MaybeReload();
            ModOptions cfg = ModSettings.Current;
            if (cfg == null || !cfg.EnablePlanetMotion) return;

            ClusterGrid grid = ClusterGrid.Instance;
            ClusterManager cm = ClusterManager.Instance;
            GameClock clock = GameClock.Instance;
            if (grid == null || cm == null || clock == null) return;

            Sorted.Clear();
            for (int i = 0; i < cm.WorldContainers.Count; i++)
            {
                WorldContainer w = cm.WorldContainers[i];
                if (w == null || w.IsModuleInterior) continue;
                if (!w.IsDiscovered) continue;
                if (w.GetComponent<AsteroidGridEntity>() == null) continue;
                Sorted.Add(w);
            }
            Sorted.Sort(ById);

            double now = clock.GetTime();

            for (int i = 0; i < Sorted.Count; i++)
            {
                WorldContainer world = Sorted[i];
                AsteroidGridEntity planet = world.GetComponent<AsteroidGridEntity>();
                if (planet == null) continue;

                try { StepPlanet(grid, world, planet, now); }
                catch (Exception e)
                {
                    UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX
                        + "erro ao mover planeta " + world.worldName + ": " + e);
                }
            }
            Sorted.Clear();
            VerifyMeteorsAfterLoad(grid, cm);
        }

        /// <summary>Chamar quando um save termina de carregar (SaveGame.OnPrefabInit).</summary>
        public static void OnSaveLoaded()
        {
            meteorChecksLeft = 3;
            nextMeteorCheck = -1f;
        }

        /// <summary>
        /// Corrige chuvas que vieram de um save com o destino obsoleto.
        ///
        /// Roda em poucas passadas depois do load, porque as entidades do cluster ainda
        /// estao sendo spawnadas no primeiro tick. Depois disso, quem mantem a chuva
        /// alinhada e o Commit (a cada passo de planeta).
        /// </summary>
        private static void VerifyMeteorsAfterLoad(ClusterGrid grid, ClusterManager cm)
        {
            if (meteorChecksLeft <= 0) return;

            float now = Time.unscaledTime;
            if (nextMeteorCheck > 0f && now < nextMeteorCheck) return;
            nextMeteorCheck = now + 2f;
            meteorChecksLeft--;

            GameClock clock = GameClock.Instance;
            if (clock == null) return;
            double t = clock.GetTime();

            List<ClusterGridEntity> all = grid.GetEntitiesInRange(AxialI.ZERO, int.MaxValue);
            if (all == null) return;

            for (int i = 0; i < all.Count; i++)
            {
                ClusterGridEntity e = all[i];
                if (e == null || !e.isSpawned) continue;

                ClusterMapMeteorShower.Instance smi =
                    e.GetComponent<ClusterMapMeteorShower.Instance>();
                if (smi == null) continue;
                if (smi.DestinationWorldID < 0) continue;

                WorldContainer w = cm.GetWorld(smi.DestinationWorldID);
                if (w == null) continue;

                AsteroidGridEntity p = w.GetComponent<AsteroidGridEntity>();
                if (p == null) continue;

                RetargetMeteor(smi, p.Location, t);
            }
        }

        // ==================================================================

        internal static string KeyFor(WorldContainer world)
        {
            if (world == null) return null;

            string baseName = OrbitMotor.NormalizeWorldName(world.worldName)
                              ?? ("w" + world.id);

            ClusterManager cm = ClusterManager.Instance;
            if (cm == null) return baseName + "|0";

            int ordinal = 0;

            for (int i = 0; i < cm.WorldContainers.Count; i++)
            {
                WorldContainer w = cm.WorldContainers[i];
                if (w == null || w.IsModuleInterior) continue;
                if (w.id == world.id) continue;
                if (w.id > world.id) continue;

                if (OrbitMotor.NormalizeWorldName(w.worldName) == baseName)
                    ordinal++;
            }

            return baseName + "|" + ordinal;
        }

        private static void StepPlanet(ClusterGrid grid, WorldContainer world,
                                        AsteroidGridEntity planet, double now)
        {
            int worldId = world.id;

            PlanetMotion m;
            if (!Motions.TryGetValue(worldId, out m))
            {
                m = new PlanetMotion { WorldId = worldId };
                Motions.Add(worldId, m);
            }

            if (!m.Ready || m.ConfigVersion != ModSettings.Version)
                BuildMotion(m, world, planet);

            if (!m.Ready || m.Route == null || m.Route.Count < 3) return;

            int len = m.Route.Count;

            long step = (long)Math.Floor(now / m.SecondsPerStep + m.Phase);
            if (step == m.LastStep) return;
            m.LastStep = step;

            int dir = m.Direction >= 0 ? 1 : -1;

            if (m.Route[m.Index] != planet.Location)
            {
                int found = IndexOfCell(m.Route, planet.Location);
                if (found >= 0)
                {
                    m.Index = found;
                }
                else
                {
                    Migrate(grid, m, planet, worldId);
                    return;
                }
            }

            int next = Wrap(m.Index + dir, len);
            AxialI desired = m.Route[next];

            if (desired == planet.Location) { m.Index = next; return; }

            if (CanPlanetBeAt(grid, planet.Location, desired, worldId))
            {
                Commit(grid, planet, desired);
                m.Index = next;
                m.Cooldown = 0;

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[PLANET] moveu world="
                        + worldId + " passo " + next + "/" + len + " -> " + Fmt(desired));
                }
                return;
            }

            if (m.Cooldown == 0 && BlockedByPlanet(grid, planet.Location, desired, worldId))
            {
                int back = Wrap(m.Index - dir, len);
                AxialI backCell = m.Route[back];

                if (backCell != planet.Location
                    && CanPlanetBeAt(grid, planet.Location, backCell, worldId))
                {
                    Commit(grid, planet, backCell);
                    m.Index = back;
                    m.Cooldown = 1;

                    if (OrbitMotor.Diagnostics)
                    {
                        UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[PLANET] cedeu world="
                            + worldId + " passo " + back + "/" + len + " -> " + Fmt(backCell));
                    }
                    return;
                }
            }

            if (m.Cooldown > 0) m.Cooldown--;
        }

        // ==================================================================

        private static void BuildMotion(PlanetMotion m, WorldContainer world, AsteroidGridEntity planet)
        {
            string key = KeyFor(world);
            if (key == null) return;

            uint h = OrbitMotor.HashName(key);
            ModOptions cfg = ModSettings.Current;

            if (cfg != null && cfg.ForceRerollRoutes && !rerolledThisSession)
            {
                rerolledThisSession = true;
                PlanetRouteDatabase tmp = PlanetRouteDatabase.Get();
                if (tmp != null) tmp.Clear();

                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "ForceRerollRoutes ligado: rotas do save apagadas, sorteando de novo.");
            }

            PlanetRouteDatabase db = PlanetRouteDatabase.Get();
            if (db == null)
            {
                if (!warnedNoDb)
                {
                    warnedNoDb = true;
                    UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                        + "banco de rotas ausente (patch nao instalou?). Planetas ficam parados.");
                }
                return;
            }

            // ---- Camada 0: a ROTA gravada, ou captura inicial ----
            // O NASCIMENTO e sempre preservado: nem bump de schema pode movê-lo.
            RouteData d;
            bool exists = db.TryGet(key, out d) && d.Valid;
            bool schemaOk = exists && d.Schema == RouteVersion;

            if (!schemaOk)
            {
                AxialI birth = exists ? d.Birth : planet.Location;

                d = Capture(h, birth);
                db.Set(key, d);

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ROUTE] "
                        + (exists ? "schema " + RouteVersion + " (nascimento preservado)" : "captura")
                        + " world=" + m.WorldId + " '" + key + "' nascimento=" + Fmt(d.Birth)
                        + " nascimentoNoIndice=" + d.BirthIndex
                        + " padrao=" + (d.Pattern == 1 ? "anel" : "ping-pong")
                        + " eixo=" + d.Axis
                        + " celulas=" + d.Cells.Count);
                }
            }

            // ---- Geometria desejada pela configuracao ----
            // 'ov' inicializado: com curto-circuito em '&&' o compilador nao sabe
            // que os 'out' foram atribuidos e acusa "unassigned local variable".
            PlanetMotionOverride ov = null;
            bool hasOv = false;

            if (cfg != null && cfg.PlanetMotions != null)
                hasOv = cfg.PlanetMotions.TryGetValue(key, out ov) && ov != null;

            int wantPattern = d.Pattern;
            int wantAxis = d.Axis;

            if (hasOv)
            {
                if (ov.Pattern >= 0) wantPattern = ov.Pattern == 1 ? 1 : 0;
                if (ov.Axis >= 0 && ov.Axis <= 5) wantAxis = ov.Axis;
            }

            // Regenera SO a partir do nascimento imutavel. A rota nova sempre contem
            // a celula de nascimento, entao isto nao pode "perder" o planeta.
            if (wantPattern != d.Pattern || wantAxis != d.Axis)
            {
                d = Regenerate(d, wantPattern, wantAxis);
                db.Set(key, d);

                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ROUTE] geometria alterada '"
                    + key + "' nascimento=" + Fmt(d.Birth)
                    + " padrao=" + (d.Pattern == 1 ? "anel" : "ping-pong")
                    + " eixo=" + d.Axis
                    + " celulas=" + d.Cells.Count);
            }
            else if (OrbitMotor.Diagnostics)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ROUTE] save world="
                    + m.WorldId + " '" + key + "' nascimento=" + Fmt(d.Birth)
                    + " nascimentoNoIndice=" + d.BirthIndex
                    + " padrao=" + (d.Pattern == 1 ? "anel" : "ping-pong")
                    + " eixo=" + d.Axis
                    + " celulas=" + d.Cells.Count);
            }

            // ---- Efetivo: so travessia e cadencia ----
            int direction = d.Direction < 0 ? -1 : 1;
            float secs = d.SecondsPerStep;
            float phase = d.Phase;

            if (cfg != null)
            {
                if (cfg.PlanetUseUniformSpeed) secs = cfg.PlanetStepSeconds;
                if (cfg.PlanetUseUniformDirection)
                    direction = (cfg.PlanetUniformDirection == OrbitDirection.CounterClockwise) ? -1 : 1;

                if (hasOv)
                {
                    if (ov.SecondsPerStep > 0f) secs = ov.SecondsPerStep;
                    if (ov.Direction != 0) direction = ov.Direction > 0 ? 1 : -1;
                    if (ov.Phase >= 0f) phase = ov.Phase;
                }
            }

            secs = Mathf.Clamp(secs, 10f, 7200f);
            if (phase < 0f) phase = 0f;
            if (phase >= 1f) phase -= Mathf.Floor(phase);

            m.Pattern = d.Pattern;
            m.Direction = direction;
            m.SecondsPerStep = secs;
            m.Phase = phase;
            m.Route = d.Cells;
            m.ConfigVersion = ModSettings.Version;
            m.Cooldown = 0;

            int cur = IndexOfCell(m.Route, planet.Location);
            m.Index = cur >= 0 ? cur : d.BirthIndex;
            if (m.Index < 0 || m.Index >= m.Route.Count) m.Index = 0;

            // Nao mover no primeiro tick apos carregar ou apos mudar config: senao a
            // posicao muda logo depois do load e o save grava outra posicao.
            GameClock clock = GameClock.Instance;
            if (clock != null)
                m.LastStep = (long)Math.Floor(clock.GetTime() / m.SecondsPerStep + m.Phase);
            else
                m.LastStep = long.MinValue;

            m.Ready = true;

            if (OrbitMotor.Diagnostics)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[PLANET] world=" + m.WorldId
                    + " celulas=" + m.Route.Count + " indice=" + m.Index
                    + " dir=" + (m.Direction > 0 ? "horario" : "anti-horario"));
            }
        }
        private static RouteData Capture(uint h, AxialI birth)
        {
            RouteData d = new RouteData();
            d.Schema = RouteVersion;
            d.Pattern = (int)(h % 2u);
            d.Direction = ((h >> 16) & 1u) == 0u ? 1 : -1;
            d.Phase = ((h >> 24) & 0xFFu) / 256f;
            d.SecondsPerStep = StepTable[(int)(h % (uint)StepTable.Length)];

            int axis = (int)((h >> 8) % 6u);
            d.Axis = axis;
            List<AxialI> dirs = AxialI.DIRECTIONS;

            if (d.Pattern == 1)
            {
                AxialI center = birth + dirs[axis];
                for (int i = 0; i < 6; i++)
                    d.Cells.Add(center + dirs[(axis + i) % 6]);

                // o anel gerado contem o nascimento em (axis+3)%6
                d.BirthIndex = 3;
            }
            else
            {
                AxialI a = dirs[axis];
                for (int i = 0; i <= Amplitude; i++) d.Cells.Add(birth + Scaled(a, i));
                for (int i = Amplitude - 1; i >= 1; i--) d.Cells.Add(birth + Scaled(a, i));
                d.BirthIndex = 0;
            }

            return d;
        }

        private static RouteData Regenerate(RouteData old, int pattern, int axis)
        {
            AxialI birth = old.Birth;

            RouteData d = new RouteData();
            d.Schema = RouteVersion;
            d.Pattern = pattern;
            d.Axis = axis;
            d.Direction = old.Direction;
            d.Phase = old.Phase;
            d.SecondsPerStep = old.SecondsPerStep;

            axis = ((axis % 6) + 6) % 6;
            List<AxialI> dirs = AxialI.DIRECTIONS;

            if (pattern == 1)
            {
                AxialI center = birth + dirs[axis];
                for (int i = 0; i < 6; i++)
                    d.Cells.Add(center + dirs[(axis + i) % 6]);
                d.BirthIndex = 3;
            }
            else
            {
                AxialI a = dirs[axis];
                for (int i = 0; i <= Amplitude; i++) d.Cells.Add(birth + Scaled(a, i));
                for (int i = Amplitude - 1; i >= 1; i--) d.Cells.Add(birth + Scaled(a, i));
                d.BirthIndex = 0;
            }

            return d;
        }

        private static AxialI Scaled(AxialI dir, int times)
        {
            AxialI v = new AxialI();
            v.r = dir.r * times;
            v.q = dir.q * times;
            return v;
        }

        private static int IndexOfCell(List<AxialI> route, AxialI cell)
        {
            for (int i = 0; i < route.Count; i++)
                if (route[i] == cell) return i;
            return -1;
        }

        private static int Wrap(int i, int n)
        {
            if (n <= 0) return 0;
            i %= n;
            if (i < 0) i += n;
            return i;
        }

        /// <summary>
        /// Save legado cujo planeta esta fora da rota gravada. Recoloca no ponto mais
        /// proximo. GRAVA posicao — por isso so deve rodar em save legado.
        /// </summary>
        private static void Migrate(ClusterGrid grid, PlanetMotion m,
                                    AsteroidGridEntity planet, int worldId)
        {
            int best = 0;
            int bestDist = int.MaxValue;

            for (int i = 0; i < m.Route.Count; i++)
            {
                int d = AxialUtil.GetDistance(planet.Location, m.Route[i]);
                if (d < bestDist) { bestDist = d; best = i; }
            }

            AxialI target = m.Route[best];
            m.Index = best;

            if (target != planet.Location && CanPlanetBeAt(grid, planet.Location, target, worldId))
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX + "[PLANET] migrou world="
                    + worldId + " de " + Fmt(planet.Location) + " para " + Fmt(target));

                Commit(grid, planet, target);
            }
        }

        // ==================================================================

        private static bool CanPlanetBeAt(ClusterGrid grid, AxialI from, AxialI center, int selfWorldId)
        {
            if (!grid.IsValidCell(center)) return false;
            if (!grid.IsCellVisible(center)) return false;
            if (HasAsteroid(grid, center)) return false;

            List<AxialI> dirs = AxialI.DIRECTIONS;
            for (int i = 0; i < dirs.Count; i++)
            {
                AxialI r = center + dirs[i];
                if (!grid.IsValidCell(r)) return false;
                if (!grid.IsCellVisible(r)) return false;
            }

            ClusterManager cm = ClusterManager.Instance;
            for (int i = 0; i < cm.WorldContainers.Count; i++)
            {
                WorldContainer w = cm.WorldContainers[i];
                if (w == null || w.IsModuleInterior || w.id == selfWorldId) continue;

                AsteroidGridEntity other = w.GetComponent<AsteroidGridEntity>();
                if (other == null) continue;
                if (!grid.IsValidCell(other.Location)) continue;

                int oldDist = AxialUtil.GetDistance(from, other.Location);
                int minAllowed = Math.Min(MinPlanetSeparation, oldDist);

                if (AxialUtil.GetDistance(center, other.Location) < minAllowed)
                    return false;
            }

            return true;
        }

        private static bool BlockedByPlanet(ClusterGrid grid, AxialI from, AxialI center, int selfWorldId)
        {
            ClusterManager cm = ClusterManager.Instance;
            for (int i = 0; i < cm.WorldContainers.Count; i++)
            {
                WorldContainer w = cm.WorldContainers[i];
                if (w == null || w.IsModuleInterior || w.id == selfWorldId) continue;

                AsteroidGridEntity other = w.GetComponent<AsteroidGridEntity>();
                if (other == null) continue;
                if (!grid.IsValidCell(other.Location)) continue;

                int oldDist = AxialUtil.GetDistance(from, other.Location);
                int minAllowed = Math.Min(MinPlanetSeparation, oldDist);

                if (AxialUtil.GetDistance(center, other.Location) < minAllowed)
                    return true;
            }
            return false;
        }

        private static bool HasAsteroid(ClusterGrid grid, AxialI cell)
        {
            if (!grid.IsValidCell(cell)) return false;
            List<ClusterGridEntity> list = grid.GetEntitiesOnCell(cell);
            for (int i = 0; i < list.Count; i++)
            {
                ClusterGridEntity e = list[i];
                if (e != null && e.Layer == EntityLayer.Asteroid) return true;
            }
            return false;
        }

        // ==================================================================

        private static void Commit(ClusterGrid grid, AsteroidGridEntity planet, AxialI dest)
        {
            AxialI oldCenter = planet.Location;

            List<Clustercraft> crafts = null;
            List<ClusterDestinationSelector> selectors = null;
            List<AxialI> targets = null;
            List<ClusterDestinationSelector> retarget = null;

            foreach (Clustercraft c in Components.Clustercrafts)
            {
                if (c == null) continue;
                if (c.Status != Clustercraft.CraftStatus.InFlight) continue;

                ClusterDestinationSelector sel = c.GetComponent<ClusterDestinationSelector>();
                if (sel == null) continue;

                if (sel.GetDestination() == oldCenter)
                {
                    if (retarget == null) retarget = new List<ClusterDestinationSelector>(2);
                    retarget.Add(sel);
                    continue;
                }

                if (AxialUtil.GetDistance(c.Location, oldCenter) != 1) continue;
                if (c.Location != sel.GetDestination()) continue;

                int idx = DirectionIndex(c.Location - oldCenter);
                if (idx < 0) continue;

                AxialI target = dest + AxialI.DIRECTIONS[idx];

                // NAO abortar o Commit inteiro: um foguete que nao cabe nao pode
                // impedir o planeta de andar E deixar o indice dessincronizado.
                if (!grid.IsValidCell(target)) continue;

                if (crafts == null)
                {
                    crafts = new List<Clustercraft>(4);
                    selectors = new List<ClusterDestinationSelector>(4);
                    targets = new List<AxialI>(4);
                }
                crafts.Add(c);
                selectors.Add(sel);
                targets.Add(target);
            }

            planet.Location = dest;
            planet.positionDirty = true;

            int worldId = -1;
            WorldContainer planetWorld = planet.GetComponent<WorldContainer>();
            if (planetWorld != null) worldId = planetWorld.id;

            SyncDockedCrafts(grid, oldCenter, dest, worldId);
            ReshadowMeteors(grid, worldId, dest);

            if (crafts != null)
            {
                for (int i = 0; i < crafts.Count; i++)
                {
                    Clustercraft c = crafts[i];
                    if (c == null) continue;

                    c.Location = targets[i];
                    c.positionDirty = true;
                    selectors[i].SetDestination(targets[i]);
                }
            }

            if (retarget != null)
            {
                for (int i = 0; i < retarget.Count; i++)
                    if (retarget[i] != null) retarget[i].SetDestination(dest);
            }
        }
                /// <summary>
        /// Sincroniza foguetes POUSADOS com a célula atual do planeta em que estão.
        ///
        /// A versao anterior comparava c.Location == oldCenter (exato). Um foguete defasado
        /// em 1 celula — por ter pousado durante um passo, ou por estar em Landing quando o
        /// planeta andou — nunca mais era sincronizado e ficava orfao ate pousar de novo.
        ///
        /// Agora a identidade vem do CurrentPad: e a plataforma sob o modulo inferior, logo
        /// e o planeta onde o foguete realmente esta. GetMyWorldId() e estavel com o planeta
        /// se movendo; a celula nao e.
        ///
        /// ORDEM: Location antes de SetDestination. Escrever Location dispara
        /// ClusterLocationChangedEvent; se m_destination ainda aponta para oldCenter o
        /// RocketClusterDestinationSelector nao dispara ClusterDestinationReached nem
        /// SetUpReturnTrip. Invertendo, um foguete com Repeat trocaria destino e origem a
        /// cada passo do planeta.
        ///
        /// IsAtDestination() == (GetMyWorldLocation() == m_destination). Com m_destination
        /// na celula antiga, ClusterTraveler.IsTraveling() fica true para um foguete
        /// pousado: path, ETA e origem da UI passam a mentir.
        /// </summary>
        private static void SyncDockedCrafts(ClusterGrid grid, AxialI oldCenter, AxialI dest, int worldId)
        {
            foreach (Clustercraft c in Components.Clustercrafts)
            {
                if (c == null) continue;
                if (c.Status != Clustercraft.CraftStatus.Grounded) continue;

                bool belongs;
                if (worldId >= 0)
                {
                    LaunchPad pad = c.ModuleInterface != null ? c.ModuleInterface.CurrentPad : null;
                    belongs = (pad != null) ? (pad.GetMyWorldId() == worldId)
                                            : (c.Location == oldCenter);
                }
                else
                {
                    belongs = (c.Location == oldCenter);
                }

                if (!belongs) continue;
                if (c.Location == dest) continue;

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX + "[SYNC] "
                        + c.Name + " defasado: " + Fmt(c.Location) + " -> " + Fmt(dest));
                }

                c.Location = dest;
                c.positionDirty = true;

                ClusterDestinationSelector sel = c.GetComponent<ClusterDestinationSelector>();
                if (sel != null)
                {
                    // "Em repouso" = destino na propria celula ou na celula antiga do
                    // planeta. Destino escolhido em outro lugar NAO e sobrescrito.
                    AxialI cur = sel.GetDestination();
                    if (cur == oldCenter || cur == c.Location || cur == dest)
                        sel.SetDestination(dest);
                }

                ClusterPathTools.InvalidateAndRecompute(c.GetComponent<ClusterTraveler>());
            }
        }

                /// <summary>
        /// Re-resolve o alvo das chuvas de meteoros que miram este mundo.
        ///
        /// ClusterMapMeteorShower.Setup(worldID, arrivalTime) e o UNICO ponto que converte
        /// World_Destination.Location em celula. E StartSM so chama Setup quando
        /// DestinationWorldID &lt; 0 — como ele e [Serialize], no reload nunca roda, e o
        /// m_destination gravado continua na celula de quando a chuva foi criada.
        ///
        /// Setup tambem reajusta Speed para manter o arrivalTime, entao o ETA nao muda.
        /// Guarda contra arrivalTime ja vencido (num &lt;= 0 geraria Speed negativa/infinita).
        /// </summary>
        private static void ReshadowMeteors(ClusterGrid grid, int worldId, AxialI dest)
        {
            if (worldId < 0) return;

            GameClock clock = GameClock.Instance;
            if (clock == null) return;

            double now = clock.GetTime();

            List<ClusterGridEntity> all = grid.GetEntitiesInRange(AxialI.ZERO, int.MaxValue);
            if (all == null) return;

            for (int i = 0; i < all.Count; i++)
            {
                ClusterGridEntity e = all[i];
                if (e == null) continue;

                ClusterMapMeteorShower.Instance smi =
                    e.GetComponent<ClusterMapMeteorShower.Instance>();
                if (smi == null) continue;
                if (smi.DestinationWorldID != worldId) continue;
                //if (smi.worldId != smi.worldId) { /* no-op */ }

                RetargetMeteor(smi, dest, now);
            }
        }

                /// <summary>Reaponta uma chuva para a celula atual do planeta alvo.</summary>
        private static void RetargetMeteor(ClusterMapMeteorShower.Instance smi, AxialI dest, double now)
        {
            if (smi == null) return;

            double remaining = smi.ArrivalTime - now;
            if (remaining <= 1.0) return;                // prestes a cair: nao reagendar

            ClusterDestinationSelector sel = smi.GetComponent<ClusterDestinationSelector>();
            if (sel == null) return;
            if (sel.GetDestination() == dest) return;    // ja esta certo

            smi.Setup(smi.DestinationWorldID, smi.ArrivalTime);

            if (OrbitMotor.Diagnostics)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[METEOR] re-alvo world="
                    + smi.DestinationWorldID + " -> " + Fmt(dest)
                    + " (faltam " + remaining.ToString("0") + "s)");
            }
        }

        private static int DirectionIndex(AxialI delta)
        {
            List<AxialI> dirs = AxialI.DIRECTIONS;
            for (int i = 0; i < dirs.Count; i++)
                if (dirs[i] == delta) return i;
            return -1;
        }

        // ==================================================================

        public static bool TryGetStatus(AsteroidGridEntity planet, out PlanetMotionStatus st)
        {
            st = default(PlanetMotionStatus);
            if (planet == null) return false;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null || !cfg.EnablePlanetMotion) return false;

            WorldContainer world = planet.GetComponent<WorldContainer>();
            if (world == null) return false;

            PlanetMotion m;
            if (!Motions.TryGetValue(world.id, out m) || !m.Ready) return false;

            GameClock clock = GameClock.Instance;
            ClusterGrid grid = ClusterGrid.Instance;
            if (clock == null || grid == null) return false;

            double shifted = clock.GetTime() / m.SecondsPerStep + m.Phase;
            double frac = shifted - Math.Floor(shifted);

            int len = m.Route.Count;
            int dir = m.Direction >= 0 ? 1 : -1;
            int next = Wrap(m.Index + dir, len);

            st.Discovered = world.IsDiscovered;
            st.SecondsToNextStep = (float)((1.0 - frac) * m.SecondsPerStep);
            st.IsRing = m.Pattern == 1;
            st.StepIndex = next;
            st.Total = len;
            st.BlockedNow = !CanPlanetBeAt(grid, planet.Location, m.Route[next], world.id);
            return true;
        }

        public static bool TryGetRoute(AsteroidGridEntity planet, out List<AxialI> route, out bool isRing)
        {
            route = null;
            isRing = false;
            if (planet == null) return false;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null || !cfg.EnablePlanetMotion) return false;

            WorldContainer world = planet.GetComponent<WorldContainer>();
            if (world == null) return false;

            PlanetMotion m;
            if (!Motions.TryGetValue(world.id, out m) || !m.Ready) return false;
            if (m.Route == null || m.Route.Count < 3) return false;

            isRing = m.Pattern == 1;
            int len = m.Route.Count;
            route = new List<AxialI>(len + 2);

            if (isRing)
            {
                int start = IndexOfCell(m.Route, planet.Location);
                if (start < 0) start = m.Index;

                int dir = m.Direction >= 0 ? 1 : -1;
                for (int i = 1; i <= len; i++)
                    route.Add(m.Route[Wrap(start + dir * i, len)]);
            }
            else
            {
                List<AxialI> spine = new List<AxialI>(len);
                for (int i = 0; i < len; i++)
                    if (IndexOfCell(spine, m.Route[i]) < 0) spine.Add(m.Route[i]);

                int cur = IndexOfCell(spine, planet.Location);
                if (cur < 0) cur = 0;

                for (int i = cur + 1; i < spine.Count; i++) route.Add(spine[i]);
                for (int i = 0; i < cur; i++) route.Add(spine[i]);
            }

            return route.Count > 0;
        }

        private static string Fmt(AxialI v)
        {
            return v == AxialI.INVALID ? "n/a" : "(" + v.R + "," + v.Q + ")";
        }
    }
}