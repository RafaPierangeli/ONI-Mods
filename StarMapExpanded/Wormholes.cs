using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Pares de buraco de minhoca: marcadores, teleporte, bloqueio e linha.
    ///
    /// Os marcadores NÃO são salvos (D17): recriados a cada load a partir do
    /// WormholeData. Elimina por construção o risco de duplicata.
    /// </summary>
    internal static class Wormholes
    {
        internal const int MinDistance = 5;
        internal const int MaxDistance = 14;

        private static readonly List<WormholeMarker> markers = new List<WormholeMarker>();
        private static readonly Dictionary<AxialI, WormholeMarker> byHex =
            new Dictionary<AxialI, WormholeMarker>();

        /// <summary>Anti-loop (D11): foguete que acabou de atravessar.</summary>
        // private static readonly HashSet<Clustercraft> suppress = new HashSet<Clustercraft>();

        // private static readonly List<Clustercraft> queued = new List<Clustercraft>();
        //private static float sinceScan;
        private static ClusterMapPath line;
       // private static int subscription = -1;

        // ------------------------------------------------------------------
        // Ciclo de vida — chamado do Game.OnSpawn que você já tem
        // ------------------------------------------------------------------

        /// <summary>
        /// Prepara o sistema para o save carregado. Idempotente: limpa o estado
        /// estático antes de reconstruir, porque um novo OnSpawn pode vir de um
        /// load com os GameObjects antigos já destruídos.
        /// </summary>
        internal static void Install()
        {
            ClearMarkers();

            if (!WormholeOptions.Enabled) return;
            if (Game.Instance == null) return;
            if (ClusterGrid.Instance == null) return;
            if (SaveGame.Instance == null) return;

            Refresh();
        }

        /// <summary>
        /// Reconstrói os marcadores a partir dos dados. NUNCA retorna em silêncio:
        /// todo caminho termina em log, porque um retorno mudo foi exatamente o que
        /// escondeu o bug de serialização por várias sessões.
        /// </summary>
        internal static void Refresh()
        {
            ClearMarkers();

            if (!WormholeOptions.Enabled)
            {
                Debug.Log("[StarMapExpanded] [WORMHOLE] desligado");
                return;
            }

            if (ClusterGrid.Instance == null || SaveGame.Instance == null)
            {
                Debug.Log("[StarMapExpanded] [WORMHOLE] grid/save indisponível");
                return;
            }

            WormholeData data = SaveGame.Instance.GetComponent<WormholeData>();
            if (data == null)
            {
                data = SaveGame.Instance.gameObject.AddOrGet<WormholeData>();
            }

            data.Bind();

            // Count é a única fonte de verdade. Sem par, tenta colocar (debug).
            if (data.Count == 0) DebugPlace(data);

            Debug.Log("[StarMapExpanded] [WORMHOLE] refresh: count=" + data.Count);

            for (int i = 0; i < data.Count; i++)
            {
                AddMarker(data, i, false);
                AddMarker(data, i, true);
            }

            Debug.Log("[StarMapExpanded] [WORMHOLE] " + markers.Count + " marcador(es)");
        }

        /// <summary>Recria os marcadores se os dados existem mas o desenho não.</summary>
        internal static void EnsureBuilt()
        {
            if (markers.Count > 0) return;
            if (!WormholeOptions.Enabled) return;
            if (ClusterGrid.Instance == null || SaveGame.Instance == null) return;

            Refresh();
        }

                /// <summary>
        /// Move uma entidade de hex. Os quatro passos são obrigatórios:
        ///
        ///   Location          — a posição lógica (o setter já dispara o evento e
        ///                       marca positionDirty; não há setter private).
        ///   positionDirty     — o ClusterMapScreen reposiciona o desenho.
        ///   SetDestination    — sem isso o Clustercraft.Sim4000ms vê m_location
        ///                       diferente do destino e dispara o Debug.Assert de
        ///                       OnClusterDestinationReached.
        ///   ClusterPathTools  — sem isso o ClusterTraveler mantém o m_cachedPath
        ///   .Recompute          antigo, que começa no hex de ORIGEM, e o foguete
        ///                       executa o trajeto velho: é o "andar o mapa devagar".
        ///
        /// O Recompute é o mesmo padrão do OrbitMotor e dos mini demolidores.
        /// </summary>
        internal static void MoveCraft(Clustercraft craft, AxialI from, AxialI to)
        {
            if (craft == null) return;

            RocketClusterDestinationSelector selector =
                craft.GetComponent<RocketClusterDestinationSelector>();

            if (selector != null) selector.SetDestination(to);

            craft.Location = to;
            craft.positionDirty = true;

            ClusterTraveler traveler = craft.GetComponent<ClusterTraveler>();
            if (traveler != null) ClusterPathTools.Recompute(traveler, false);

            Debug.Log("[StarMapExpanded] [WORMHOLE] move "
                + from.r + "," + from.q + " -> " + to.r + "," + to.q);
        }

        public static void MarkKnown(int pair)
        {
            WormholeData data = WormholeData.Instance;
            if (data == null || pair < 0 || pair >= data.Count) return;
            if (data.known[pair]) return;

            data.known[pair] = true;
        }

        /// <summary>
        /// Um foguete pode entrar por esta boca agora?
        ///
        /// Usado pelo botão do painel e pelo patch que recusa o destino. Uma
        /// função só, para os dois nunca discordarem.
        /// </summary>
        internal static bool CanEnter(Clustercraft craft, AxialI hex)
        {
            if (craft == null) return false;
            if (craft.Status != Clustercraft.CraftStatus.InFlight) return false;
            if (craft.IsFlightInProgress()) return false;      // ainda viajando
            if (!IsMouth(hex)) return false;
            if (!OrbitAnchorModule.AnyOn(craft)) return false;
            return true;
        }
    

        private static void AddMarker(WormholeData data, int pair, bool isB)
        {
            try
            {
                AxialI hex = isB ? data.B(pair) : data.A(pair);
                int variant = data.variant[pair];

                GameObject go = new GameObject("SMEWormhole_" + pair + (isB ? "_B" : "_A"));
                go.SetActive(false);

                go.AddComponent<KPrefabID>().PrefabTag =
                    new Tag(isB ? "SMEWormholeB" : "SMEWormholeA");
                go.AddComponent<KSelectable>();

                go.AddComponent<InfoDescription>().description = data.known[pair]
                    ? WormholeText.DescriptionKnown(variant, AxialUtil.GetDistance(hex, data.Twin(pair, hex)))
                    : WormholeText.DescriptionUnknown(variant, ClusterGrid.Instance.numRings);

                WormholeMarker m = go.AddComponent<WormholeMarker>();
                m.Init(pair, isB, variant, hex);

                go.SetActive(true);

                markers.Add(m);
                byHex[hex] = m;
            }
            catch (Exception e)
            {
                Debug.LogError("[StarMapExpanded] [WORMHOLE] marcador: " + e);
            }
        }

        private static void ClearMarkers()
        {
            ClearLine();

            for (int i = 0; i < markers.Count; i++)
            {
                if (markers[i] != null) UnityEngine.Object.Destroy(markers[i].gameObject);
            }

            markers.Clear();
            byHex.Clear();
            //queued.Clear();
            //suppress.Clear();
        }

        // ------------------------------------------------------------------
        // Consultas
        // ------------------------------------------------------------------

        internal static bool IsMouth(AxialI hex) => byHex.ContainsKey(hex);

        internal static int PairAt(AxialI hex)
        {
            WormholeMarker m;
            return byHex.TryGetValue(hex, out m) && m != null ? m.Pair : -1;
        }

        internal static AxialI TwinOf(AxialI hex)
        {
            WormholeMarker m;
            return byHex.TryGetValue(hex, out m) && m != null ? m.Twin : hex;
        }

        // internal static void Suppress(Clustercraft craft)
        // {
        //     if (craft != null) suppress.Add(craft);
        // }

        /// <summary>Um mundo ocupa esta célula? Guarda herdada do bug do demolidor.</summary>
        private static bool HasWorldAt(AxialI hex)
        {
            ClusterGrid grid = ClusterGrid.Instance;
            if (grid == null) return false;

            List<ClusterGridEntity> list;
            if (!grid.cellContents.TryGetValue(hex, out list) || list == null) return false;

            for (int i = 0; i < list.Count; i++)
            {
                ClusterGridEntity e = list[i];
                if (e != null && e.Layer == EntityLayer.Asteroid) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------
        // Apresentação
        // ------------------------------------------------------------------

        internal static void ShowTwin(WormholeMarker from)
        {
            try
            {
                if (from == null || ClusterMapScreen.Instance == null) return;

                AxialI twin = from.Twin;
                ClusterMapScreen.Instance.SetTargetFocusPosition(twin);
                ClusterMapScreen.Instance.SelectEntity(from, frameDelay: true);
                ClusterMapScreen.Instance.StartCoroutine(ClusterFocus.Release(ClusterMapScreen.Instance, 1.5f));

                DrawLine(from.Location, twin);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] ShowTwin: " + e.Message);
            }
        }

        /// <summary>
        /// Reta entre as duas bocas. Sem GetPath de propósito: uma fenda no
        /// espaço não segue a malha de rotas, e isso evita bater na nossa
        /// própria guarda de destino bloqueado.
        /// </summary>
        private static void DrawLine(AxialI from, AxialI to)
        {
            ClearLine();

            ClusterMapScreen screen = ClusterMapScreen.Instance;
            if (screen == null || screen.pathDrawer == null) return;

            try
            {
                Vector3 a = AxialUtil.AxialToWorld(from.r, from.q);
                Vector3 b = AxialUtil.AxialToWorld(to.r, to.q);

                List<Vector2> points = new List<Vector2>(2) { a, b };

                line = screen.pathDrawer.AddPath();
                line.SetPoints(points);
                line.SetColor(screen.rocketPreviewPathColor);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] linha: " + e.Message);
                ClearLine();
            }
        }

        internal static void ClearLine()
        {
            if (line == null) return;
            try
            {
                if (line.gameObject != null) Util.KDestroyGameObject(line.gameObject);
            }
            catch { }
            line = null;
        }

        // ------------------------------------------------------------------
        // Relógio (chamar no seu StarMapTick de 1 s)
        // ------------------------------------------------------------------

        // internal static void Tick(float dt)
        // {
        //     if (!WormholeOptions.Enabled || byHex.Count == 0) return;

        //     try
        //     {
        //         sinceScan += dt;
        //         if (sinceScan >= 1f)
        //         {
        //             sinceScan = 0f;
        //             Scan();
        //         }

        //         if (queued.Count > 0) ProcessQueue();
        //     }
        //     catch (Exception e)
        //     {
        //         Debug.LogWarning("[StarMapExpanded] [WORMHOLE] tick: " + e.Message);
        //     }
        // }

        /// <summary>Varredura: foguetes parados na boca, e limpeza da flag anti-loop.</summary>
        // private static void Scan()
        // {
        //     HashSet<Clustercraft> leaving = null;

        //     foreach (Clustercraft craft in Components.Clustercrafts.Items)
        //     {
        //         if (craft == null) continue;

        //         bool atMouth = IsMouth(craft.Location);

        //         if (atMouth && !suppress.Contains(craft) && !queued.Contains(craft))
        //             queued.Add(craft);

        //         if (!atMouth && suppress.Contains(craft))
        //         {
        //             if (leaving == null) leaving = new HashSet<Clustercraft>();
        //             leaving.Add(craft);
        //         }
        //     }

        //     if (leaving != null)
        //     {
        //         foreach (Clustercraft c in leaving) suppress.Remove(c);
        //     }
        // }

        // private static void ProcessQueue()
        // {
        //     for (int i = queued.Count - 1; i >= 0; i--)
        //     {
        //         Clustercraft craft = queued[i];
        //         queued.RemoveAt(i);

        //         if (craft == null) continue;
        //         if (craft.Status != Clustercraft.CraftStatus.InFlight) continue;
        //         if (!IsMouth(craft.Location)) continue;

        //         WormholeTeleport.Send(craft, craft.Location);
        //     }
        // }

        // ------------------------------------------------------------------
        // Evento do jogo
        // ------------------------------------------------------------------

        // private static void OnClusterLocationChanged(object data)
        // {
        //     try
        //     {
        //         ClusterLocationChangedEvent move = data as ClusterLocationChangedEvent;
        //         if (move == null) return;

        //         Clustercraft craft = move.entity as Clustercraft;
        //         if (craft == null) return;

        //         if (IsMouth(move.newLocation)
        //             && !suppress.Contains(craft)
        //             && !queued.Contains(craft))
        //         {
        //             queued.Add(craft);
        //         }
        //     }
        //     catch (Exception e)
        //     {
        //         Debug.LogWarning("[StarMapExpanded] [WORMHOLE] evento: " + e.Message);
        //     }
        // }

        // private static void Subscribe()
        // {
        //     if (subscription >= 0 || Game.Instance == null) return;
        //     subscription = Game.Instance.Subscribe(
        //         (int)GameHashes.ClusterLocationChanged, OnClusterLocationChanged);
        // }

        // ------------------------------------------------------------------
        // TEMPORÁRIO: colocação de teste até CGM/vanilla entrarem
        // ------------------------------------------------------------------

        /// <summary>Ligue/desligue aqui. Vira false quando o CGM entrar.</summary>
        internal const bool DebugAutoPlace = true;

        private static void DebugPlace(WormholeData data)
        {
            if (!DebugAutoPlace) return;
            if (data.Count > 0) return;          // já tem par: nada a fazer

            AxialI a;
            if (!TryFindFreeHex(out a))
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] sem hex livre para a entrada");
                return;
            }

            AxialI b;
            if (!TryFindFreeHexAwayFrom(a, out b))
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] sem hex livre a " + MinDistance + "+");
                return;
            }

            data.Add(0, a, b);

            Debug.Log("[StarMapExpanded] [WORMHOLE] par de teste "
                + a.r + "," + a.q + " <-> " + b.r + "," + b.q
                + " (" + AxialUtil.GetDistance(a, b) + " hexes)");
        }

        private static bool TryFindFreeHex(out AxialI hex)
        {
            int rim = ClusterGrid.Instance.numRings - 1;

            for (int attempt = 0; attempt < 300; attempt++)
            {
                AxialI c = new AxialI(
                    UnityEngine.Random.Range(-rim, rim + 1),
                    UnityEngine.Random.Range(-rim, rim + 1));

                if (AxialUtil.GetDistance(AxialI.ZERO, c) > rim) continue;
                if (AxialUtil.GetDistance(AxialI.ZERO, c) < SunGeo.InnerRing) continue;
                if (!IsFree(c)) continue;

                hex = c;
                return true;
            }

            hex = AxialI.ZERO;
            return false;
        }

        private static bool TryFindFreeHexAwayFrom(AxialI from, out AxialI hex)
        {
            int rim = ClusterGrid.Instance.numRings - 1;
            AxialI best = AxialI.ZERO;
            int bestDistance = -1;

            for (int attempt = 0; attempt < 600; attempt++)
            {
                AxialI c = new AxialI(
                    UnityEngine.Random.Range(-rim, rim + 1),
                    UnityEngine.Random.Range(-rim, rim + 1));

                if (AxialUtil.GetDistance(AxialI.ZERO, c) > rim) continue;
                if (AxialUtil.GetDistance(AxialI.ZERO, c) < SunGeo.InnerRing) continue;
                if (!IsFree(c)) continue;

                int d = AxialUtil.GetDistance(from, c);
                if (d < MinDistance || d > MaxDistance) continue;

                if (d > bestDistance)
                {
                    bestDistance = d;
                    best = c;
                }
            }

            hex = best;
            return bestDistance >= 0;
        }

        private static bool IsFree(AxialI hex)
        {
            if (IsMouth(hex)) return false;
            if (HasWorldAt(hex)) return false;

            List<ClusterGridEntity> list;
            if (ClusterGrid.Instance.cellContents.TryGetValue(hex, out list)
                && list != null && list.Count > 0)
            {
                return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Interruptor do sistema, escrito pelo ModOptions.
    ///
    /// Deliberadamente separado do ModSettings: o resto do código não depende de
    /// nenhum campo da classe de configuração, então compilar não exige que a
    /// opção exista no menu.
    /// </summary>
    internal static class WormholeOptions
    {
        internal static bool Enabled
        {
            get
            {
                ModOptions cfg = ModSettings.Current;
                return cfg != null && cfg.EnableWormholes;
            }
        }
    }
}