// using HarmonyLib;
// using KMod;
// using System.Collections.Generic;
// using System.Reflection;



// namespace WattageWireFixed
// {
//         public class Mod_OnLoad : UserMod2
//         {
//             public override void OnLoad(Harmony harmony)
//             {
//                 base.OnLoad(harmony);
//             }
//         }

//         [HarmonyPatch(typeof(ElectricalUtilityNetwork), nameof(ElectricalUtilityNetwork.GetMaxSafeWattage))]
// public static class ElectricalUtilityNetwork_GetMaxSafeWattage_Patch
// {
    
//     private static readonly List<Wire.WattageRating> wattagesSorted = new List<Wire.WattageRating>();
//     private static readonly Dictionary<Wire.WattageRating, int> wattagesOrdered = new Dictionary<Wire.WattageRating, int>();
//     private static bool wiresInitialized = false;

//     private static readonly FieldInfo WireGroupsField =
//         AccessTools.Field(typeof(ElectricalUtilityNetwork), "wireGroups");

//     private static List<Wire>[] GetWireGroups(ElectricalUtilityNetwork network)
//     {
//         return WireGroupsField?.GetValue(network) as List<Wire>[];
//     }

//     private static void InitIndices(ElectricalUtilityNetwork network)
//     {
//         if (wiresInitialized)
//         {
//             return;
//         }

//         List<Wire>[] wireGroups = GetWireGroups(network);
//         if (wireGroups == null)
//         {
//             return; // reflection unavailable: retry next call
//         }
//         wiresInitialized = true;

//         int wireGroupCount = wireGroups.Length;
//         List<Wire.WattageRating> wattages = new List<Wire.WattageRating>(wireGroupCount);
//         for (int ratingVal = 0; ratingVal < wireGroupCount; ++ratingVal)
//         {
//             Wire.WattageRating rating = (Wire.WattageRating)ratingVal;
//             float wattage = Wire.GetMaxWattageAsFloat(rating);
//             if (wattage <= 0f)
//             {
//                 continue;
//             }
//             wattages.Add(rating);
//         }
//         wattages.Sort(WireWattageComparer);

//         wattagesSorted.AddRange(wattages); // FIX: see below — the list was never populated

//         for (int index = 0; index < wattages.Count; ++index)
//         {
//             wattagesOrdered[wattages[index]] = index;
//         }
//     }

//     private static int WireWattageComparer(Wire.WattageRating a, Wire.WattageRating b)
//     {
//         return Wire.GetMaxWattageAsFloat(a).CompareTo(Wire.GetMaxWattageAsFloat(b));
//     }

//     public static bool Prefix(ElectricalUtilityNetwork __instance, ref float __result, List<WireUtilityNetworkLink>[] bridgeGroups)
//     {
//         List<Wire>[] wireGroups = GetWireGroups(__instance);
//         if (wireGroups == null)
//         {
//             return true; // reflection unavailable: run vanilla
//         }

//         InitIndices(__instance);

//         for (int rating = 0; rating < wattagesSorted.Count; ++rating)
//         {
//             int sortedRating = (int)wattagesSorted[rating];

//             List<Wire> wireGroup = wireGroups[sortedRating];
//             bool hasWireOfGroup = wireGroup != null && wireGroup.Count > 0;

//             List<WireUtilityNetworkLink> bridgeGroup = bridgeGroups[sortedRating];
//             bool hasBridgeOfGroup = bridgeGroup != null && bridgeGroup.Count > 0;

//             if (hasWireOfGroup || hasBridgeOfGroup)
//             {
//                 __result = Wire.GetMaxWattageAsFloat((Wire.WattageRating)sortedRating);
//                 return false;
//             }
//         }
//         __result = 0f;
//         return false;
//     }
// }
//     }
