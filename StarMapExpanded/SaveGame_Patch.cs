using System;
using HarmonyLib;

namespace StarMapExpanded
{

    [HarmonyPatch(typeof(SaveGame), "OnPrefabInit")]
    internal static class SaveGame_Patch
    {
        public static void Postfix(SaveGame __instance)
        {
            if (__instance == null) return;

            try
            {
                __instance.gameObject.AddOrGet<PlanetRouteDatabase>();
                __instance.gameObject.AddOrGet<WormholeData>();
                __instance.gameObject.AddOrGet<MeteorRewardTicker>();
                __instance.gameObject.AddOrGet<SunFlare.SunFlareState>();
                __instance.gameObject.AddOrGet<MiniDemoliorScheduler>();
                MeteorNavigator.OnSaveLoaded();
                PayloadNavigator.OnSaveLoaded();
                PlanetMover.OnSaveLoaded();       // novo
                OrbitMotor.OnSaveLoaded();        // novo
                PlanetActivityNotifier.OnSaveLoaded();
                MeteorReward.OnSaveLoaded();
                MeteorAlert.OnSaveLoaded();

                //MeteorSetupDiagnostics.Reset();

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