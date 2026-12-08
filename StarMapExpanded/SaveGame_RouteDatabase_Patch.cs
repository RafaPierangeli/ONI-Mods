using System;
using HarmonyLib;

namespace StarMapExpanded
{
    /// <summary>
    /// Instala o banco de rotas no save.
    ///
    /// SaveGame.OnPrefabInit e o momento em que o serializador monta a lista de
    /// componentes. Adicionar aqui garante que o componente VAI para o arquivo.
    /// Adicionar em qualquer outro momento (tick, OnSpawn do asteroide, Game.OnSpawn)
    /// produz um componente vivo em memoria que nunca e gravado — falha silenciosa.
    /// </summary>
    [HarmonyPatch(typeof(SaveGame), "OnPrefabInit")]
    internal static class SaveGame_RouteDatabase_Patch
    {
        public static void Postfix(SaveGame __instance)
        {
            if (__instance == null) return;

            try
            {
                __instance.gameObject.AddOrGet<PlanetRouteDatabase>();
                MeteorNavigator.OnSaveLoaded();

                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "banco de rotas instalado no save.");
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX
                    + "falha ao instalar banco de rotas: " + e);
            }
        }
    }
}