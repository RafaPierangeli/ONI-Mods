using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using HarmonyLib;

namespace EnergyBuildings
{
    public static class WirePatchs
    {

        [HarmonyPatch(typeof(Wire), nameof(Wire.GetMaxWattageAsFloat))]
        public static class Wire_GetMaxWattageAsFloat_Patch
        {
            public static void Postfix(Wire.WattageRating rating, ref float __result)
            {
                
                if (rating == Wire.WattageRating.Max500)
                    __result = (ConfigsClass.Configs?.WattsCapacity ?? 100f) * 1000f; // 100.000 W
            }
        }

        public const string CONDUCTOR = "HighConductor";
        public static readonly Tag HighConductorTag = TagManager.Create(CONDUCTOR, STRINGS.MISC.CONDUCTOR);

        [HarmonyPatch(typeof(ElementLoader), nameof(ElementLoader.Load))]
        public class ElementLoader_LoadUserElementData
        {
            private static void MakeConductor(Element element)
            {
                if (element == null || element.oreTags.Contains(HighConductorTag))
                    return;

                List<Tag> tags = element.oreTags.ToList();
                tags.Add(HighConductorTag);
                element.oreTags = tags.ToArray();
            }

            public static void Postfix()
            {
                MakeConductor(ElementLoader.GetElement(SimHashes.Copper.ToString()));
                MakeConductor(ElementLoader.GetElement(SimHashes.Gold.ToString()));
                MakeConductor(ElementLoader.GetElement(SimHashes.Aluminum.ToString()));
                MakeConductor(ElementLoader.GetElement(SimHashes.Tungsten.ToString()));
            }
        }

// [HarmonyPatch(typeof(ElectricalUtilityNetwork), nameof(ElectricalUtilityNetwork.GetMaxSafeWattage))]
// public static class ElectricalUtilityNetwork_GetMaxSafeWattage_Patch
// {
//     private static readonly FieldInfo WireGroups = AccessTools.Field(typeof(ElectricalUtilityNetwork), "wireGroups");

//     internal static void Postfix(ElectricalUtilityNetwork __instance, List<WireUtilityNetworkLink>[] bridgeGroups, ref float __result)
//     {
//         List<Wire>[] wireGroups = WireGroups?.GetValue(__instance) as List<Wire>[];
//         if (wireGroups == null)
//         {
//             return; // Reflection unavailable: keep vanilla result instead of breaking
//         }

//         float min = float.MaxValue;
//         int groups = Math.Min(wireGroups.Length, bridgeGroups.Length);
//         for (int i = 0; i < groups; i++)
//         {
//             List<Wire> wires = wireGroups[i];
//             List<WireUtilityNetworkLink> bridges = bridgeGroups[i];
//             if ((wires != null && wires.Count > 0) || (bridges != null && bridges.Count > 0))
//             {
//                 min = Math.Min(min, Wire.GetMaxWattageAsFloat((Wire.WattageRating)i));
//             }
//         }

//         if (min != float.MaxValue)
//         {
//             __result = min;
//         }
//     }
// }

// [HarmonyPatch(typeof(ElectricalUtilityNetwork), nameof(ElectricalUtilityNetwork.GetMaxSafeWattage))]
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




    }
}