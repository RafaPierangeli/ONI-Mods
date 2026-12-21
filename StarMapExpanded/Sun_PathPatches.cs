using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Faz o jogo tratar a celula do sol como intransponivel.
    ///
    /// Os dois patches sao INSEPARAVEIS. O filtro do BFS (ClusterGrid.ExpandFrontier) e:
    ///     !HasVisibleAsteroidAtCell(neighbor) || neighbor == start || neighbor == end
    /// ou seja: (1) celula com asteroide visivel bloqueia, mas (2) o DESTINO nunca bloqueia.
    /// Sem o GetPath, o foguete mira no sol e chega; sem o HasVisibleAsteroidAtCell,
    /// ele atravessa no caminho para outro destino.
    /// </summary>
    internal static class Sun_PathPatches { }

    [HarmonyPatch(typeof(ClusterGrid), nameof(ClusterGrid.HasVisibleAsteroidAtCell))]
    internal static class ClusterGrid_HasVisibleAsteroidAtCell_Patch
    {
        public static void Postfix(AxialI cell, ref bool __result)
        {
            if (__result) return;
            if (!SunEntity.Present) return;
            if (cell == SunFeature.Cell) __result = true;
        }
    }

    [HarmonyPatch]
    internal static class ClusterGrid_GetPath_BlockSun_Patch
    {
        private static System.Reflection.MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(ClusterGrid), "GetPath", new[]
            {
                typeof(AxialI), typeof(AxialI), typeof(ClusterDestinationSelector),
                typeof(string).MakeByRefType(), typeof(bool)
            });
        }

        public static bool Prefix(AxialI end, ref string fail_reason, ref List<AxialI> __result)
        {
            if (!SunEntity.Present || end != SunFeature.Cell) return true;

            fail_reason = "O sol bloqueia a rota.";
            __result = null;
            return false;
        }
    }
}