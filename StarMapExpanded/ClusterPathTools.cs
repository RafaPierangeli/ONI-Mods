using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// Caminho do ClusterTraveler: recomputo transacional e garantia de nunca-nulo.
    ///
    /// POR QUE E NECESSARIO: CurrentPath só é recalculado quando o DESTINO muda ou quando
    /// m_cachedPath é nulo. A ORIGEM (Location) não entra na condição — com planetas em
    /// movimento a origem muda sem o destino mudar, e o caminho continua começando numa
    /// célula que o objeto já não ocupa.
    ///
    /// POR QUE NAO BASTA RevalidatePath(false): retorna imediatamente quando
    /// m_isPathDirty == false (HasCurrentPathChanged devolve false na primeira linha).
    ///
    /// POR QUE NUNCA DEIXAR NULL: GetPath devolve null em cinco situações (névoa, sem
    /// plataforma, destino sem asteroide visível, camada exigida ausente, sem rota). E o
    /// vanilla lê CurrentPath sem checar em três pontos: FindInterceptPoint,
    /// HasCurrentPathChanged e ClusterMapLargeImpactor.Setup. Se o recomputo falhar,
    /// restauramos o caminho anterior: errado, mas vivo.
    /// </summary>
    internal static class ClusterPathTools
    {
        private static readonly FieldInfo CachedPath =
            AccessTools.Field(typeof(ClusterTraveler), "m_cachedPath");

        public static bool Available { get { return CachedPath != null; } }

        /// <summary>
        /// Descarta o cache e recomputa pela posição atual.
        /// Devolve o novo caminho, ou o anterior se o recomputo falhar. Nunca deixa o campo null.
        /// </summary>
        public static List<AxialI> Recompute(ClusterTraveler trav)
        {
            if (trav == null || CachedPath == null) return null;

            List<AxialI> previous = CachedPath.GetValue(trav) as List<AxialI>;

            CachedPath.SetValue(trav, null);
            List<AxialI> path = trav.CurrentPath;

            if (path == null)
            {
                CachedPath.SetValue(trav, previous != null ? (object)previous : new List<AxialI>());
                return previous;
            }
            return path;
        }

        /// <summary>
        /// Garante que m_cachedPath não seja null. O próprio vanilla escreve null ali
        /// dentro de RevalidatePath, então isto roda depois de toda chamada.
        /// </summary>
        public static void EnsureNotNull(ClusterTraveler trav)
        {
            if (trav == null || CachedPath == null) return;
            if (CachedPath.GetValue(trav) == null) CachedPath.SetValue(trav, new List<AxialI>());
        }
    }
}