using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Faz o LargeImpactorStatus respeitar nossa janela de chegada, em vez da do vanilla.
    /// Sem este patch o mini-demolidor pousa no horário vanilla, ignorando EarliestArrival.
    /// Espelha FlightArrivalGuard do mod referência, mas aponta para MiniDemolior.
    /// </summary>
    [HarmonyPatch(typeof(LargeImpactorStatus), "CheckArrivalUpdate")]
    internal static class LargeImpactorStatus_MiniArrival
    {
        private static bool Prefix(LargeImpactorStatus.Instance smi, ref bool __result)
        {
            if (smi == null) return true;

            MiniDemolior mini = smi.gameObject.GetComponent<MiniDemolior>();
            if (mini == null) return true;   // vanilla: comportamento original

            __result = mini.CanArrive();
            return false;
        }
    }

    [HarmonyPatch(typeof(ClusterMapMeteorShowerVisualizer), "get_clusterCellRevealLevel")]
    internal static class MiniVis_CellReveal
    {
        private static void Postfix(ClusterMapMeteorShowerVisualizer __instance,
                                    ref ClusterRevealLevel __result)
        {
            if (__instance.GetComponent<MiniDemolior>() != null)
                __result = ClusterRevealLevel.Visible;
        }
    }

    [HarmonyPatch(typeof(ClusterMapMeteorShowerVisualizer), "get_IsVisibleInFOW")]
    internal static class MiniVis_Fow
    {
        private static void Postfix(ClusterMapMeteorShowerVisualizer __instance,
                                    ref ClusterRevealLevel __result)
        {
            if (__instance.GetComponent<MiniDemolior>() != null)
                __result = ClusterRevealLevel.Visible;
        }
    }

    [HarmonyPatch(typeof(ClusterMapLargeImpactor.Instance), "RefreshVisuals")]
    internal static class MiniVis_Refresh
    {
        private static void Postfix(ClusterMapLargeImpactor.Instance __instance)
        {
            MiniDemolior mini = __instance.gameObject.GetComponent<MiniDemolior>();
            if (mini == null) return;

            LargeImpactorStatus.Instance st = __instance.gameObject.GetSMI<LargeImpactorStatus.Instance>();
            if (st == null) return;

            KSelectable sel = __instance.gameObject.GetComponent<KSelectable>();
            if (sel != null)
                sel.SetName("Mini Impactor  " + st.Health + "/" + mini.MaxHealth);

            InfoDescription desc = __instance.gameObject.GetComponent<InfoDescription>();
            if (desc != null)
            {
                ClusterMapLargeImpactor.Instance smi = __instance;
                WorldContainer w = smi.World_Destination;
                string alvo = w != null ? w.GetProperName() : "alvo perdido";

                desc.description =
                    "Target: " + alvo +
                    "\nHealth: " + st.Health + " / " + mini.MaxHealth +
                    "\nImpact radius: " + mini.RadiusCells + " cells" +
                    "\nDestroy it with long-range missiles to prevent the impact " +
                    "and recover a mining field.";
            }
        }
    }
}