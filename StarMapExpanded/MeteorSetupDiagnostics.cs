// using System.Collections.Generic;
// using HarmonyLib;

// namespace StarMapExpanded
// {
//     /// <summary>
//     /// Instrumentação TEMPORÁRIA: registra toda chamada a ClusterMapMeteorShower.Setup.
//     ///
//     /// Motivo: a queda adiantada só pode vir de alguém gravando um ArrivalTime menor que o
//     /// original. Esta é a única porta para isso. Quem aparece aqui é o culpado — nós (Resolve
//     /// ou Arm) ou o vanilla.
//     ///
//     /// Remover assim que o caso estiver identificado.
//     /// </summary>
//     [HarmonyPatch(typeof(ClusterMapMeteorShower.Instance), "Setup")]
//     internal static class MeteorSetupDiagnostics
//     {
//         private static readonly Dictionary<int, int> calls = new Dictionary<int, int>(8);

//         public static void Postfix(ClusterMapMeteorShower.Instance __instance,
//                                    int destinationWorldID, float arrivalTime)
//         {
//             if (__instance == null || __instance.gameObject == null) return;

//             int id = __instance.gameObject.GetInstanceID();
//             int n;
//             calls.TryGetValue(id, out n);
//             calls[id] = ++n;

//             // Só as primeiras chamadas de cada chuva: depois disso o padrão já está claro.
//             if (n > 4) return;

//             float cycleNow = GameUtil.GetCurrentTimeInCycles() * 600f;
//             float clockNow = (GameClock.Instance != null) ? GameClock.Instance.GetTime() : -1f;

//             int pathCount = -1;
//             float speed = 0f;
//             ClusterTraveler trav = __instance.GetComponent<ClusterTraveler>();
//             if (trav != null)
//             {
//                 List<AxialI> p = trav.CurrentPath;
//                 pathCount = (p != null) ? p.Count : -1;
//             }
//             speed = __instance.GetSpeed();

//             UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX + "[SETUP#" + n + "] "
//                 + __instance.gameObject.GetProperName()
//                 + " world=" + destinationWorldID
//                 + " arrival=" + arrivalTime.ToString("0")
//                 + " | ciclo=" + cycleNow.ToString("0") + " clock=" + clockNow.ToString("0")
//                 + " | prazoCiclo=" + (arrivalTime - cycleNow).ToString("0")
//                 + " prazoClock=" + (arrivalTime - clockNow).ToString("0")
//                 + " | path=" + pathCount + " speed=" + speed.ToString("0.00"));
//         }

//         public static void Reset()
//         {
//             calls.Clear();
//         }
//     }
// }