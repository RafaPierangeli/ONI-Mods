using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{

    [HarmonyPatch]
    internal static class TimeOfDay_SunFlare_Patch
    {
        private static System.Reflection.MethodBase TargetMethod()
            => AccessTools.Method(typeof(TimeOfDay), "UpdateSunlightIntensity");

        public static void Postfix()
        {
            if (!SunFlare.IsFlaring) return;
            if (ClusterManager.Instance == null) return;

            try
            {
                var worlds = ClusterManager.Instance.WorldContainers;
                for (int i = 0; i < worlds.Count; i++)
                {
                    WorldContainer world = worlds[i];
                    float boost = SunFlare.Boost(world.id);
                    if (boost != 1f) world.currentSunlightIntensity *= boost;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [FLARE] luz: " + e.Message);
            }
        }
    }
}