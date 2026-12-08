using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// Invalidação do caminho em cache do ClusterTraveler.
    ///
    /// POR QUE E NECESSARIO: CurrentPath só é recalculado quando o DESTINO muda ou
    /// quando o cache é nulo. A ORIGEM (Location) não entra na condição. Com planetas
    /// em movimento a origem muda sem que o destino mude — e o caminho continua
    /// começando numa célula que o foguete já não ocupa. Sintoma: o foguete queima as
    /// células que o planeta andou e para.
    ///
    /// POR QUE NAO BASTA RevalidatePath(false): ele retorna imediatamente quando
    /// m_isPathDirty == false (HasCurrentPathChanged devolve false na primeira linha).
    /// Sem marcar o campo dirty, é um no-op silencioso.
    ///
    /// POR QUE NAO MARCO m_isPathDirty: anular m_cachedPath é mais direto, não depende
    /// do conteúdo antigo e força o getter a recalcular com a Location atual. Se o
    /// campo sumir numa atualização do jogo, Available == false e nada quebra.
    /// </summary>
    internal static class ClusterPathTools
    {
        private static readonly FieldInfo CachedPath =
            AccessTools.Field(typeof(ClusterTraveler), "m_cachedPath");

        public static bool Available { get { return CachedPath != null; } }

        /// <summary>
        /// Descarta o cache e recalcula pela posição atual.
        /// Devolve o novo caminho, ou null se não foi possível calcular.
        /// </summary>
        public static List<AxialI> InvalidateAndRecompute(ClusterTraveler trav)
        {
            if (trav == null || CachedPath == null) return null;

            CachedPath.SetValue(trav, null);
            return trav.CurrentPath;      // o getter recalcula com Location e destino atuais
        }
    }
}