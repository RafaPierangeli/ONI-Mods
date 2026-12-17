
using HarmonyLib;

namespace StarMapExpanded
{
    internal static class TemporalTearNoKillDuplicant
    {
        [HarmonyPatch(typeof(TemporalTear), nameof(TemporalTear.ConsumeCraft))]
internal static class TemporalTear_ConsumeCraft_Patch
{
    private static readonly AccessTools.FieldRef<TemporalTear, bool> m_hasConsumedCraft =
        AccessTools.FieldRefAccess<TemporalTear, bool>("m_hasConsumedCraft");

    private static bool Prefix(TemporalTear __instance, Clustercraft craft)
    {
        ModOptions cfg = ModSettings.Current;
        if (cfg == null || !cfg.RescueTearCrew) return true;

        if (__instance.IsOpen()
            && craft.Location == __instance.Location
            && !craft.IsFlightInProgress()
            && TemporalTear.HasDuplicantOnBoard(craft))
        {
            craft.DestroyCraftAndModules();
            m_hasConsumedCraft(__instance) = true;
        }
        return false;
    }
}
    }
}