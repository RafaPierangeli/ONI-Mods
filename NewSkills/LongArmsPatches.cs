// // using System.Collections.Concurrent;
// // using System.Collections.Generic;
// // using HarmonyLib;
// // using UnityEngine;

// // namespace NewSkills
// // {
// //     // v1.3 — invalidação de cache em DUAS frentes:
// //     //
// //     // 1. Troca de save/jogo: Game.Instance muda de referência -> cache zerado
// //     //    (herdado da v1.2, corrige o bug do save antigo).
// //     // 2. Mudança de skills DENTRO da sessão: evento vanilla -1523247426
// //     //    (disparado por MasterSkill/UnmasterSkill/GrantSkill em MinionResume)
// //     //    -> cache zerado. A assinatura é refeita sempre que a instância do
// //     //    Game muda, então nunca fica pendurada num Game morto (bug da v1.0).
// //     //
// //     // Thread-safety herdada da v1.2: cache em ConcurrentDictionary, GetComponent
// //     // somente na main thread; worker threads recebem false conservador (= vanilla)
// //     // até o cache ser populado.
// //     public static class LongArmsState
// //     {
// //         public const int MaxVanillaReach = 3;
// //         public const string PerkId = "LongReachDigging";

// //         private static readonly ConcurrentDictionary<Navigator, bool> perkCache =
// //             new ConcurrentDictionary<Navigator, bool>();
// //         private static Game cacheGame;
// //         private static Game subscribedGame;

// //         public static bool HasPerk(Navigator navigator)
// //         {
// //             Game game = Game.Instance;
// //             if (game == null)
// //                 return false;

// //             // Frente 1: save/jogo novo -> cache novo + assinatura nova.
// //             if (!ReferenceEquals(game, cacheGame))
// //             {
// //                 perkCache.Clear();
// //                 cacheGame = game;
// //                 subscribedGame = null; // força re-assinatura no Game atual
// //             }

// //             EnsureSubscribed(game);

// //             if (perkCache.TryGetValue(navigator, out bool has))
// //                 return has;

// //             // Worker thread sem cache: resposta conservadora = vanilla.
// //             if (!Game.IsOnMainThread())
// //                 return false;

// //             var perk = Db.Get()?.SkillPerks?.Get(PerkId);
// //             if (perk == null)
// //             {
// //                 perkCache[navigator] = false;
// //                 return false;
// //             }

// //             var resume = navigator.GetComponent<MinionResume>();
// //             has = resume != null && resume.HasPerk(perk);
// //             perkCache[navigator] = has;
// //             return has;
// //         }

// //         private static void EnsureSubscribed(Game game)
// //         {
// //             if (ReferenceEquals(subscribedGame, game))
// //                 return;
// //             // Evento vanilla de mudança de skills — mesmo canal que o
// //             // Workable usa para atualizar status items de skill.
// //             game.Subscribe(-1523247426, OnSkillsChanged);
// //             subscribedGame = game;
// //         }

// //         // Frente 2: qualquer master/unmaster/grant de skill na sessão limpa tudo.
// //         private static void OnSkillsChanged(object data)
// //         {
// //             perkCache.Clear();
// //         }
// //     }

// //     public static class LongArmsFilter
// // {
// //     public const int MaxVanillaReachY = 3;
// //     public const int MaxVanillaReachX = 2; // vanilla: ±2. Com extensão: 3.

// //     public static bool InVanillaRange(CellOffset o)
// //     {
// //         return o.y <= MaxVanillaReachY && o.y >= -MaxVanillaReachY
// //             && o.x <= MaxVanillaReachX && o.x >= -MaxVanillaReachX;
// //     }

// //         public static int GetNavigationCostFiltered(
// //             Navigator navigator, int cell, IReadOnlyList<CellOffset> offsets)
// //         {
// //             int cost = -1;
// //             for (int i = 0; i < offsets.Count; i++)
// //             {
// //                 CellOffset o = offsets[i];
// //                 if (!InVanillaRange(o))
// //                     continue;
// //                 int offset_cost = navigator.GetNavigationCost(Grid.OffsetCell(cell, o));
// //                 if (offset_cost != -1 && (cost == -1 || offset_cost < cost))
// //                     cost = offset_cost;
// //             }
// //             return cost;
// //         }

// //         public static bool CanReachFiltered(
// //             Navigator navigator, int cell, IReadOnlyList<CellOffset> offsets)
// //         {
// //             for (int i = 0; i < offsets.Count; i++)
// //             {
// //                 CellOffset o = offsets[i];
// //                 if (!InVanillaRange(o))
// //                     continue;
// //                 if (navigator.CanReach(Grid.OffsetCell(cell, o)))
// //                     return true;
// //             }
// //             return false;
// //         }

// //         public static IReadOnlyList<CellOffset> Filtered(IReadOnlyList<CellOffset> offsets)
// //         {
// //             var list = new List<CellOffset>(offsets.Count);
// //             for (int i = 0; i < offsets.Count; i++)
// //                 if (InVanillaRange(offsets[i]))
// //                     list.Add(offsets[i]);
// //             return list;
// //         }
// //     }

// //     [HarmonyPatch(typeof(Navigator), nameof(Navigator.GetNavigationCost),
// //         new[] { typeof(int), typeof(IReadOnlyList<CellOffset>) })]
// //     public static class Navigator_GetNavigationCost_Patch
// //     {
// //         public static bool Prefix(
// //             Navigator __instance, int cell,
// //             IReadOnlyList<CellOffset> offsets, ref int __result)
// //         {
// //             if (LongArmsState.HasPerk(__instance))
// //                 return true;
// //             __result = LongArmsFilter.GetNavigationCostFiltered(__instance, cell, offsets);
// //             return false;
// //         }
// //     }

// //     [HarmonyPatch(typeof(Navigator), nameof(Navigator.CanReach),
// //         new[] { typeof(int), typeof(IReadOnlyList<CellOffset>) })]
// //     public static class Navigator_CanReach_Patch
// //     {
// //         public static bool Prefix(
// //             Navigator __instance, int cell,
// //             IReadOnlyList<CellOffset> offsets, ref bool __result)
// //         {
// //             if (LongArmsState.HasPerk(__instance))
// //                 return true;
// //             __result = LongArmsFilter.CanReachFiltered(__instance, cell, offsets);
// //             return false;
// //         }
// //     }

// //     [HarmonyPatch(typeof(Navigator), nameof(Navigator.GoTo),
// //         new[] { typeof(KMonoBehaviour), typeof(IReadOnlyList<CellOffset>), typeof(NavTactic) })]
// //     public static class Navigator_GoTo_Patch
// //     {
// //         public static void Prefix(
// //             Navigator __instance, ref IReadOnlyList<CellOffset> offsets)
// //         {
// //             if (offsets == null || LongArmsState.HasPerk(__instance))
// //                 return;
// //             offsets = LongArmsFilter.Filtered(offsets);
// //         }
// //     }
// // }

using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace NewSkills
{
    // v1.4 — cache UNIFICADO: HasPerk delega ao PerkState (chave composta
    // (Navigator, perkId) — corrige a colisão de perks da v4). Elimina a
    // pipeline de cache duplicada (dicionário + Game tracking + assinatura de
    // evento) que existia em duas classes e divergiu silenciosamente.
    //
    // Comportamento idêntico ao da v1.3: worker threads sem cache recebem false
    // conservador sem gravar; main thread popula; troca de Game ou mudança de
    // skills (evento -1523247426) limpa tudo.
    public static class LongArmsState
    {
        public const int MaxVanillaReach = 3;
        public const string PerkId = "LongReachDigging";

        public static bool HasPerk(Navigator navigator)
        {
            return PerkState.HasPerk(navigator, PerkId);
        }
    }

    public static class LongArmsFilter
    {
        public const int MaxVanillaReachY = 3;
        public const int MaxVanillaReachX = 2; // vanilla: ±2. Com extensão: 3.

        public static bool InVanillaRange(CellOffset o)
        {
            return o.y <= MaxVanillaReachY && o.y >= -MaxVanillaReachY
                && o.x <= MaxVanillaReachX && o.x >= -MaxVanillaReachX;
        }

        public static int GetNavigationCostFiltered(
            Navigator navigator, int cell, IReadOnlyList<CellOffset> offsets)
        {
            int cost = -1;
            for (int i = 0; i < offsets.Count; i++)
            {
                CellOffset o = offsets[i];
                if (!InVanillaRange(o))
                    continue;
                int offset_cost = navigator.GetNavigationCost(Grid.OffsetCell(cell, o));
                if (offset_cost != -1 && (cost == -1 || offset_cost < cost))
                    cost = offset_cost;
            }
            return cost;
        }

        public static bool CanReachFiltered(
            Navigator navigator, int cell, IReadOnlyList<CellOffset> offsets)
        {
            for (int i = 0; i < offsets.Count; i++)
            {
                CellOffset o = offsets[i];
                if (!InVanillaRange(o))
                    continue;
                if (navigator.CanReach(Grid.OffsetCell(cell, o)))
                    return true;
            }
            return false;
        }

        public static IReadOnlyList<CellOffset> Filtered(IReadOnlyList<CellOffset> offsets)
        {
            var list = new List<CellOffset>(offsets.Count);
            for (int i = 0; i < offsets.Count; i++)
                if (InVanillaRange(offsets[i]))
                    list.Add(offsets[i]);
            return list;
        }
    }

    [HarmonyPatch(typeof(Navigator), nameof(Navigator.GetNavigationCost),
        new[] { typeof(int), typeof(IReadOnlyList<CellOffset>) })]
    public static class Navigator_GetNavigationCost_Patch
    {
        public static bool Prefix(
            Navigator __instance, int cell,
            IReadOnlyList<CellOffset> offsets, ref int __result)
        {
            if (LongArmsState.HasPerk(__instance))
                return true;
            __result = LongArmsFilter.GetNavigationCostFiltered(__instance, cell, offsets);
            return false;
        }
    }

    [HarmonyPatch(typeof(Navigator), nameof(Navigator.CanReach),
        new[] { typeof(int), typeof(IReadOnlyList<CellOffset>) })]
    public static class Navigator_CanReach_Patch
    {
        public static bool Prefix(
            Navigator __instance, int cell,
            IReadOnlyList<CellOffset> offsets, ref bool __result)
        {
            if (LongArmsState.HasPerk(__instance))
                return true;
            __result = LongArmsFilter.CanReachFiltered(__instance, cell, offsets);
            return false;
        }
    }

    [HarmonyPatch(typeof(Navigator), nameof(Navigator.GoTo),
        new[] { typeof(KMonoBehaviour), typeof(IReadOnlyList<CellOffset>), typeof(NavTactic) })]
    public static class Navigator_GoTo_Patch
    {
        public static void Prefix(
            Navigator __instance, ref IReadOnlyList<CellOffset> offsets)
        {
            if (offsets == null || LongArmsState.HasPerk(__instance))
                return;
            offsets = LongArmsFilter.Filtered(offsets);
        }
    }
}





// using System.Collections.Generic;
// using HarmonyLib;
// using UnityEngine;

// namespace NewSkills
// {
//     // v1.4-U59 — LongArmsState e LongArmsFilter IDÊNTICOS à v1.4 (U60).
//     // Única diferença: as ASSINATURAS dos patches. A U59 usa CellOffset[]
//     // onde a U60 usa IReadOnlyList<CellOffset>:
//     //   - CanReach(int, CellOffset[]): U59 só tem esta (U60 só a lista)
//     //   - GetNavigationCost: U59 tem as DUAS — patcheamos as duas para
//     //     cobertura idêntica à U60 (o chore path chama a que corresponder
//     //     ao tipo devolvido por Workable.GetOffsets nesta build)
//     //   - GoTo(KMonoBehaviour, CellOffset[], NavTactic): array, ref — e a U59
//     //     atribui this.targetOffsets = offsets diretamente, então o array
//     //     filtrado substituído é exatamente o que o jogo usa
//     public static class LongArmsState
//     {
//         public const int MaxVanillaReach = 3;
//         public const string PerkId = "LongReachDigging";

//         public static bool HasPerk(Navigator navigator)
//         {
//             return PerkState.HasPerk(navigator, PerkId);
//         }
//     }

//     public static class LongArmsFilter
//     {
//         public const int MaxVanillaReachY = 3;
//         public const int MaxVanillaReachX = 2; // vanilla: ±2. Com extensão: 3.

//         public static bool InVanillaRange(CellOffset o)
//         {
//             return o.y <= MaxVanillaReachY && o.y >= -MaxVanillaReachY
//                 && o.x <= MaxVanillaReachX && o.x >= -MaxVanillaReachX;
//         }

//         public static int GetNavigationCostFiltered(
//             Navigator navigator, int cell, IReadOnlyList<CellOffset> offsets)
//         {
//             int cost = -1;
//             for (int i = 0; i < offsets.Count; i++)
//             {
//                 CellOffset o = offsets[i];
//                 if (!InVanillaRange(o))
//                     continue;
//                 int offset_cost = navigator.GetNavigationCost(Grid.OffsetCell(cell, o));
//                 if (offset_cost != -1 && (cost == -1 || offset_cost < cost))
//                     cost = offset_cost;
//             }
//             return cost;
//         }

//         public static bool CanReachFiltered(
//             Navigator navigator, int cell, IReadOnlyList<CellOffset> offsets)
//         {
//             for (int i = 0; i < offsets.Count; i++)
//             {
//                 CellOffset o = offsets[i];
//                 if (!InVanillaRange(o))
//                     continue;
//                 if (navigator.CanReach(Grid.OffsetCell(cell, o)))
//                     return true;
//             }
//             return false;
//         }

//         public static IReadOnlyList<CellOffset> Filtered(IReadOnlyList<CellOffset> offsets)
//         {
//             var list = new List<CellOffset>(offsets.Count);
//             for (int i = 0; i < offsets.Count; i++)
//                 if (InVanillaRange(offsets[i]))
//                     list.Add(offsets[i]);
//             return list;
//         }

//         // U59: variante para o GoTo com ref de array (array não converte
//         // implicitamente para IReadOnlyList na direção de escrita do ref).
//         public static CellOffset[] FilteredArray(CellOffset[] offsets)
//         {
//             var list = new List<CellOffset>(offsets.Length);
//             for (int i = 0; i < offsets.Length; i++)
//                 if (InVanillaRange(offsets[i]))
//                     list.Add(offsets[i]);
//             return list.ToArray();
//         }
//     }

//     // ---------------- Patches (assinaturas U59) ----------------

//     [HarmonyPatch(typeof(Navigator), nameof(Navigator.CanReach),
//         new[] { typeof(int), typeof(CellOffset[]) })]
//     public static class Navigator_CanReach_Patch
//     {
//         public static bool Prefix(
//             Navigator __instance, int cell,
//             CellOffset[] offsets, ref bool __result)
//         {
//             if (LongArmsState.HasPerk(__instance))
//                 return true;
//             __result = LongArmsFilter.CanReachFiltered(__instance, cell, offsets);
//             return false;
//         }
//     }

//     // U59 tem as DUAS sobrecargas de GetNavigationCost — patch nas duas,
//     // para o mesmo comportamento validado da U60 (onde só existe a lista).
//     // Sem o patch do array, o chore path com GetOffsets=array passaria
//     // sem filtro e liberaria o dig estendido para TODOS.
//     [HarmonyPatch(typeof(Navigator), nameof(Navigator.GetNavigationCost),
//         new[] { typeof(int), typeof(CellOffset[]) })]
//     public static class Navigator_GetNavigationCost_Array_Patch
//     {
//         public static bool Prefix(
//             Navigator __instance, int cell,
//             CellOffset[] offsets, ref int __result)
//         {
//             if (LongArmsState.HasPerk(__instance))
//                 return true;
//             __result = LongArmsFilter.GetNavigationCostFiltered(__instance, cell, offsets);
//             return false;
//         }
//     }

//     [HarmonyPatch(typeof(Navigator), nameof(Navigator.GetNavigationCost),
//         new[] { typeof(int), typeof(IReadOnlyList<CellOffset>) })]
//     public static class Navigator_GetNavigationCost_List_Patch
//     {
//         public static bool Prefix(
//             Navigator __instance, int cell,
//             IReadOnlyList<CellOffset> offsets, ref int __result)
//         {
//             if (LongArmsState.HasPerk(__instance))
//                 return true;
//             __result = LongArmsFilter.GetNavigationCostFiltered(__instance, cell, offsets);
//             return false;
//         }
//     }

//     [HarmonyPatch(typeof(Navigator), nameof(Navigator.GoTo),
//         new[] { typeof(KMonoBehaviour), typeof(CellOffset[]), typeof(NavTactic) })]
//     public static class Navigator_GoTo_Patch
//     {
//         public static void Prefix(
//             Navigator __instance, ref CellOffset[] offsets)
//         {
//             if (offsets == null || LongArmsState.HasPerk(__instance))
//                 return;
//             offsets = LongArmsFilter.FilteredArray(offsets);
//         }
//     }
// }