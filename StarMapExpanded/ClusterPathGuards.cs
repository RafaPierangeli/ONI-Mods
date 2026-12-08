using System.Collections.Generic;
using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// RevalidatePath nunca deixa m_cachedPath null.
    /// O vanilla escreve null ali quando GetPath falha, e três consumidores leem sem checar.
    /// Com lista vazia, .Count e foreach funcionam e o pior caso vira "sem rota", que é
    /// exatamente o significado que o null tentava dar.
    /// </summary>
    [HarmonyPatch(typeof(ClusterTraveler), "RevalidatePath")]
    internal static class ClusterTraveler_RevalidatePath_Patch
    {
        public static void Postfix(ClusterTraveler __instance)
        {
            ClusterPathTools.EnsureNotNull(__instance);
        }
    }

    /// <summary>
    /// AdvancePathOneStep faz CurrentPath[0] sem checar null nem Count, e Clustercraft.Launch
    /// chama sem tratar retorno. Devolver false é o contrato do próprio método quando o
    /// passo é bloqueado.
    ///
    /// Sem restrição a Clustercraft: pacotes e mísseis usam o mesmo método, e o recomputo
    /// com clearOnFail pode esvaziar o caminho de qualquer um.
    /// </summary>
    [HarmonyPatch(typeof(ClusterTraveler), "AdvancePathOneStep")]
    internal static class ClusterTraveler_AdvancePathOneStep_Patch
    {
        public static bool Prefix(ClusterTraveler __instance, ref bool __result)
        {
            if (__instance == null) return true;

            List<AxialI> path = __instance.CurrentPath;
            if (path != null && path.Count > 0) return true;

            __result = false;

            if (OrbitMotor.Diagnostics)
            {
                AxialI loc = __instance.CurrentLocation;
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[GUARD] AdvancePathOneStep sem caminho válido (loc="
                    + loc.R + "," + loc.Q + "). Voo não avançou.");
            }
            return false;
        }
    }
}