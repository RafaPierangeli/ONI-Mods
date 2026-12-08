// using System.Collections.Generic;
// using HarmonyLib;

// namespace StarMapExpanded
// {
//     /// <summary>
//     /// Rede de segurança contra o crash no lançamento.
//     ///
//     /// ClusterTraveler.AdvancePathOneStep faz CurrentPath[0] SEM checar null nem Count.
//     /// Clustercraft.Launch chama esse método sem tratar retorno. Se o recálculo falhar
//     /// (destino fora de alcance depois de o planeta andar), o índice lança exceção.
//     ///
//     /// Devolver false é o mesmo contrato que o método usa quando o caminho está
//     /// bloqueado: "não avancei". Sem exceção, sem mudança de comportamento normal —
//     /// em operação sadia o caminho nunca está vazio nesse ponto.
//     /// </summary>
//     [HarmonyPatch(typeof(ClusterTraveler), "AdvancePathOneStep")]
//     internal static class ClusterTraveler_AdvancePathOneStep_Patch
//     {
//         public static bool Prefix(ClusterTraveler __instance, ref bool __result)
//         {
//             if (__instance == null) return true;
//             if (__instance.GetComponent<Clustercraft>() == null) return true;   // só foguetes

//             List<AxialI> path = __instance.CurrentPath;
//             if (path != null && path.Count > 0) return true;

//             __result = false;

//             if (OrbitMotor.Diagnostics)
//             {
//                 UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX + "[GUARD] "
//                     + "AdvancePathOneStep sem caminho válido (loc="
//                     + __instance.CurrentLocation.R + "," + __instance.CurrentLocation.Q
//                     + "). Voo não avançou.");
//             }
//             return false;
//         }
//     }
// }