// using System;
// using System.Collections.Generic;
// using System.Threading;
// using HarmonyLib;
// using UnityEngine;

// namespace DecorEssentials
// {
//     // ===== 1) Invalida o cache quando a decoração muda =====
//     [HarmonyPatch(typeof(DecorProvider))]
//     public static class DecorProvider_InvalidateCache_Patch
//     {
//         private static readonly System.Reflection.FieldInfo cellsField =
//             AccessTools.Field(typeof(DecorProvider), "cells");
//         private static readonly System.Reflection.FieldInfo cellCountField =
//             AccessTools.Field(typeof(DecorProvider), "cellCount");

//         private static void Invalidate(DecorProvider __instance)
//         {
//             // Referência direta aos campos estáticos (sem "var g =")
//             if (GameUtil_GetDecorAtCell_HardMode_Patch.hardDecor == null)
//                 return;

//             int[] cells = (int[])cellsField.GetValue(__instance);
//             int cellCount = (int)cellCountField.GetValue(__instance);
//             if (cells == null || cellCount <= 0)
//                 return;

//             for (int i = 0; i < cellCount; i++)
//             {
//                 int cell = cells[i];
//                 if (cell >= 0 && cell < GameUtil_GetDecorAtCell_HardMode_Patch.invalid.Length)
//                     GameUtil_GetDecorAtCell_HardMode_Patch.invalid[cell] = true;
//             }
//         }

//         [HarmonyPatch("AddDecor")]
//         [HarmonyPostfix]
//         static void AddPostfix(DecorProvider __instance) => Invalidate(__instance);

//         [HarmonyPatch("RemoveDecor")]
//         [HarmonyPostfix]
//         static void RemovePostfix(DecorProvider __instance) => Invalidate(__instance);
//     }

//     // ===== 2) Lê o cache no GetDecorAtCell (sem consultar o partitioner) =====
//     [HarmonyPatch(typeof(GameUtil), nameof(GameUtil.GetDecorAtCell),
//         new Type[] { typeof(int), typeof(bool) })]
//     public static class GameUtil_GetDecorAtCell_HardMode_Patch
//     {
//         public static float[] hardDecor;
//         public static bool[] invalid;
//         private static bool initialized = false;
//         private static int mainThreadId = -1;

//         public static void Init()
//         {
//             mainThreadId = Thread.CurrentThread.ManagedThreadId;
//         }

//         private class Accumulator
//         {
//             public float TotalNegatives;
//             public float TotalNoPrefab;
//             public Dictionary<Tag, float> BestPositive = new Dictionary<Tag, float>();
//             public HashSet<int> SeenProviders = new HashSet<int>();
//         }

//         private static void EnsureInit()
//         {
//             if (initialized) return;
//             hardDecor = new float[Grid.Decor.Length];
//             invalid = new bool[Grid.Decor.Length];
//             for (int i = 0; i < invalid.Length; i++) invalid[i] = true;
//             initialized = true;
//         }

//         private static void Postfix(int cell, bool includeLightDecor, ref float __result)
//         {
//             if (!ConfigsClass.Configs.EnableHardMode) return;
//             if (Grid.Solid[cell]) return;
//             EnsureInit();

//             // Só a MAIN thread recalcula (partitioner não é thread-safe)
//             if (Thread.CurrentThread.ManagedThreadId == mainThreadId && invalid[cell])
//             {
//                 try
//                 {
//                     hardDecor[cell] = CalculateDedupedDecor(cell);
//                 }
//                 catch
//                 {
//                     // partitioner sendo mutado (ex: spawn) → usa valor original
//                     hardDecor[cell] = Grid.Decor[cell];
//                 }
//                 invalid[cell] = false;
//             }

//             __result = hardDecor[cell];
//             if (includeLightDecor)
//                 __result += DecorProvider.GetLightDecorBonus(cell);
//         }

//         private static float CalculateDedupedDecor(int cell)
//         {
//             Grid.CellToXY(cell, out int x, out int y);
//             var ctx = new Accumulator();

//             GameScenePartitioner.Instance.ReadonlyVisitEntries(
//                 x, y, 1, 1,
//                 GameScenePartitioner.Instance.decorProviderLayer,
//                 delegate (object obj, Accumulator acc)
//                 {
//                     GameObject go = obj as GameObject;
//                     if (go == null) return Util.IterationInstruction.Continue;

//                     DecorProvider provider = go.GetComponent<DecorProvider>();
//                     if (provider == null) return Util.IterationInstruction.Continue;

//                     int id = provider.GetInstanceID();
//                     if (!acc.SeenProviders.Add(id)) return Util.IterationInstruction.Continue;

//                     float contribution = provider.GetDecorForCell(cell);
//                     if (contribution == 0f) return Util.IterationInstruction.Continue;

//                     if (contribution < 0f)
//                     {
//                         acc.TotalNegatives += contribution;
//                         return Util.IterationInstruction.Continue;
//                     }

//                     KPrefabID kprefab = provider.GetComponent<KPrefabID>();
//                     Tag tag = (kprefab != null) ? kprefab.PrefabTag : Tag.Invalid;

//                     if (tag == Tag.Invalid)
//                     {
//                         acc.TotalNoPrefab += contribution;
//                         return Util.IterationInstruction.Continue;
//                     }

//                     if (acc.BestPositive.TryGetValue(tag, out float current))
//                     {
//                         if (contribution > current) acc.BestPositive[tag] = contribution;
//                     }
//                     else acc.BestPositive[tag] = contribution;

//                     return Util.IterationInstruction.Continue;
//                 },
//                 ctx);

//             float total = ctx.TotalNegatives + ctx.TotalNoPrefab;
//             foreach (var kv in ctx.BestPositive) total += kv.Value;
//             return total;
//         }
//     }



//     [HarmonyPatch(typeof(DecorProvider), nameof(DecorProvider.GetDecorForCell))]
// public static class DecorProvider_GetDecorForCell_HardMode_Patch
// {
    

//     internal static bool Suspend = false; // leitura em massa (monitor) não deduplica aqui
//     private static bool computing = false; // anti-recursão

//     private static void Postfix(DecorProvider __instance, int cell, ref float __result)
//     {
//         if (Suspend || computing)
//             return;
//         if (!ConfigsClass.Configs.EnableHardMode)
//             return;
            
//         if (__result <= 0f)
//             return; // zero ou negativo: comportamento original do jogo

//         KPrefabID kprefab = __instance.GetComponent<KPrefabID>();
//         if (kprefab == null || kprefab.PrefabTag == Tag.Invalid)
//             return;

//         Tag myTag = kprefab.PrefabTag;

//         computing = true;
//         try
//         {
//             var providers = new List<DecorProvider>();
//             GameScenePartitioner.Instance.TriggerEvent(
//                 cell, GameScenePartitioner.Instance.decorProviderLayer, providers);

//             float best = __result;
//             int bestId = __instance.GetInstanceID();

//             foreach (var p in providers)
//             {
//                 if (p == null || p == __instance)
//                     continue;
//                 KPrefabID pk = p.GetComponent<KPrefabID>();
//                 if (pk == null || pk.PrefabTag != myTag)
//                     continue;

//                 float v = p.GetDecorForCell(cell); // computing=true → retorna original
//                 if (v <= 0f)
//                     continue;

//                 if (v > best)
//                 {
//                     best = v;
//                     bestId = p.GetInstanceID();
//                 }
//                 else if (v == best && p.GetInstanceID() < bestId)
//                 {
//                     bestId = p.GetInstanceID(); // desempate determinístico
//                 }
//             }

//             if (__instance.GetInstanceID() != bestId)
//                 __result = 0f; // duplicado → some da lista do card
//         }
//         finally
//         {
//             computing = false;
//         }
//     }
// }
// }

//v2

// using System;
// using System.Collections.Generic;
// using System.Reflection;
// using System.Threading;
// using HarmonyLib;
// using UnityEngine;

// namespace DecorEssentials
// {
//     [HarmonyPatch(typeof(ElementLoader))]
// 	[HarmonyPatch("Load")]
// 	public static class Abissality_Patch
// 	{
// 		public static void Postfix()
// 		{
// 			Element element = ElementLoader.FindElementByName("SuperInsulator");
// 			element.thermalConductivity = 0f;
//             Element element2 = ElementLoader.FindElementByName("Katairite");
//             Element element3 = ElementLoader.FindElementByHash(SimHashes.SedimentaryRock);
// 			element2.thermalConductivity = 0f;
// 			element2.oreTags = element3.oreTags;
// 		}
// 	}
//     // ===== 1) Invalida o cache quando a decoracao muda =====
//     [HarmonyPatch(typeof(DecorProvider))]
//     public static class DecorProvider_InvalidateCache_Patch
//     {
//         private static readonly FieldInfo cellsField =
//             AccessTools.Field(typeof(DecorProvider), "cells");
//         private static readonly FieldInfo cellCountField =
//             AccessTools.Field(typeof(DecorProvider), "cellCount");

//         private static void Invalidate(DecorProvider __instance)
//         {
//             var cfg = ConfigsClass.Configs;
//             if (cfg == null || !cfg.EnableHardMode)
//                 return;

//             bool[] invalid = GameUtil_GetDecorAtCell_HardMode_Patch.invalid;
//             if (invalid == null || cellsField == null || cellCountField == null)
//                 return;

//             int[] cells = (int[])cellsField.GetValue(__instance);
//             int cellCount = (int)cellCountField.GetValue(__instance);
//             if (cells == null || cellCount <= 0)
//                 return;

//             int limit = invalid.Length;
//             for (int i = 0; i < cellCount; i++)
//             {
//                 int cell = cells[i];
//                 if (cell >= 0 && cell < limit)
//                     invalid[cell] = true;
//             }
//         }

//         [HarmonyPatch("AddDecor")]
//         [HarmonyPostfix]
//         private static void AddPostfix(DecorProvider __instance) { Invalidate(__instance); }

//         [HarmonyPatch("RemoveDecor")]
//         [HarmonyPostfix]
//         private static void RemovePostfix(DecorProvider __instance) { Invalidate(__instance); }
//     }

//     // ===== 2) Cache deduplicado lido por GetDecorAtCell =====
//     [HarmonyPatch(typeof(GameUtil), nameof(GameUtil.GetDecorAtCell),
//         new Type[] { typeof(int), typeof(bool) })]
//     public static class GameUtil_GetDecorAtCell_HardMode_Patch
//     {
//         internal static float[] hardDecor;
//         internal static bool[] invalid;
//         private static int mainThreadId = -1;

//         public static void Init()
//         {
//             mainThreadId = Thread.CurrentThread.ManagedThreadId;
//         }

//         // Chamar no load do mundo: limpa cache e reafirma a thread.
//         public static void Reset()
//         {
//             hardDecor = null;
//             invalid = null;
//             accumulator.Clear();
//             mainThreadId = Thread.CurrentThread.ManagedThreadId;
//         }

//         private static void Ensure()
//         {
//             int n = Grid.Decor.Length;
//             if (hardDecor != null && hardDecor.Length == n && invalid != null)
//                 return;

//             hardDecor = new float[n];
//             invalid = new bool[n];
//             for (int i = 0; i < n; i++) invalid[i] = true;
//             accumulator.Clear();
//         }

//         private static void Postfix(int cell, bool includeLightDecor, ref float __result)
//         {
//             var cfg = ConfigsClass.Configs;
//             if (cfg == null || !cfg.EnableHardMode)
//                 return;
//             if (!Grid.IsValidCell(cell) || Grid.Solid[cell])
//                 return;

//             Ensure();

//             if (cell < 0 || cell >= hardDecor.Length)
//                 return; // mundo mudou: vanilla assume

//             if (Thread.CurrentThread.ManagedThreadId != mainThreadId)
//             {
//                 // Sem cache confiavel fora da main thread:
//                 // devolve o valor do jogo, nunca zero.
//                 __result = Grid.Decor[cell];
//                 if (includeLightDecor)
//                     __result += DecorProvider.GetLightDecorBonus(cell);
//                 return;
//             }

//             if (invalid[cell])
//             {
//                 bool ok;
//                 try
//                 {
//                     hardDecor[cell] = CalculateDedupedDecor(cell);
//                     ok = true;
//                 }
//                 catch
//                 {
//                     ok = false; // partitioner mutando (spawn)
//                 }

//                 invalid[cell] = !ok; // falhou: tenta de novo na proxima

//                 if (!ok)
//                 {
//                     __result = Grid.Decor[cell];
//                     if (includeLightDecor)
//                         __result += DecorProvider.GetLightDecorBonus(cell);
//                     return;
//                 }
//             }

//             __result = hardDecor[cell];
//             if (includeLightDecor)
//                 __result += DecorProvider.GetLightDecorBonus(cell);
//         }

//         private sealed class Accumulator
//         {
//             public int Cell;
//             public float Negatives;
//             public float NoPrefab;
//             public readonly Dictionary<Tag, float> BestPositive = new Dictionary<Tag, float>();
//             public readonly HashSet<int> Seen = new HashSet<int>();

//             public void Clear()
//             {
//                 Cell = -1;
//                 Negatives = 0f;
//                 NoPrefab = 0f;
//                 BestPositive.Clear();
//                 Seen.Clear();
//             }
//         }

//         private static readonly Accumulator accumulator = new Accumulator();

//         // Delegate em cache: evita alocar closure a cada celula.
//         private static readonly Func<object, Accumulator, Util.IterationInstruction> visitEntry =
//             VisitEntry;

//         private static float CalculateDedupedDecor(int cell)
//         {
//             accumulator.Clear();
//             accumulator.Cell = cell;

//             Grid.CellToXY(cell, out int x, out int y);

//             // Desacopla do patch de listagem: aqui queremos o valor bruto
//             // de cada provider, sem TriggerEvent nem List por chamada.
//             bool previous = DecorProvider_GetDecorForCell_HardMode_Patch.Suspend;
//             DecorProvider_GetDecorForCell_HardMode_Patch.Suspend = true;
//             try
//             {
//                 GameScenePartitioner.Instance.ReadonlyVisitEntries(
//                     x, y, 1, 1,
//                     GameScenePartitioner.Instance.decorProviderLayer,
//                     visitEntry,
//                     accumulator);
//             }
//             finally
//             {
//                 DecorProvider_GetDecorForCell_HardMode_Patch.Suspend = previous;
//             }

//             float total = accumulator.Negatives + accumulator.NoPrefab;
//             foreach (var kv in accumulator.BestPositive)
//                 total += kv.Value;

//             return total;
//         }

//         private static Util.IterationInstruction VisitEntry(object obj, Accumulator acc)
//         {
//             GameObject go = obj as GameObject;
//             if (go == null) return Util.IterationInstruction.Continue;

//             DecorProvider provider = go.GetComponent<DecorProvider>();
//             if (provider == null) return Util.IterationInstruction.Continue;

//             if (!acc.Seen.Add(provider.GetInstanceID()))
//                 return Util.IterationInstruction.Continue;

//             float contribution = provider.GetDecorForCell(acc.Cell);
//             if (contribution == 0f) return Util.IterationInstruction.Continue;

//             if (contribution < 0f)
//             {
//                 acc.Negatives += contribution;
//                 return Util.IterationInstruction.Continue;
//             }

//             KPrefabID kprefab = provider.GetComponent<KPrefabID>();
//             Tag tag = (kprefab != null) ? kprefab.PrefabTag : Tag.Invalid;

//             if (tag == Tag.Invalid)
//             {
//                 acc.NoPrefab += contribution;
//                 return Util.IterationInstruction.Continue;
//             }

//             if (acc.BestPositive.TryGetValue(tag, out float current))
//             {
//                 if (contribution > current) acc.BestPositive[tag] = contribution;
//             }
//             else
//             {
//                 acc.BestPositive[tag] = contribution;
//             }

//             return Util.IterationInstruction.Continue;
//         }
//     }

//     // ===== 3) Listagem: esconde duplicados do card =====
//     [HarmonyPatch(typeof(DecorProvider), nameof(DecorProvider.GetDecorForCell))]
//     public static class DecorProvider_GetDecorForCell_HardMode_Patch
//     {
//         internal static bool Suspend;
//         private static bool computing;

//         // Lista reutilizada: zero alocacao por chamada.
//         private static readonly List<DecorProvider> providers = new List<DecorProvider>(32);

//         private static void Postfix(DecorProvider __instance, int cell, ref float __result)
//         {
//             if (Suspend || computing)
//                 return;

//             var cfg = ConfigsClass.Configs;
//             if (cfg == null || !cfg.EnableHardMode)
//                 return;

//             if (__result <= 0f)
//                 return;

//             KPrefabID kprefab = __instance.GetComponent<KPrefabID>();
//             if (kprefab == null || kprefab.PrefabTag == Tag.Invalid)
//                 return;

//             Tag myTag = kprefab.PrefabTag;
//             int myId = __instance.GetInstanceID();

//             computing = true;
//             try
//             {
//                 providers.Clear();
//                 GameScenePartitioner.Instance.TriggerEvent(
//                     cell, GameScenePartitioner.Instance.decorProviderLayer, providers);

//                 float best = __result;
//                 int bestId = myId;

//                 for (int i = 0; i < providers.Count; i++)
//                 {
//                     DecorProvider p = providers[i];
//                     if (p == null || ReferenceEquals(p, __instance))
//                         continue;

//                     KPrefabID pk = p.GetComponent<KPrefabID>();
//                     if (pk == null || pk.PrefabTag != myTag)
//                         continue;

//                     float v = p.GetDecorForCell(cell); // computing=true -> valor bruto
//                     if (v <= 0f)
//                         continue;

//                     if (v > best)
//                     {
//                         best = v;
//                         bestId = p.GetInstanceID();
//                     }
//                     else if (v == best && p.GetInstanceID() < bestId)
//                     {
//                         bestId = p.GetInstanceID();
//                     }
//                 }

//                 if (myId != bestId)
//                     __result = 0f;
//             }
//             finally
//             {
//                 providers.Clear();
//                 computing = false;
//             }
//         }
//     }
    
// }


//v3

// using System;
// using System.Collections.Generic;
// using System.Reflection;
// using System.Threading;
// using HarmonyLib;
// using UnityEngine;

// namespace DecorEssentials
// {
//     // ===== 1) Invalida o cache quando a decoracao muda =====
//     [HarmonyPatch(typeof(DecorProvider))]
//     public static class DecorProvider_InvalidateCache_Patch
//     {
//         private static readonly FieldInfo cellsField =
//             AccessTools.Field(typeof(DecorProvider), "cells");
//         private static readonly FieldInfo cellCountField =
//             AccessTools.Field(typeof(DecorProvider), "cellCount");

//         private static void Invalidate(DecorProvider __instance)
//         {
//             var cfg = ConfigsClass.Configs;
//             if (cfg == null || !cfg.EnableHardMode)
//                 return;

//             bool[] invalid = GameUtil_GetDecorAtCell_HardMode_Patch.invalid;
//             if (invalid == null || cellsField == null || cellCountField == null)
//                 return;

//             int[] cells = (int[])cellsField.GetValue(__instance);
//             int cellCount = (int)cellCountField.GetValue(__instance);
//             if (cells == null || cellCount <= 0)
//                 return;

//             int limit = invalid.Length;
//             for (int i = 0; i < cellCount; i++)
//             {
//                 int cell = cells[i];
//                 if (cell >= 0 && cell < limit)
//                     invalid[cell] = true;
//             }
//         }

//         [HarmonyPatch("AddDecor")]
//         [HarmonyPostfix]
//         private static void AddPostfix(DecorProvider __instance) { Invalidate(__instance); }

//         [HarmonyPatch("RemoveDecor")]
//         [HarmonyPostfix]
//         private static void RemovePostfix(DecorProvider __instance) { Invalidate(__instance); }
//     }

//     // ===== 2) Cache deduplicado lido por GetDecorAtCell =====
//     [HarmonyPatch(typeof(GameUtil), nameof(GameUtil.GetDecorAtCell),
//         new Type[] { typeof(int), typeof(bool) })]
//     public static class GameUtil_GetDecorAtCell_HardMode_Patch
//     {
//         internal static float[] hardDecor;
//         internal static bool[] invalid;
//         private static int mainThreadId = -1;

//         public static void Init()
//         {
//             mainThreadId = Thread.CurrentThread.ManagedThreadId;
//         }

//         // Chamar no load do mundo: limpa cache e reafirma a thread.
//         public static void Reset()
//         {
//             hardDecor = null;
//             invalid = null;
//             accumulator.Clear();
//             mainThreadId = Thread.CurrentThread.ManagedThreadId;
//         }

//         private static void Ensure()
//         {
//             int n = Grid.Decor.Length;
//             if (hardDecor != null && hardDecor.Length == n && invalid != null)
//                 return;

//             hardDecor = new float[n];
//             invalid = new bool[n];
//             for (int i = 0; i < n; i++) invalid[i] = true;
//             accumulator.Clear();
//         }

//         private static void Postfix(int cell, bool includeLightDecor, ref float __result)
//         {
//             var cfg = ConfigsClass.Configs;
//             if (cfg == null || !cfg.EnableHardMode)
//                 return;
//             if (!Grid.IsValidCell(cell) || Grid.Solid[cell])
//                 return;

//             Ensure();

//             if (cell < 0 || cell >= hardDecor.Length)
//                 return; // mundo mudou: vanilla assume

//             if (Thread.CurrentThread.ManagedThreadId != mainThreadId)
//             {
//                 // Sem cache confiavel fora da main thread:
//                 // devolve o valor do jogo, nunca zero.
//                 __result = Grid.Decor[cell];
//                 if (includeLightDecor)
//                     __result += DecorProvider.GetLightDecorBonus(cell);
//                 return;
//             }

//             if (invalid[cell])
//             {
//                 bool ok;
//                 try
//                 {
//                     hardDecor[cell] = CalculateDedupedDecor(cell);
//                     ok = true;
//                 }
//                 catch
//                 {
//                     ok = false; // partitioner mutando (spawn)
//                 }

//                 invalid[cell] = !ok; // falhou: tenta de novo na proxima

//                 if (!ok)
//                 {
//                     __result = Grid.Decor[cell];
//                     if (includeLightDecor)
//                         __result += DecorProvider.GetLightDecorBonus(cell);
//                     return;
//                 }
//             }

//             __result = hardDecor[cell];
//             if (includeLightDecor)
//                 __result += DecorProvider.GetLightDecorBonus(cell);
//         }

//         private sealed class Accumulator
//         {
//             public int Cell;
//             public float Negatives;
//             public float NoName;
//             public readonly Dictionary<string, float> BestPositive = new Dictionary<string, float>();
//             public readonly HashSet<int> Seen = new HashSet<int>();

//             public void Clear()
//             {
//                 Cell = -1;
//                 Negatives = 0f;
//                 NoName = 0f;
//                 BestPositive.Clear();
//                 Seen.Clear();
//             }
//         }

//         private static readonly Accumulator accumulator = new Accumulator();

//         // Delegate em cache: evita alocar closure a cada celula.
//         private static readonly Func<object, Accumulator, Util.IterationInstruction> visitEntry =
//             VisitEntry;

//         private static float CalculateDedupedDecor(int cell)
// {
//     accumulator.Clear();
//     accumulator.Cell = cell;

//     Grid.CellToXY(cell, out int x, out int y);

//     bool previous = DecorProvider_GetDecorForCell_HardMode_Patch.Suspend;
//     DecorProvider_GetDecorForCell_HardMode_Patch.Suspend = true;
//     try
//     {
//         GameScenePartitioner.Instance.ReadonlyVisitEntries(
//             x, y, 1, 1,
//             GameScenePartitioner.Instance.decorProviderLayer,
//             visitEntry,
//             accumulator);
//     }
//     finally
//     {
//         DecorProvider_GetDecorForCell_HardMode_Patch.Suspend = previous;
//     }

//     float total = accumulator.Negatives + accumulator.NoName;
//     foreach (var kv in accumulator.BestPositive)
//         total += kv.Value;

//     return total;
// }

//         private static Util.IterationInstruction VisitEntry(object obj, Accumulator acc)
//         {
//             GameObject go = obj as GameObject;
//             if (go == null) return Util.IterationInstruction.Continue;

//             DecorProvider provider = go.GetComponent<DecorProvider>();
//             if (provider == null) return Util.IterationInstruction.Continue;

//             if (!acc.Seen.Add(provider.GetInstanceID()))
//                 return Util.IterationInstruction.Continue;

//             float contribution = provider.GetDecorForCell(acc.Cell);
//             if (contribution == 0f) return Util.IterationInstruction.Continue;

//             if (contribution < 0f)
//             {
//                 acc.Negatives += contribution;
//                 return Util.IterationInstruction.Continue;
//             }

//             // Chave = nome exibido. Skins mudam o nome via KSelectable.SetName,
//             // entao skins diferentes viram chaves diferentes e contam separado.
//             // Mesmo nome = conta 1 vez (o melhor valor).
//             string key = provider.GetName();
//             if (string.IsNullOrEmpty(key))
//             {
//                 acc.NoName += contribution;
//                 return Util.IterationInstruction.Continue;
//             }

//             if (acc.BestPositive.TryGetValue(key, out float current))
//             {
//                 if (contribution > current) acc.BestPositive[key] = contribution;
//             }
//             else
//             {
//                 acc.BestPositive[key] = contribution;
//             }

//             return Util.IterationInstruction.Continue;
//         }
//     }

//     // ===== 3) Exibicao: deduplica por nome no tooltip e no highlight =====
// [HarmonyPatch(typeof(DecorProvider), nameof(DecorProvider.GetDecorForCell))]
// public static class DecorProvider_GetDecorForCell_HardMode_Patch
// {
//     // O acumulador seta true durante o calculo: la queremos o valor bruto.
//     internal static bool Suspend;
//     private static bool computing;

//     private static void Postfix(DecorProvider __instance, int cell, ref float __result)
//     {
//         if (Suspend || computing)
//             return;

//         var cfg = ConfigsClass.Configs;
//         if (cfg == null || !cfg.EnableHardMode)
//             return;

//         if (__result <= 0f)
//             return; // negativos sempre somam, nunca deduplicam

//         // Chave = nome exibido. Skins mudam o nome, entao contam separado.
//         string myName = __instance.GetName();
//         if (string.IsNullOrEmpty(myName))
//             return;

//         computing = true;
//         try
//         {
//             Grid.CellToXY(cell, out int x, out int y);

//             // Visita os providers da celula e verifica se este e o vencedor.
//             bool isBest = IsBestOfName(__instance, myName, cell, x, y);

//             if (!isBest)
//                 __result = 0f; // duplicado: some do tooltip e do highlight
//         }
//         catch
//         {
//             // partitioner mutando: mantem o valor original
//         }
//         finally
//         {
//             computing = false;
//         }
//     }

//     private static bool IsBestOfName(DecorProvider self, string name, int cell, int x, int y)
//     {
//         float myValue = self.GetDecorForCell(cell); // computing=true: valor bruto
//         int selfId = self.GetInstanceID();
//         int bestId = selfId;
//         float best = myValue;

//         var probe = new BestProbe { Cell = cell, Name = name, SelfId = selfId };

//         GameScenePartitioner.Instance.ReadonlyVisitEntries(
//             x, y, 1, 1,
//             GameScenePartitioner.Instance.decorProviderLayer,
//             delegate (object obj, BestProbe p)
//             {
//                 GameObject go = obj as GameObject;
//                 if (go == null) return Util.IterationInstruction.Continue;

//                 DecorProvider provider = go.GetComponent<DecorProvider>();
//                 if (provider == null) return Util.IterationInstruction.Continue;

//                 if (!p.Seen.Add(provider.GetInstanceID()))
//                     return Util.IterationInstruction.Continue;

//                 if (provider.GetName() != p.Name)
//                     return Util.IterationInstruction.Continue;

//                 float v = provider.GetDecorForCell(p.Cell); // bruto
//                 if (v <= 0f) return Util.IterationInstruction.Continue;

//                 if (v > p.Best)
//                 {
//                     p.Best = v;
//                     p.BestId = provider.GetInstanceID();
//                 }
//                 else if (v == p.Best && provider.GetInstanceID() < p.BestId)
//                 {
//                     p.BestId = provider.GetInstanceID(); // desempate deterministico
//                 }

//                 return Util.IterationInstruction.Continue;
//             },
//             probe);

//         return probe.BestId == selfId;
//     }

//     private sealed class BestProbe
//     {
//         public int Cell;
//         public string Name;
//         public int SelfId;
//         public float Best;
//         public int BestId;
//         public readonly HashSet<int> Seen = new HashSet<int>();
//     }
// }

//     //patch do abisalito
//     [HarmonyPatch(typeof(ElementLoader))]
// 	[HarmonyPatch("Load")]
// 	public static class Abissality_Patch
// 	{
// 		public static void Postfix()
// 		{
// 			Element element = ElementLoader.FindElementByName("SuperInsulator");
// 			element.thermalConductivity = 0f;
//             Element element2 = ElementLoader.FindElementByName("Katairite");
//             Element element3 = ElementLoader.FindElementByHash(SimHashes.SedimentaryRock);
// 			element2.thermalConductivity = 0f;
// 			element2.oreTags = element3.oreTags;
// 		}
// 	}
// }

//v4
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using UnityEngine;

namespace DecorEssentials
{
    // ===== 1) Invalida o cache quando a decoracao muda =====
    [HarmonyPatch(typeof(DecorProvider))]
    public static class DecorProvider_InvalidateCache_Patch
    {
        private static readonly FieldInfo cellsField =
            AccessTools.Field(typeof(DecorProvider), "cells");
        private static readonly FieldInfo cellCountField =
            AccessTools.Field(typeof(DecorProvider), "cellCount");

        private static void Invalidate(DecorProvider __instance)
        {
            var cfg = ConfigsClass.Configs;
            if (cfg == null || !cfg.EnableHardMode)
                return;

            bool[] invalid = GameUtil_GetDecorAtCell_HardMode_Patch.invalid;
            if (invalid == null || cellsField == null || cellCountField == null)
                return;

            int[] cells = (int[])cellsField.GetValue(__instance);
            int cellCount = (int)cellCountField.GetValue(__instance);
            if (cells == null || cellCount <= 0)
                return;

            int limit = invalid.Length;
            for (int i = 0; i < cellCount; i++)
            {
                int cell = cells[i];
                if (cell >= 0 && cell < limit)
                    invalid[cell] = true;
            }
        }

        [HarmonyPatch("AddDecor")]
        [HarmonyPostfix]
        private static void AddPostfix(DecorProvider __instance) { Invalidate(__instance); }

        [HarmonyPatch("RemoveDecor")]
        [HarmonyPostfix]
        private static void RemovePostfix(DecorProvider __instance) { Invalidate(__instance); }
    }

    // ===== 2) Cache deduplicado lido por GetDecorAtCell =====
    [HarmonyPatch(typeof(GameUtil), nameof(GameUtil.GetDecorAtCell),
        new Type[] { typeof(int), typeof(bool) })]
    public static class GameUtil_GetDecorAtCell_HardMode_Patch
    {
        internal static float[] hardDecor;
        internal static bool[] invalid;
        private static int mainThreadId = -1;

        public static void Init()
        {
            mainThreadId = Thread.CurrentThread.ManagedThreadId;
        }

        // Chamar no load do mundo: limpa cache e reafirma a thread.
        public static void Reset()
        {
            hardDecor = null;
            invalid = null;
            accumulator.Clear();
            mainThreadId = Thread.CurrentThread.ManagedThreadId;
        }

        private static void Ensure()
        {
            int n = Grid.Decor.Length;
            if (hardDecor != null && hardDecor.Length == n && invalid != null)
                return;

            hardDecor = new float[n];
            invalid = new bool[n];
            for (int i = 0; i < n; i++) invalid[i] = true;
            accumulator.Clear();
        }

        private static void Postfix(int cell, bool includeLightDecor, ref float __result)
        {
            var cfg = ConfigsClass.Configs;
            if (cfg == null || !cfg.EnableHardMode)
                return;
            if (!Grid.IsValidCell(cell) || Grid.Solid[cell])
                return;

            Ensure();

            if (cell < 0 || cell >= hardDecor.Length)
                return; // mundo mudou: vanilla assume

            if (Thread.CurrentThread.ManagedThreadId != mainThreadId)
            {
                // Sem cache confiavel fora da main thread:
                // devolve o valor do jogo, nunca zero.
                __result = Grid.Decor[cell];
                if (includeLightDecor)
                    __result += DecorProvider.GetLightDecorBonus(cell);
                return;
            }

            if (invalid[cell])
            {
                bool ok;
                try
                {
                    hardDecor[cell] = CalculateDedupedDecor(cell);
                    ok = true;
                }
                catch
                {
                    ok = false; // partitioner mutando (spawn)
                }

                invalid[cell] = !ok; // falhou: tenta de novo na proxima

                if (!ok)
                {
                    __result = Grid.Decor[cell];
                    if (includeLightDecor)
                        __result += DecorProvider.GetLightDecorBonus(cell);
                    return;
                }
            }

            __result = hardDecor[cell];
            if (includeLightDecor)
                __result += DecorProvider.GetLightDecorBonus(cell);
        }

        private sealed class Accumulator
        {
            public int Cell;
            public float Negatives;
            public float NoDedup;
            public readonly Dictionary<string, float> BestPositive = new Dictionary<string, float>();
            public readonly HashSet<int> Seen = new HashSet<int>();

            public void Clear()
            {
                Cell = -1;
                Negatives = 0f;
                NoDedup = 0f;
                BestPositive.Clear();
                Seen.Clear();
            }
        }

        private static readonly Accumulator accumulator = new Accumulator();

        // Delegate em cache: evita alocar closure a cada celula.
        private static readonly Func<object, Accumulator, Util.IterationInstruction> visitEntry =
            VisitEntry;

        // ===== Chave de dedup compartilhada: acumulador e exibicao usam a MESMA regra =====

        // Adesivos: config decide se somam todos ou deduplicam por arte.
        internal static bool IsStickerExempt(DecorProvider provider)
        {
            var cfg = ConfigsClass.Configs;
            if (cfg == null || !cfg.GlueBombsCountAll)
                return false;

            return provider.GetComponent<StickerBomb>() != null;
        }

        // Chave de agrupamento. Adesivos usam stickerName (a arte);
        // demais objetos usam o nome exibido (skins mudam o nome).
        internal static string GetDedupKey(DecorProvider provider)
        {
            StickerBomb sticker = provider.GetComponent<StickerBomb>();
            if (sticker != null)
                return "STICKER|" + (sticker.stickerName ?? "?");

            string name = provider.GetName();
            return string.IsNullOrEmpty(name) ? null : name;
        }

        private static float CalculateDedupedDecor(int cell)
        {
            accumulator.Clear();
            accumulator.Cell = cell;

            Grid.CellToXY(cell, out int x, out int y);

            // Durante o calculo queremos valores brutos, nao os zerados
            // pela camada de exibicao.
            bool previous = DecorProvider_GetDecorForCell_HardMode_Patch.Suspend;
            DecorProvider_GetDecorForCell_HardMode_Patch.Suspend = true;
            try
            {
                GameScenePartitioner.Instance.ReadonlyVisitEntries(
                    x, y, 1, 1,
                    GameScenePartitioner.Instance.decorProviderLayer,
                    visitEntry,
                    accumulator);
            }
            finally
            {
                DecorProvider_GetDecorForCell_HardMode_Patch.Suspend = previous;
            }

            float total = accumulator.Negatives + accumulator.NoDedup;
            foreach (var kv in accumulator.BestPositive)
                total += kv.Value;

            return total;
        }

        private static Util.IterationInstruction VisitEntry(object obj, Accumulator acc)
        {
            GameObject go = obj as GameObject;
            if (go == null) return Util.IterationInstruction.Continue;

            DecorProvider provider = go.GetComponent<DecorProvider>();
            if (provider == null) return Util.IterationInstruction.Continue;

            if (!acc.Seen.Add(provider.GetInstanceID()))
                return Util.IterationInstruction.Continue;

            float contribution = provider.GetDecorForCell(acc.Cell);
            if (contribution == 0f) return Util.IterationInstruction.Continue;

            if (contribution < 0f)
            {
                acc.Negatives += contribution;
                return Util.IterationInstruction.Continue;
            }

            // Adesivo isento pela config: soma sempre, sem dedup.
            if (IsStickerExempt(provider))
            {
                acc.NoDedup += contribution;
                return Util.IterationInstruction.Continue;
            }

            string key = GetDedupKey(provider);
            if (key == null)
            {
                acc.NoDedup += contribution;
                return Util.IterationInstruction.Continue;
            }

            if (acc.BestPositive.TryGetValue(key, out float current))
            {
                if (contribution > current) acc.BestPositive[key] = contribution;
            }
            else
            {
                acc.BestPositive[key] = contribution;
            }

            return Util.IterationInstruction.Continue;
        }
    }

    // ===== 3) Exibicao: deduplica por chave no tooltip e no highlight =====
    [HarmonyPatch(typeof(DecorProvider), nameof(DecorProvider.GetDecorForCell))]
    public static class DecorProvider_GetDecorForCell_HardMode_Patch
    {
        // O acumulador seta true durante o calculo: la queremos o valor bruto.
        internal static bool Suspend;
        private static bool computing;

        private static void Postfix(DecorProvider __instance, int cell, ref float __result)
        {
            if (Suspend || computing)
                return;

            var cfg = ConfigsClass.Configs;
            if (cfg == null || !cfg.EnableHardMode)
                return;

            if (__result <= 0f)
                return; // negativos sempre somam, nunca deduplicam

            // Adesivo isento pela config: mantem o valor.
            if (GameUtil_GetDecorAtCell_HardMode_Patch.IsStickerExempt(__instance))
                return;

            string myKey = GameUtil_GetDecorAtCell_HardMode_Patch.GetDedupKey(__instance);
            if (myKey == null)
                return;

            computing = true;
            try
            {
                Grid.CellToXY(cell, out int x, out int y);

                bool isBest = IsBestOfKey(__instance, myKey, cell, x, y);

                if (!isBest)
                    __result = 0f; // duplicado: some do tooltip e do highlight
            }
            catch
            {
                // partitioner mutando: mantem o valor original
            }
            finally
            {
                computing = false;
            }
        }

        private static bool IsBestOfKey(DecorProvider self, string key, int cell, int x, int y)
        {
            float myValue = self.GetDecorForCell(cell); // computing=true: valor bruto
            int selfId = self.GetInstanceID();
            float best = myValue;
            int bestId = selfId;

            var probe = new BestProbe { Cell = cell, Key = key, SelfId = selfId };

            GameScenePartitioner.Instance.ReadonlyVisitEntries(
                x, y, 1, 1,
                GameScenePartitioner.Instance.decorProviderLayer,
                VisitProbe,
                probe);

            return probe.BestId == selfId;
        }

        private static readonly
            Func<object, BestProbe, Util.IterationInstruction> VisitProbe =
                (object obj, BestProbe p) =>
                {
                    GameObject go = obj as GameObject;
                    if (go == null) return Util.IterationInstruction.Continue;

                    DecorProvider provider = go.GetComponent<DecorProvider>();
                    if (provider == null) return Util.IterationInstruction.Continue;

                    if (!p.Seen.Add(provider.GetInstanceID()))
                        return Util.IterationInstruction.Continue;

                    if (GameUtil_GetDecorAtCell_HardMode_Patch.GetDedupKey(provider) != p.Key)
                        return Util.IterationInstruction.Continue;

                    float v = provider.GetDecorForCell(p.Cell); // bruto
                    if (v <= 0f) return Util.IterationInstruction.Continue;

                    if (v > p.Best)
                    {
                        p.Best = v;
                        p.BestId = provider.GetInstanceID();
                    }
                    else if (v == p.Best && provider.GetInstanceID() < p.BestId)
                    {
                        p.BestId = provider.GetInstanceID(); // desempate deterministico
                    }

                    return Util.IterationInstruction.Continue;
                };

        private sealed class BestProbe
        {
            public int Cell;
            public string Key;
            public int SelfId;
            public float Best;
            public int BestId;
            public readonly HashSet<int> Seen = new HashSet<int>();
        }
    }

}