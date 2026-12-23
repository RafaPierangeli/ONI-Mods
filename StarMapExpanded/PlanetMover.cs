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

        private static float appliedDebugEta = -1f;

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

        private static bool restoreApplied;
        private static bool restorePending;
        private static bool warnedNoDb;

        // ==================================================================

                /// <summary>
        /// Limpa os caches ESTÁTICOS ao carregar um save.
        ///
        /// Motions é indexado por worldId — que é 0,1,2,3 em TODO save. Sem esta limpeza, o
        /// save B herda a rota do save A para os mesmos ids, porque o portão
        /// "!m.Ready || m.ConfigVersion != ModSettings.Version" pula o BuildMotion.
        ///
        /// Esse era o "planeta mudou de rota sozinho e voltou ao reabrir".
        /// </summary>
        public static void OnSaveLoaded()
        {
            Motions.Clear();
            rerolledThisSession = false;
            restoreApplied = false;
            restorePending = false;
            warnedNoDb = false;
            appliedDebugEta = -1f;
            DestinationAnchor.Reset();
            MiniDemoliorImpact.ResetState();
        }

        public static void Tick()
        {
            ModSettings.MaybeReload();

            ClusterGrid grid = ClusterGrid.Instance;
            ClusterManager cm = ClusterManager.Instance;
            GameClock clock = GameClock.Instance;
            if (grid == null || cm == null || clock == null) return;

            // Independente de EnablePlanetMotion: um save com movimento desligado ainda pode
            // trazer chuva congelada, e o caminho null dela derruba o interceptor intracósmico.
            MeteorNavigator.Audit(grid, cm);
            PayloadNavigator.Audit(grid, cm);

            // Rede de segurança: devolve rota a quem ficou com o caminho vazio e ainda tem
            // destino pendente. Sem isto, um caminho esvaziado nunca se refaz — o objeto fica
            // parado, silencioso, "em viagem" para sempre.
            ClusterPathTools.ReviveAll(grid);

            ModOptions cfg = ModSettings.Current;

                        // Debug por config, sem input: dispara quando o valor mudar.
            if (cfg.DebugImpactorEta > 0f && cfg.DebugImpactorEta != appliedDebugEta)
            {
                appliedDebugEta = cfg.DebugImpactorEta;
                ImpactorNavigator.DebugSetEta(cfg.DebugImpactorEta);
            }
            else if (cfg.DebugImpactorEta <= 0f)
            {
                appliedDebugEta = -1f;
            }

            if (cfg != null) HandleRestore(grid, cm, cfg);

            if (cfg == null || !cfg.EnablePlanetMotion) return;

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
            DestinationAnchor.Reconcile(grid);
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

            if (m.Index < 0 || m.Index >= len)
            {
                m.Index = IndexOfCell(m.Route, planet.Location);
                if (m.Index < 0) m.Index = 0;
            }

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
                        UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX + "[PLANET] cedeu world="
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
            // O banco existe mas ainda não leu o blob: NÃO recapturar. TryGet falharia,
            // exists viraria false e Capture sobrescreveria a rota salva com o padrão do
            // hash — que é justamente o ping-pong aleatório que apareceu.
                        if (!db.Ready) return;
            bool exists = db.TryGet(key, out d) && d.Valid;

            // NASCIMENTO: autoridade e o birthBlob, NUNCA a rota.
            //
            // RouteData.Birth e derivado de Cells[BirthIndex]. Se a rota corromper ou for
            // apagada (ForceRerollRoutes), essa derivacao devolve a posicao ATUAL do
            // planeta e o nascimento original se perde para sempre. O blob e independente
            // e sobrevive a Clear(), entao ele e a unica fonte confiavel.
            AxialI birth = db.GetBirth(key);
            if (birth == AxialI.INVALID)
            {
                // Primeira vez neste save: d.Birth e o valor correto (save antigo),
                // planet.Location e o correto (save novo, planeta ainda nao andou).
                birth = exists ? d.Birth : planet.Location;
                db.SetBirth(key, birth);
            }

            bool schemaOk = exists && d.Schema == RouteVersion;
            if (!schemaOk)
            {
                d = Capture(h, birth, key);
                db.Set(key, d);
                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ROUTE] "
                        + (exists ? "schema " + RouteVersion + " (nascimento preservado)" : "captura")
                        + " world=" + m.WorldId + " '" + key + "' nascimento=" + Fmt(birth)
                        + " nascimentoNoIndice=" + d.BirthIndex
                        + " padrao=" + PlanetRoutes.Name(d.Pattern)
                        + " eixo=" + d.Axis
                        + " celulas=" + d.Cells.Count);
                }
            }

            // Nascimento: gravado uma vez e nunca mais. Cobre tambem saves antigos,
            // cujo d.Birth ja era a posicao correta no momento da captura.
            db.SetBirth(key, d.Birth);

            PlanetMotionOverride ov = null;
            bool hasOv = false;
            if (cfg != null && cfg.PlanetMotions != null)
                hasOv = cfg.PlanetMotions.TryGetValue(key, out ov) && ov != null;

            int wantPattern = d.Pattern;
            int wantAxis = d.Axis;
                        if (hasOv)
            {
                if (ov.Pattern >= 0)
                {
                    if (ov.Pattern <= PlanetRoutes.MaxPattern) wantPattern = ov.Pattern;
                    else
                    {
                        UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                            + "[ROUTE] Pattern " + ov.Pattern + " invalido em '" + key
                            + "'; use 0..3. Ignorado.");
                    }
                }
                if (ov.Axis >= 0 && ov.Axis <= 5) wantAxis = ov.Axis;
            }

            // Regenera SO a partir do nascimento imutavel. A rota nova sempre contem
            // a celula de nascimento, entao isto nao pode "perder" o planeta.
            if (wantPattern != d.Pattern || wantAxis != d.Axis)
            {
                d = Regenerate(d, wantPattern, wantAxis, birth);
                db.Set(key, d);
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ROUTE] geometria alterada '"
                    + key + "' nascimento=" + Fmt(d.Birth)
                    + " padrao=" + PlanetRoutes.Name(d.Pattern)
                    + " eixo=" + d.Axis
                    + " celulas=" + d.Cells.Count);
            }
            else if (OrbitMotor.Diagnostics)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[ROUTE] save world="
                    + m.WorldId + " '" + key + "' nascimento=" + Fmt(d.Birth)
                    + " nascimentoNoIndice=" + d.BirthIndex
                    + " padrao=" + PlanetRoutes.Name(d.Pattern)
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

        // private static RouteData Capture(uint h, AxialI birth)
        // {
        //     RouteData d = new RouteData();
        //     d.Schema = RouteVersion;
        //     d.Pattern = (int)(h % 2u);
        //     d.Direction = ((h >> 16) & 1u) == 0u ? 1 : -1;
        //     d.Phase = ((h >> 24) & 0xFFu) / 256f;
        //     d.SecondsPerStep = StepTable[(int)(h % (uint)StepTable.Length)];

        //     int axis = (int)((h >> 8) % 6u);
        //     d.Axis = axis;

        //     List<AxialI> dirs = AxialI.DIRECTIONS;

        //     if (d.Pattern == 1)
        //     {
        //         AxialI center = birth + dirs[axis];
        //         for (int i = 0; i < 6; i++)
        //             d.Cells.Add(center + dirs[(axis + i) % 6]);
        //         // o anel gerado contem o nascimento em (axis+3)%6
        //         d.BirthIndex = 3;
        //     }
        //     else
        //     {
        //         AxialI a = dirs[axis];
        //         for (int i = 0; i <= Amplitude; i++) d.Cells.Add(birth + Scaled(a, i));
        //         for (int i = Amplitude - 1; i >= 1; i--) d.Cells.Add(birth + Scaled(a, i));
        //         d.BirthIndex = 0;
        //     }
        //     return d;
        // }

        // private static RouteData Regenerate(RouteData old, int pattern, int axis)
        // {
        //     AxialI birth = old.Birth;

        //     RouteData d = new RouteData();
        //     d.Schema = RouteVersion;
        //     d.Pattern = pattern;
        //     d.Axis = axis;
        //     d.Direction = old.Direction;
        //     d.Phase = old.Phase;
        //     d.SecondsPerStep = old.SecondsPerStep;

        //     axis = ((axis % 6) + 6) % 6;
        //     List<AxialI> dirs = AxialI.DIRECTIONS;

        //     if (pattern == 1)
        //     {
        //         AxialI center = birth + dirs[axis];
        //         for (int i = 0; i < 6; i++)
        //             d.Cells.Add(center + dirs[(axis + i) % 6]);
        //         d.BirthIndex = 3;
        //     }
        //     else
        //     {
        //         AxialI a = dirs[axis];
        //         for (int i = 0; i <= Amplitude; i++) d.Cells.Add(birth + Scaled(a, i));
        //         for (int i = Amplitude - 1; i >= 1; i--) d.Cells.Add(birth + Scaled(a, i));
        //         d.BirthIndex = 0;
        //     }
        //     return d;
        // }

        // private static AxialI Scaled(AxialI dir, int times)
        // {
        //     AxialI v = new AxialI();
        //     v.r = dir.r * times;
        //     v.q = dir.q * times;
        //     return v;
        // }


        // ==================================================================
        // GEOMETRIA
        // ==================================================================

        /// <summary>
        /// Preenche d.Cells a partir de d.Pattern / d.Axis.
        ///
        /// O NASCIMENTO fica sempre SOBRE a rota, em todos os padroes — por isso o
        /// BirthIndex e BUSCADO, nunca hardcoded. Para o anel de raio 1 ele encontra o
        /// indice 3, o mesmo valor fixo que o codigo antigo usava.
        /// </summary>
        private static void FillCells(RouteData d, AxialI birth)
        {
            d.Cells.Clear();
            PlanetRoutes.VerifyDirections();

            int axis = ((d.Axis % 6) + 6) % 6;
            AxialI axisDir = AxialI.DIRECTIONS[axis];

            if (d.Pattern == PlanetRoutes.Ring)
            {
                // identico a hoje: centro a 1 passo, anel de raio 1.
                PlanetRoutes.BuildRing(d.Cells, birth + axisDir, 1, axis);
                return;
            }

            if (d.Pattern == PlanetRoutes.RingWide)
            {
                // centro a 2 passos: o nascimento continua SOBRE o anel (raio 2).
                // Com centro a 1 passo, o nascimento cairia DENTRO do anel.
                PlanetRoutes.BuildRing(d.Cells, birth + axisDir * 2, 2, axis);
                return;
            }

            if (d.Pattern == PlanetRoutes.Oval)
            {
                PlanetRoutes.BuildOval(d.Cells, birth + axisDir, axis);
                return;
            }

            // ping-pong (identico a hoje: 4 celulas)
            for (int i = 0; i <= Amplitude; i++) d.Cells.Add(birth + axisDir * i);
            for (int i = Amplitude - 1; i >= 1; i--) d.Cells.Add(birth + axisDir * i);
        }

        /// <summary>
        /// Sorteio DETERMINISTICO a partir do hash da chave.
        ///
        /// Sem Random: a descricao do mod promete "sempre o mesmo em qualquer save",
        /// e o hash da chave garante isso. O hash e misturado antes de reduzir porque
        /// (h % n) correlacionaria com os outros usos de h em Capture().
        /// </summary>
        private static readonly int[] PatternBuf = new int[4];

        private static int RollPattern(uint hs)
        {
            ModOptions cfg = ModSettings.Current;
            bool wide = (cfg != null && cfg.AutoIncludeExpandedRing);
            int n = 0;
            PatternBuf[n++] = PlanetRoutes.PingPong;
            PatternBuf[n++] = PlanetRoutes.Ring;
            PatternBuf[n++] = PlanetRoutes.Oval;
            if (wide) PatternBuf[n++] = PlanetRoutes.RingWide;
            return PatternBuf[(int)(hs % (uint)n)];
        }

        /// <summary>
        /// Hash da rota, salgado com o NASCIMENTO.
        ///
        /// A chave (nome do mundo) e identica em toda colonia: o asteroide inicial e
        /// sempre o mesmo mundo, entao o hash puro dava sempre o mesmo padrao, a mesma
        /// velocidade e o mesmo eixo — para todos os planetas e para todos os saves.
        ///
        /// O nascimento e por save (posicao sorteada na geracao) e ja fica gravado em
        /// PlanetRouteDatabase, entao salgar com ele varia entre colonias SEM perder a
        /// estabilidade dentro do save e SEM Random.
        /// </summary>
        private static uint Salt(uint h, AxialI birth)
        {
            uint x = h;
            x ^= (uint)(birth.r * 73856093);
            x ^= (uint)(birth.q * 19349663);
            x ^= x >> 15;
            x *= 0x2545f491;
            x ^= x >> 13;
            return x;
        }

        private static RouteData Capture(uint h, AxialI birth, string key)
        {
            uint hs = Salt(h, birth);

            RouteData d = new RouteData();
            d.Schema = RouteVersion;
            d.Pattern = RollPattern(hs);
            d.Direction = ((hs >> 16) & 1u) == 0u ? 1 : -1;
            d.Phase = ((hs >> 24) & 0xFFu) / 256f;
            d.SecondsPerStep = StepTable[(int)(hs % (uint)StepTable.Length)];
            d.Axis = (int)((hs >> 8) % 6u);
            FillCells(d, birth);
            d.BirthIndex = BirthIndexOrFallback(d, birth);
            return d;
        }

        private static RouteData Regenerate(RouteData old, int pattern, int axis, AxialI birth)
        {
            RouteData d = new RouteData();
            d.Schema = RouteVersion;
            d.Pattern = pattern;
            d.Axis = axis;
            d.Direction = old.Direction;
            d.Phase = old.Phase;
            d.SecondsPerStep = old.SecondsPerStep;

            FillCells(d, birth);

            d.BirthIndex = BirthIndexOrFallback(d, birth);
            return d;
        }

                /// <summary>
        /// Indice do nascimento na rota. Se faltar, a invariante foi violada: cai para
        /// anel de raio 1 (que sempre contem o nascimento) e LOGA. Nunca falha calado —
        /// um fallback silencioso aqui viraria "o planeta escapou do nascimento" sem
        /// nenhuma pista no Player.log.
        /// </summary>
        private static int BirthIndexOrFallback(RouteData d, AxialI birth)
        {
            int i = IndexOfCell(d.Cells, birth);
            if (i >= 0) return i;

            UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX
                + "[ROUTE] INVARIANTE VIOLADA: padrao " + PlanetRoutes.Name(d.Pattern)
                + " nao contem o nascimento " + Fmt(birth) + ". Caindo para anel raio 1.");

            d.Cells.Clear();
            d.Pattern = PlanetRoutes.Ring;
            int axis = ((d.Axis % 6) + 6) % 6;
            PlanetRoutes.BuildRing(d.Cells, birth + AxialI.DIRECTIONS[axis], 1, axis);

            i = IndexOfCell(d.Cells, birth);
            return (i >= 0) ? i : 0;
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


        private static void Commit(ClusterGrid grid, AsteroidGridEntity planet, AxialI dest)
        {
            AxialI oldCenter = planet.Location;

            WorldContainer pw = planet.GetComponent<WorldContainer>();
            int worldId = (pw != null) ? pw.id : -1;

            SyncDockedCrafts(grid, oldCenter, dest, worldId);

            planet.Location = dest;
            planet.positionDirty = true;

            PlanetActivityNotifier.PlanetMoved(planet);   // ← novo: o planeta já está na célula nova

            RetargetWorldDestinations(grid, oldCenter, dest);
            PayloadNavigator.OnPlanetMoved(grid, oldCenter, dest, worldId);

            ClusterPathTools.InvalidateThrough(grid, dest);

            OrbitMotor.OnPlanetMoved(grid, oldCenter, dest, worldId);

            MeteorNavigator.Scan(grid, ClusterManager.Instance, worldId, true);

            ImpactorNavigator.OnPlanetMoved(grid, oldCenter, dest, worldId);
        }

                /// <summary>
        /// Só dois casos: destino na célula do planeta, e destino numa célula vazia que o
        /// planeta acabou de ocupar.
        ///
        /// NÃO existe ramo para "destino numa célula do anel". Um foguete PARQUEADO no anel
        /// tem GetDestination() == Location, e essa célula está a distância 1 do centro do
        /// planeta — então qualquer teste "está no anel?" o captura e reescreve o destino.
        /// Feito isso, OrbitMotor.OnPlanetMoved lê parked = (Location == GetDestination()),
        /// obtém false e NÃO translada: o foguete fica na posição antiga apontando para a
        /// nova e voa de volta, perdendo o giro da órbita.
        ///
        /// A translação dos parqueados é responsabilidade exclusiva de
        /// OrbitMotor.OnPlanetMoved, que preserva o offset e cai em RingCellNear quando a
        /// célula correspondente está ocupada.
        /// </summary>
        private static void RetargetWorldDestinations(ClusterGrid grid, AxialI oldCenter, AxialI dest)
        {
            foreach (Clustercraft c in Components.Clustercrafts)
            {
                if (c == null) continue;
                if (c.Status != Clustercraft.CraftStatus.InFlight) continue;

                ClusterDestinationSelector sel = c.GetComponent<ClusterDestinationSelector>();
                if (sel == null) continue;

                if (OrbitMotor.IsBusy(grid, c)) continue;

                AxialI d = sel.GetDestination();

                // (a) mirava a célula do planeta → célula nova.
                if (d == oldCenter)
                {
                    sel.SetDestination(dest);
                    ClusterPathTools.Recompute(c.GetComponent<ClusterTraveler>(), false);
                    continue;
                }

                // (c) mirava uma célula VAZIA que o planeta acabou de ocupar.
                // Sem isto, HasAsteroidDestination() vira true e o vanilla dispara Land()
                // num planeta que não era o destino. c.Location != d exclui o parqueado.
                if (d == dest && c.Location != d)
                {
                    AxialI ring = OrbitMotor.RingCellNear(grid, dest, c.Location);
                    if (ring == AxialI.INVALID) continue;

                    sel.SetDestination(ring);
                    ClusterPathTools.Recompute(c.GetComponent<ClusterTraveler>(), false);

                    if (OrbitMotor.Diagnostics)
                    {
                        UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[PLANET] " + c.Name
                            + " ia para célula vazia " + Fmt(dest) + "; agora vai para o anel.");
                    }
                }
            }
        }
        // private static void SyncDockedCrafts(ClusterGrid grid, AxialI dest, int worldId)
        // {
        //     if (worldId < 0) return;

        //     foreach (Clustercraft c in Components.Clustercrafts)
        //     {
        //         if (c == null) continue;
        //         if (c.Status != Clustercraft.CraftStatus.Grounded) continue;

        //         LaunchPad pad = c.ModuleInterface != null ? c.ModuleInterface.CurrentPad : null;
        //         if (pad == null || pad.GetMyWorldId() != worldId) continue;

        //         if (c.Location == dest) continue;

        //         if (OrbitMotor.Diagnostics)
        //         {
        //             UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX + "[SYNC] "
        //                 + c.Name + " defasado: " + Fmt(c.Location) + " -> " + Fmt(dest));
        //         }

        //         AxialI wasIn = c.Location;
        //         c.Location = dest;
        //         c.positionDirty = true;

        //         ClusterDestinationSelector sel = c.GetComponent<ClusterDestinationSelector>();
        //         if (sel != null)
        //         {
        //             if (sel.GetDestination() == wasIn) sel.SetDestination(dest);
        //         }

        //         ClusterPathTools.Recompute(c.GetComponent<ClusterTraveler>(), true);
        //     }
        // }





        // ==================================================================
        
                /// <summary>
        /// Traz para a célula nova do planeta os foguetes já presos a ele.
        ///
        /// DOIS estados, e o segundo faltava:
        ///
        ///   Grounded — pousado no pad. É o caso que sempre funcionou.
        ///
        ///   Landing  — a janela entre o contato e o "Grounded". Clustercraft.Land grava
        ///              m_location = pad.GetMyWorldLocation() UMA única vez, no contato, e
        ///              o jogo nunca reescreve esse campo. Se o planeta anda nessa janela:
        ///                - ClusterGrid.GetPosition desenha o foguete na célula ANTIGA;
        ///                - UpdateStatusItem / GetOrbitAsteroid / GetPOIAtCurrentLocation
        ///                  consultam m_location e erram;
        ///                - Clustercraft.Launch → AdvancePathOneStep parte de
        ///                  CurrentLocation = m_location, isto é, da célula velha.
        ///              Só o próximo movimento do planeta consertava.
        ///
        /// A detecção do Landing não usa CurrentPad (que pode não estar preenchido nesse
        /// estado): compara a Location com o centro ANTIGO, que é a célula onde o pouso
        /// foi registrado.
        /// </summary>
        private static void SyncDockedCrafts(ClusterGrid grid, AxialI oldCenter, AxialI dest, int worldId)
        {
            if (worldId < 0) return;

            foreach (Clustercraft c in Components.Clustercrafts)
            {
                if (c == null) continue;

                bool grounded = c.Status == Clustercraft.CraftStatus.Grounded;
                bool landing = c.Status == Clustercraft.CraftStatus.Landing;
                if (!grounded && !landing) continue;

                if (grounded)
                {
                    LaunchPad pad = c.ModuleInterface != null ? c.ModuleInterface.CurrentPad : null;
                    if (pad == null || pad.GetMyWorldId() != worldId) continue;
                }
                else if (c.Location != oldCenter)
                {
                    // Pousando: só pertence a este planeta quem foi registrado nele.
                    continue;
                }

                if (c.Location == dest) continue;

                AxialI wasIn = c.Location;
                c.Location = dest;
                c.positionDirty = true;

                ClusterDestinationSelector sel = c.GetComponent<ClusterDestinationSelector>();
                if (sel != null)
                {
                    AxialI d = sel.GetDestination();
                    if (d == wasIn || d == oldCenter) sel.SetDestination(dest);
                }

                ClusterPathTools.Recompute(c.GetComponent<ClusterTraveler>(), true);

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX + "[SYNC] "
                        + c.Name + " " + c.Status + ": " + Fmt(wasIn) + " -> " + Fmt(dest));
                }
            }
        }
        
        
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
            st.IsRing = PlanetRoutes.IsLoop(m.Pattern);
            st.Pattern = m.Pattern;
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

            isRing = PlanetRoutes.IsLoop(m.Pattern);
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

        /// <summary>
        /// A qual planeta pertence esta célula VAZIA, segundo alguma rota conhecida.
        /// -1 se nenhuma rota contém a célula.
        ///
        /// POR QUE A ROTA SERVE DE ORÁCULO: RocketClusterDestinationSelector guarda o destino
        /// como AxialI puro e, no retorno, escreve m_destination DIRETO (SetUpReturnTrip), sem
        /// passar por SetDestination. Se o planeta andou, a célula fica vazia e o foguete entra
        /// num ping-pong entre o campo e a célula morta até zerar o combustível.
        ///
        /// A rota já é persistida em PlanetRouteDatabase e contém toda célula que o planeta
        /// ocupou — então ela responde "de quem era esta célula" sem memória nova e sem
        /// reflection no seletor.
        /// </summary>
        internal static int WorldOfRouteCell(AxialI cell, AxialI near)
        {
            int best = -1;
            int bestD = int.MaxValue;

            ClusterManager cm = ClusterManager.Instance;
            if (cm == null) return -1;

            foreach (KeyValuePair<int, PlanetMotion> kv in Motions)
            {
                PlanetMotion m = kv.Value;
                if (m == null || !m.Ready || m.Route == null) continue;

                bool hit = false;
                for (int i = 0; i < m.Route.Count; i++)
                {
                    if (m.Route[i] == cell) { hit = true; break; }
                }
                if (!hit) continue;

                WorldContainer w = cm.GetWorld(kv.Key);
                if (w == null) continue;

                AsteroidGridEntity p = w.GetComponent<AsteroidGridEntity>();
                if (p == null) continue;

                // Duas rotas podem compartilhar uma célula. O critério é o planeta MAIS
                // PRÓXIMO do foguete: é o que ele estava tentando alcançar.
                int d = AxialUtil.GetDistance(near, p.Location);
                if (d < bestD) { bestD = d; best = kv.Key; }
            }

            return best;
        }

                /// <summary>
        /// Devolve os planetas a celula de nascimento.
        ///
        /// Roda no tick, e nao na hora do clique, por dois motivos: (a) precisa do banco
        /// de rotas ja lido, (b) um planeta pode estar com a celula de nascimento ocupada
        /// por outro que ainda nao voltou — entao repetimos ate todos chegarem.
        ///
        /// Fica FORA do portao EnablePlanetMotion: um save que teve movimento ligado
        /// antes continua com os planetas deslocados mesmo com a opcao desligada.
        /// </summary>
        private static void HandleRestore(ClusterGrid grid, ClusterManager cm, ModOptions cfg)
        {
            if (cfg.DebugRestorePlanetsToBirth)
            {
                if (!restoreApplied)
                {
                    restoreApplied = true;
                    restorePending = true;
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                        + "[RESTORE] devolvendo planetas ao nascimento...");
                }
            }
            else
            {
                restoreApplied = false;
            }

            if (!restorePending) return;

            PlanetRouteDatabase db = PlanetRouteDatabase.Get();
            if (db == null || !db.Ready) return;   // espera o Parse()

            int pending = 0;
            int moved = 0;
            int total = 0;

            Sorted.Clear();
            for (int i = 0; i < cm.WorldContainers.Count; i++)
            {
                WorldContainer w = cm.WorldContainers[i];
                if (w == null || w.IsModuleInterior) continue;
                if (w.GetComponent<AsteroidGridEntity>() == null) continue;
                Sorted.Add(w);
                total++;
            }
            Sorted.Sort(ById);

            for (int i = 0; i < Sorted.Count; i++)
            {
                WorldContainer world = Sorted[i];
                AsteroidGridEntity planet = world.GetComponent<AsteroidGridEntity>();
                if (planet == null) continue;

                string key = KeyFor(world);
                AxialI birth = db.GetBirth(key);
                if (birth == AxialI.INVALID) continue;

                if (planet.Location == birth) { Reanchor(world.id, birth); continue; }

                if (!CanPlanetBeAt(grid, planet.Location, birth, world.id))
                {
                    pending++;
                    continue;
                }

                Commit(grid, planet, birth);
                Reanchor(world.id, birth);
                moved++;
            }
            Sorted.Clear();

            if (pending == 0)
            {
                restorePending = false;
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[RESTORE] concluido. movidos nesta passada=" + moved
                    + " | total de mundos=" + total);
            }
        }

        /// <summary>Reancora o indice na celula de nascimento, sem deixar mover no tick seguinte.</summary>
        private static void Reanchor(int worldId, AxialI birth)
        {
            PlanetMotion m;
            if (!Motions.TryGetValue(worldId, out m) || m == null) return;
            if (m.Route == null || m.Route.Count == 0) return;

            int i = IndexOfCell(m.Route, birth);
            m.Index = i >= 0 ? i : 0;
            m.Cooldown = 0;

            GameClock clock = GameClock.Instance;
            if (clock != null && m.SecondsPerStep > 0f)
                m.LastStep = (long)Math.Floor(clock.GetTime() / m.SecondsPerStep + m.Phase);
        }
    }
}