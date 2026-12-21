// using System;
// using System.Collections.Generic;
// using HarmonyLib;
// using ProcGenGame;
// using UnityEngine;

// namespace StarMapExpanded
// {
//     /// <summary>
//     /// Tudo que roda no LOAD do save: saneamento de orfaos e a opcao de debug.
//     /// </summary>
//     internal static class Sun_LoadPatches { }

//     /// <summary>
//     /// Remove de poiPlacements qualquer entrada cujo prefab nao exista mais.
//     ///
//     /// Sem isto, desinstalar o mod (ou qualquer outro mod de POI) mata o load:
//     /// Util.KInstantiate faz original.GetComponent&lt;RectTransform&gt;() ANTES de
//     /// qualquer null check, e Assets.GetPrefab de um id inexistente devolve null.
//     /// Resultado: NullReferenceException dentro de PopulatePOIsFromWorldGen.
//     ///
//     /// Com isto o crash vira degradacao silenciosa, com log.
//     /// </summary>
//     [HarmonyPatch(typeof(ClusterPOIManager), nameof(ClusterPOIManager.PopulatePOIsFromWorldGen))]
//     internal static class ClusterPOIManager_OrphanGuard_Patch
//     {
//         public static void Prefix(Cluster clusterLayout)
//         {
//             try
//             {
//                 Dictionary<AxialI, string> placements = clusterLayout?.poiPlacements;
//                 if (placements == null || placements.Count == 0) return;

//                 List<AxialI> orfaos = null;
//                 foreach (KeyValuePair<AxialI, string> kv in placements)
//                 {
//                     if (string.IsNullOrEmpty(kv.Value)) { (orfaos ??= new List<AxialI>()).Add(kv.Key); continue; }
//                     if (Assets.GetPrefab(kv.Value) == null)
//                         (orfaos ??= new List<AxialI>()).Add(kv.Key);
//                 }

//                 if (orfaos == null) return;

//                 for (int i = 0; i < orfaos.Count; i++) placements.Remove(orfaos[i]);

//                 Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
//                     + "[SUN] removidas " + orfaos.Count + " entradas POI sem prefab.");
//             }
//             catch (Exception e)
//             {
//                 Debug.LogError(StarMapExpandedMod.LOG_PREFIX + "[SUN] falha no guard de orfaos: " + e);
//             }
//         }
//     }
// }