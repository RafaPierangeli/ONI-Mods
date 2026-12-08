using System;
using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// Instala o host de tick do mod quando a cena do jogo esta viva.
    ///
    /// Por que nao em OnLoad: OnLoad roda antes da cena existir, e criar um GameObject
    /// com DontDestroyOnLoad nesse momento e fragil. Game.OnSpawn roda com a cena pronta.
    /// Postfix e aditivo: nao interfere em outros mods que patcham o mesmo metodo.
    /// </summary>
    [HarmonyPatch(typeof(Game), "OnSpawn")]
    internal static class Game_OnSpawn_Patch
    {
        public static void Postfix()
        {
            try
            {
                StarMapTick.Install();
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError(
                    StarMapExpandedMod.LOG_PREFIX + "falha ao instalar tick host: " + e);
            }
        }
    }
}