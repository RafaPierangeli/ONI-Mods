using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// Depois de todo RevalidatePath, m_cachedPath nunca fica null.
    ///
    /// O vanilla escreve null ali quando GetPath falha:
    ///     this.m_cachedPath = cachedPath;      // cachedPath == null
    /// E três consumidores leem o campo sem checar. Com lista vazia, .Count e foreach
    /// funcionam e o pior caso vira "sem rota", que é o significado que o null tentava dar.
    /// </summary>
    [HarmonyPatch(typeof(ClusterTraveler), "RevalidatePath")]
    internal static class ClusterTraveler_RevalidatePath_Patch
    {
        public static void Postfix(ClusterTraveler __instance)
        {
            ClusterPathTools.EnsureNotNull(__instance);
        }
    }
}