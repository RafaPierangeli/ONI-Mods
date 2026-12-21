using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Geometria das rotas em coordenadas axiais.
    ///
    /// TUDO passa por AxialUtil.GetRing, a funcao do PROPRIO JOGO. Isso e o que garante
    /// que o padrao "anel" continue identico: com radius=1, GetRing devolve
    /// center + DIRECTIONS[i], a mesma sequencia que o PlanetMover monta hoje.
    ///
    /// Todas as rotas sao LOOPS de passo 1 (exceto ping-pong), porque StepPlanet anda
    /// de Route[Index] para Route[Next] sem validar adjacencia.
    /// </summary>
    internal static class PlanetRoutes
    {
        public const int PingPong = 0;   // vai e volta -> 4 celulas
        public const int Ring     = 1;   // anel raio 1 -> 6 celulas
        public const int RingWide = 2;   // anel raio 2 -> 12 celulas
        public const int Oval     = 3;   // anel raio 1 com dois bicos opostos -> 8 celulas

        public const int MaxPattern = 3;

        public static bool IsLoop(int pattern) { return pattern != PingPong; }

        public static string Name(int pattern)
        {
            if (pattern == Ring) return "anel";
            if (pattern == RingWide) return "anel2";
            if (pattern == Oval) return "oval";
            return "ping-pong";
        }

        /// <summary>
        /// Anel de raio 'radius': 6*radius celulas, via AxialUtil.GetRing.
        ///
        /// GetRing ordena por lado: para cada DIRECTIONS[i], comeca em
        /// center + DIRECTIONS[i]*radius e anda 'radius' passos com CLOCKWISE[i].
        /// Cada lado ocupa 'radius' posicoes, entao o lado 'axis' comeca no indice
        /// axis*radius. Rodar o ciclo nao muda a forma, so o ponto de partida.
        ///
        /// radius=1 e axis=0 produz EXACTAMENTE o codigo atual do PlanetMover.
        /// </summary>
        public static void BuildRing(List<AxialI> cells, AxialI center, int radius, int axis)
        {
            if (radius < 1) radius = 1;

            List<AxialI> ring = AxialUtil.GetRing(center, radius);
            if (ring == null || ring.Count == 0) return;

            int n = ring.Count;                        // 6 * radius
            int a = ((axis % 6) + 6) % 6;
            int start = (a * radius) % n;

            for (int i = 0; i < n; i++)
                cells.Add(ring[(start + i) % n]);
        }

        /// <summary>
        /// Oval de raio 1: 8 celulas. O anel com um bico em cada par de lados OPOSTOS,
        /// inseridos depois dos indices 0 e 3. Como 0 e 3 sao opostas, a forma fica
        /// simetrica: sobe numa ponta e desce na outra.
        /// </summary>
        public static void BuildOval(List<AxialI> cells, AxialI center, int axis)
        {
            List<AxialI> ring = new List<AxialI>(6);
            BuildRing(ring, center, 1, axis);

            for (int i = 0; i < ring.Count; i++)
            {
                cells.Add(ring[i]);
                if (i != 0 && i != 3) continue;

                AxialI bump;
                if (TryBumpOut(center, ring[i], ring[(i + 1) % ring.Count], out bump))
                    cells.Add(bump);
            }
        }

        /// <summary>
        /// Vizinho COMUM de 'a' e 'b' mais afastado do centro: e o bico.
        /// O outro vizinho comum e o proprio centro, por isso o filtro de distancia.
        /// </summary>
        private static bool TryBumpOut(AxialI center, AxialI a, AxialI b, out AxialI result)
        {
            result = AxialI.INVALID;

            int baseDist = AxialUtil.GetDistance(center, a);
            List<AxialI> dirs = AxialI.DIRECTIONS;

            for (int i = 0; i < dirs.Count; i++)
            {
                AxialI cand = a + dirs[i];

                if (AxialUtil.GetDistance(cand, b) != 1) continue;
                if (AxialUtil.GetDistance(center, cand) <= baseDist) continue;

                result = cand;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Verificacao unica, apenas para log. Nao desativa nada: se DIRECTIONS mudasse,
        /// o PlanetMover e o OrbitMotor ja quebrariam antes (ambos indexam a lista).
        /// </summary>
        private static bool checkedDirs;

        public static void VerifyDirections()
        {
            if (checkedDirs) return;
            checkedDirs = true;

            List<AxialI> d = AxialI.DIRECTIONS;
            if (d == null || d.Count != 6)
            {
                UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX
                    + "[ROUTE] AxialI.DIRECTIONS inesperado: " + (d == null ? 0 : d.Count));
                return;
            }

            AxialI zero = new AxialI(0, 0);
            for (int i = 0; i < 6; i++)
            {
                if (AxialUtil.GetDistance(zero, d[i]) != 1)
                {
                    UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX
                        + "[ROUTE] DIRECTIONS[" + i + "] nao e unitario.");
                    return;
                }
                if (AxialUtil.GetDistance(d[i], d[(i + 1) % 6]) != 1)
                {
                    UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX
                        + "[ROUTE] DIRECTIONS[" + i + "] e [" + ((i + 1) % 6)
                        + "] nao sao adjacentes (ordem nao circular).");
                    return;
                }
            }

            if (OrbitMotor.Diagnostics)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[ROUTE] DIRECTIONS ok: 6 vizinhos unitarios em ordem circular.");
            }
        }
    }
}