using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// O ponto exato onde os painéis solares da colônia leem a luz. Postfix, como no
    /// SkyEvents do Gravitas: multiplica o valor já calculado, sem escrever no mundo.
    /// </summary>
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

    /// <summary>Instala o relógio do flare no save, ao lado dos outros.</summary>
    [HarmonyPatch(typeof(SaveGame), "OnPrefabInit")]
    internal static class SaveGame_SunFlare_Patch
    {
        public static void Postfix(SaveGame __instance)
        {
            if (__instance == null) return;
            try { __instance.gameObject.AddOrGet<SunFlare.SunFlareState>(); }
            catch (System.Exception e)
            {
                Debug.LogError("[StarMapExpanded] [FLARE] falha ao instalar: " + e);
            }
        }
    }
}