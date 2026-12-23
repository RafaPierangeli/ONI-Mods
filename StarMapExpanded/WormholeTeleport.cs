using System;
using System.Collections.Generic;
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
                if (pair < 0) return;

                AxialI exit = Wormholes.TwinOf(entry);
                if (exit == entry) return;

                Reveal(exit);
                Wormholes.MoveCraft(craft, entry, exit);
                Wormholes.MarkKnown(pair);

                Debug.Log("[StarMapExpanded] [WORMHOLE] " + craft.Name + ": "
                    + entry.r + "," + entry.q + " -> " + exit.r + "," + exit.q);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] teleporte: " + e.Message);
            }
        }

/// <summary>
/// D8. RevealLocation(location, revealRadius, peekRadius).
///
/// revealRadius = 0 revela só a célula; = 1 revela a célula e o anel 1.
/// O (1, 2) é o mesmo que o SunEntity já usa e funciona.
///
/// Com (0, 2) — o que eu tinha mandado — a célula aparece e o entorno fica só
/// "espiado". É o que você viu: o buraco revelado, o entorno fechado, e o botão
/// de mudar destino estourando.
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

    // ----------------------------------------------------------------------

    /// <summary>D9: a boca nunca é waypoint. O pathfinder libera a célula final,
    /// então não precisamos tocar em GetPath.</summary>
    [HarmonyPatch(typeof(ClusterGrid), nameof(ClusterGrid.HasVisibleAsteroidAtCell))]
    internal static class ClusterGrid_WormholeBlock_Patch
    {
        public static void Postfix(AxialI cell, ref bool __result)
        {
            if (__result) return;
            if (!WormholeOptions.Enabled) return;

            try
            {
                if (Wormholes.IsMouth(cell)) __result = true;
            }
            catch { }
        }
    }

    // ----------------------------------------------------------------------

    /// <summary>
    /// D10: a boca como destino exige o módulo.
    /// CanTravelToCell é private e recebe a célula + o foguete — é o único hook
    /// que conhece os dois. CanTravel não serve: não sabe a célula.
    /// </summary>
    [HarmonyPatch]
    internal static class Clustercraft_CanTravelToCell_Wormhole_Patch
    {
        private static MethodBase TargetMethod()
            => AccessTools.Method(typeof(Clustercraft), "CanTravelToCell", new[] { typeof(AxialI) });

        public static bool Prepare()
        {
            bool ok = TargetMethod() != null;
            if (!ok)
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] CanTravelToCell ausente; "
                    + "a boca não será protegida sem módulo.");
            return ok;
        }

        public static bool Prefix(Clustercraft __instance, AxialI location, ref bool __result)
        {
            try
            {
                if (!WormholeOptions.Enabled) return true;
                if (!Wormholes.IsMouth(location)) return true;
                if (__instance != null && OrbitAnchorModule.AnyOn(__instance)) return true;

                __result = false;
                return false;
            }
            catch
            {
                return true;
            }
        }
    }

    /// <summary>Ao fechar o mapa, a linha não pode ficar órfã.</summary>
    [HarmonyPatch]
    internal static class ClusterMapScreen_OnShow_Wormhole_Patch
    {
        private static MethodBase TargetMethod()
            => AccessTools.Method(typeof(ClusterMapScreen), "OnShow", new[] { typeof(bool) });

        public static bool Prepare() => TargetMethod() != null;

        public static void Postfix(bool show)
        {
            //SunLabel.RefreshAll();
            if (!show) Wormholes.ClearLine();
        }
    }
}}