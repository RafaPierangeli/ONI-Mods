using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace WattageWireFixed
{
[HarmonyPatch]
public static class FindMismatchedWire_OnFindMismatched_Patch
{
    private static readonly Type ModType =
        AccessTools.TypeByName("PeterHan.MismatchedFinder.FindMismatchedWire");

    private static readonly FieldInfo WireField =
        ModType == null ? null : AccessTools.Field(ModType, "wire");

    public static bool Prepare() => ModType != null && WireField != null;

    public static MethodBase TargetMethod() => AccessTools.Method(ModType, "OnFindMismatched");

    public static bool Prefix(object __instance)
    {
        Wire self = WireField?.GetValue(__instance) as Wire;
        if (self == null)
        {
            return false; // sem fio: o original também não faria nada
        }

        ElectricalUtilityNetwork network = GetNetwork(self);
        if (network == null)
        {
            return false;
        }

        float myWattage = Wire.GetMaxWattageAsFloat(self.MaxWattageRating);
        foreach (Wire wire in network.allWires)
        {
            if (wire != null && wire != self && Wire.GetMaxWattageAsFloat(wire.MaxWattageRating) < myWattage)
            {
                CenterAndSelect(wire);
                break;
            }
        }
        return false; // pula a busca por enum do original
    }

    private static void CenterAndSelect(KMonoBehaviour entity)
    {
        if (entity != null && entity.TryGetComponent(out KSelectable select))
        {
            SelectTool.Instance.SelectAndFocus(entity.transform.position, select, Vector3.zero);
        }
    }

    private static ElectricalUtilityNetwork GetNetwork(Wire wire)
    {
        int cell = Grid.PosToCell(wire.transform.GetPosition());
        if (!Grid.IsValidCell(cell))
        {
            return null;
        }
        return Game.Instance.electricalConduitSystem.GetNetworkForCell(cell) as ElectricalUtilityNetwork;
    }
}
}