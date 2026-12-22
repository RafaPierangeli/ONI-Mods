using System;
using HarmonyLib;

namespace StarMapExpanded
{

    public sealed class MeteorRewardTicker : KMonoBehaviour, ISim1000ms
    {
        public void Sim1000ms(float dt)
        {
            ClusterGrid grid = ClusterGrid.Instance;
            if (grid == null) return;

            MeteorReward.Audit(grid);

        //     if (ClusterMapScreen.Instance != null)
        // SunLabel.RefreshAll();
        }
    }

    [HarmonyPatch(typeof(SaveGame), "OnPrefabInit")]
    internal static class SaveGame_RouteDatabase_Patch
    {
        public static void Postfix(SaveGame __instance)
        {
            if (__instance == null) return;

            try
            {
                __instance.gameObject.AddOrGet<PlanetRouteDatabase>();
                __instance.gameObject.AddOrGet<MeteorRewardTicker>();
                MeteorNavigator.OnSaveLoaded();
                PayloadNavigator.OnSaveLoaded();
                PlanetMover.OnSaveLoaded();       // novo
                OrbitMotor.OnSaveLoaded();        // novo
                PlanetActivityNotifier.OnSaveLoaded();
                MeteorReward.OnSaveLoaded();
                MeteorAlert.OnSaveLoaded();
                
                MeteorSetupDiagnostics.Reset();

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