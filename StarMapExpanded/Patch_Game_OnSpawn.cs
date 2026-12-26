using System;
using HarmonyLib;

namespace StarMapExpanded
{

    [HarmonyPatch(typeof(Game), "OnSpawn")]
    internal static class Game_OnSpawn_Patch
    {
        public static void Postfix()
        {
            try
            {
                StarMapTick.Install();
                Wormholes.ClearAll();
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError(
                    StarMapExpandedMod.LOG_PREFIX + "falha ao instalar tick host: " + e);
            }
        }
    }
}