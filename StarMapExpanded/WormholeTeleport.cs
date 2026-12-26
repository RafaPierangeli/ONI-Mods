using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    internal static class WormholeTeleport
    {
        internal static void Send(Clustercraft craft, AxialI entry)
        {
            try
            {
                if (craft == null) return;
                if (!WormholeOptions.Enabled) return;

                int pair = Wormholes.PairAt(entry);
                AxialI exit = Wormholes.TwinOf(entry);

                if (OrbitMotor.Diagnostics)
                {
                    Debug.Log("[StarMapExpanded] [WORMHOLE] send: entry=" + Wormholes.Fmt(entry)
                        + " pair=" + pair + " exit=" + Wormholes.Fmt(exit)
                        + " craft=" + craft.Name
                        + " registry=" + Wormholes.RegistrySize);
                }

                // Cada guard diz o motivo. Já perdemos um dia com return calado.
                if (pair < 0)
                {
                    Debug.LogWarning("[StarMapExpanded] [WORMHOLE] sem par em "
                        + Wormholes.Fmt(entry) + " (registry=" + Wormholes.RegistrySize + ")");
                    return;
                }

                if (exit == entry)
                {
                    Debug.LogWarning("[StarMapExpanded] [WORMHOLE] gêmea ausente para a variante "
                        + pair);
                    return;
                }

                Reveal(exit);
                Wormholes.MoveCraft(craft, entry, exit);
                Wormholes.MarkKnown(pair);

                Debug.Log("[StarMapExpanded] [WORMHOLE] " + craft.Name + ": "
                    + Wormholes.Fmt(entry) + " -> " + Wormholes.Fmt(exit));
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] teleporte: " + e.Message);
            }
        }

        /// <summary>
        /// RevealLocation(location, revealRadius, peekRadius).
        ///
        /// revealRadius = 0 revela só a célula; = 1 revela a célula e o anel 1. Com (0,2)
        /// a célula aparece e o entorno fica só espiado, e o botão "mudar destino" estoura
        /// em GetRandomVisibleAdjacentCellLocation.
        /// </summary>
        private static void Reveal(AxialI hex)
        {
            try
            {
                ClusterFogOfWarManager.Instance fow =
                    SaveGame.Instance?.GetSMI<ClusterFogOfWarManager.Instance>();
                if (fow == null) return;

                fow.RevealLocation(hex, 1, 2);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] fow: " + e.Message);
            }
        }
    }

    // ----------------------------------------------------------------------

    /// <summary>D9: a boca nunca é waypoint.</summary>
    [HarmonyPatch(typeof(ClusterGrid), nameof(ClusterGrid.HasVisibleAsteroidAtCell))]
    internal static class ClusterGrid_WormholeBlock_Patch
    {
        public static void Postfix(AxialI cell, ref bool __result)
        {
            if (__result) return;
            if (!WormholeOptions.Enabled) return;

            try
            {
                if (!Wormholes.IsMouth(cell)) return;
                if (Wormholes.HasWorldAt(cell)) return;
                __result = true;
            }
            catch { }
        }
    }

    // ----------------------------------------------------------------------

    /// <summary>D10: a boca como destino exige o módulo.</summary>
    // [HarmonyPatch]
    // internal static class Clustercraft_CanTravelToCell_Wormhole_Patch
    // {
    //     private static MethodBase TargetMethod()
    //         => AccessTools.Method(typeof(Clustercraft), "CanTravelToCell", new[] { typeof(AxialI) });

    //     public static bool Prepare() => TargetMethod() != null;

    //     public static bool Prefix(Clustercraft __instance, AxialI location, ref bool __result)
    //     {
    //         try
    //         {
    //             if (!WormholeOptions.Enabled) return true;
    //             if (!Wormholes.IsMouth(location)) return true;
    //             if (__instance != null && OrbitAnchorModule.AnyOn(__instance)) return true;

    //             __result = false;
    //             return false;
    //         }
    //         catch { return true; }
    //     }
    // }

    // ----------------------------------------------------------------------

    /// <summary>Ao fechar o mapa, a linha não pode ficar órfã.</summary>
    [HarmonyPatch]
    internal static class ClusterMapScreen_OnShow_Wormhole_Patch
    {
        private static MethodBase TargetMethod()
            => AccessTools.Method(typeof(ClusterMapScreen), "OnShow", new[] { typeof(bool) });

        public static bool Prepare() => TargetMethod() != null;

        public static void Postfix(bool show)
        {
            if (!show) Wormholes.ClearLine();
        }
    }

    // ----------------------------------------------------------------------

    /// <summary>Instala o botão "Enter the wormhole" em todo foguete.</summary>
    [HarmonyPatch(typeof(Clustercraft), "OnSpawn")]
    internal static class Clustercraft_OnSpawn_WormholeButton_Patch
    {
        public static void Postfix(Clustercraft __instance)
        {
            try
            {
                if (__instance == null) return;
                __instance.gameObject.AddOrGet<WormholeCraftButton>();
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] botão: " + e.Message);
            }
        }
    }
}