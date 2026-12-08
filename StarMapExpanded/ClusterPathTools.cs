using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Caminho do ClusterTraveler: recomputo transacional, nunca-nulo, invalidação por
    /// célula e ressurreição de caminhos esvaziados.
    ///
    /// CurrentPath só é recalculado quando o DESTINO muda ou o cache é nulo. A ORIGEM não
    /// entra na condição — com planetas em movimento ela muda sem o destino mudar, e o
    /// caminho continua começando numa célula que o objeto já não ocupa.
    ///
    /// RevalidatePath(false) não resolve: retorna imediatamente quando m_isPathDirty é false.
    ///
    /// Nunca deixar null: GetPath devolve null em cinco situações (névoa, sem plataforma,
    /// destino sem asteroide visível, camada exigida ausente, sem rota) e três consumidores
    /// vanilla leem CurrentPath sem checar: FindInterceptPoint, HasCurrentPathChanged e
    /// ClusterMapLargeImpactor.Setup.
    /// </summary>
    internal static class ClusterPathTools
    {
        private static readonly FieldInfo CachedPath =
            AccessTools.Field(typeof(ClusterTraveler), "m_cachedPath");

        private static float nextSweep = -1f;

        public static bool Available { get { return CachedPath != null; } }

        /// <summary>
        /// Descarta o cache e recomputa pela posição atual.
        /// clearOnFail=false → restaura o anterior (errado, mas vivo).
        /// clearOnFail=true  → lista vazia: o objeto para de avançar em vez de entrar numa
        ///                     célula ilegal. Correto quando o caminho antigo é inválido
        ///                     por definição (planeta ocupou uma célula dele).
        /// </summary>
        public static List<AxialI> Recompute(ClusterTraveler trav, bool clearOnFail = false)
        {
            if (trav == null || CachedPath == null) return null;

            List<AxialI> previous = CachedPath.GetValue(trav) as List<AxialI>;

            CachedPath.SetValue(trav, null);
            List<AxialI> path = trav.CurrentPath;

            if (path == null)
            {
                List<AxialI> fallback = (!clearOnFail && previous != null)
                    ? previous
                    : new List<AxialI>();

                CachedPath.SetValue(trav, fallback);
                return fallback;
            }
            return path;
        }

        /// <summary>Garante que m_cachedPath nunca seja null (o vanilla escreve null lá).</summary>
        public static void EnsureNotNull(ClusterTraveler trav)
        {
            if (trav == null || CachedPath == null) return;
            if (CachedPath.GetValue(trav) == null) CachedPath.SetValue(trav, new List<AxialI>());
        }

        /// <summary>
        /// Devolve rota a quem ficou com CurrentPath vazio e ainda tem destino pendente.
        ///
        /// POR QUE É OBRIGATÓRIO: lista vazia é um cache NÃO-nulo. O getter de CurrentPath
        /// só recalcula quando m_cachedPath é null ou o destino muda — então um caminho
        /// esvaziado nunca se refaz sozinho. E Sim200ms só avança quando Count > 0.
        /// Resultado: objeto parado, silencioso, com ordem de viagem pendente —
        /// "a viagem foi cancelada" sem nenhum erro no log.
        ///
        /// Sintoma que isto explica: [ORB] do mesmo foguete repetindo a MESMA célula a cada
        /// passo de planeta, em "em viagem / com ordem".
        /// </summary>
        public static bool Revive(ClusterTraveler trav)
        {
            if (trav == null || CachedPath == null) return false;

            List<AxialI> cur = CachedPath.GetValue(trav) as List<AxialI>;
            if (cur != null && cur.Count > 0) return false;                  // já tem rota

            ClusterDestinationSelector sel = trav.GetComponent<ClusterDestinationSelector>();
            if (sel == null) return false;
            if (sel.GetDestination() == trav.CurrentLocation) return false;  // já no destino

            CachedPath.SetValue(trav, null);
            List<AxialI> path = trav.CurrentPath;

            if (path == null || path.Count == 0)
            {
                CachedPath.SetValue(trav, new List<AxialI>());               // mantém nunca-nulo
                return false;
            }
            return true;
        }

        /// <summary>Varredura periódica da rede de segurança.</summary>
        public static void ReviveAll(ClusterGrid grid, float interval = 1f)
        {
            if (grid == null) return;

            float now = Time.unscaledTime;
            if (nextSweep > 0f && now < nextSweep) return;
            nextSweep = now + interval;

            List<ClusterGridEntity> all = grid.GetEntitiesInRange(AxialI.ZERO, int.MaxValue);
            if (all == null) return;

            for (int i = 0; i < all.Count; i++)
            {
                ClusterGridEntity e = all[i];
                if (e == null) continue;

                ClusterTraveler t = e.GetComponent<ClusterTraveler>();
                if (t == null) continue;

                if (!Revive(t)) continue;

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[REVIVE] "
                        + e.Name + " recuperou a rota em " + Fmt(t.CurrentLocation));
                }
            }
        }

        /// <summary>
        /// Invalida o caminho de todo objeto que passa pela célula indicada, ignorando a
        /// última posição (destino final pode ter asteroide; meio de caminho não pode).
        ///
        /// GetPath nunca escolhe célula com asteroide, exceto origem e destino. Basta no
        /// vanilla, onde planeta não se move. Com planetas móveis, um planeta pode entrar
        /// no meio de um caminho já calculado e o objeto avança para dentro dele, gerando
        /// "Somehow this clustercraft pathed through an asteroid at ...".
        ///
        /// Só a célula NOVA importa: a antiga ficou vazia.
        /// </summary>
        public static void InvalidateThrough(ClusterGrid grid, AxialI cell)
        {
            if (grid == null) return;

            List<ClusterGridEntity> all = grid.GetEntitiesInRange(AxialI.ZERO, int.MaxValue);
            if (all == null) return;

            for (int i = 0; i < all.Count; i++)
            {
                ClusterGridEntity e = all[i];
                if (e == null || !e.isSpawned) continue;

                ClusterTraveler trav = e.GetComponent<ClusterTraveler>();
                if (trav == null) continue;

                List<AxialI> path = trav.CurrentPath;
                if (path == null || path.Count < 2) continue;

                int last = path.Count - 1;
                bool hits = false;
                for (int k = 0; k < last; k++)
                    if (path[k] == cell) { hits = true; break; }

                if (!hits) continue;

                if (OrbitMotor.Diagnostics)
                {
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[PATH] " + e.Name
                        + " atravessava " + Fmt(cell) + "; recalculando.");
                }

                Recompute(trav, true);
            }
        }

        internal static string Fmt(AxialI v)
        {
            return v == AxialI.INVALID ? "n/a" : "(" + v.R + "," + v.Q + ")";
        }
    }
}