using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>Tag que marca um campo gerado por meteoro. Serializada no save.</summary>
    internal static class MeteorFieldTag
    {
        internal static readonly Tag Id = new Tag("StarMapExpandedMeteorField");
    }

    /// <summary>
    /// Bloqueia o reabastecimento de POI.
    ///
    /// Fonte: HarvestablePOIStates.InitializeStates registra
    ///     recharging.EventHandler(GameHashes.NewDay) -> smi.RechargePOI(600f)
    /// e RechargePOI e o UNICO caminho que AUMENTA a capacidade. Mineracao usa
    /// DeltaPOICapacity com delta negativo e nao passa por aqui — logo a mineracao fica
    /// totalmente intocada.
    ///
    /// TRES MOTIVOS DE BLOQUEIO:
    ///   1. FinitePOIs ligado            -> nenhum campo recarrega;
    ///   2. campo de meteoro              -> SEMPRE finito, com ou sem a opcao;
    ///   3. campo a um frame da remocao   -> nao ressuscitar quem vai sumir.
    /// </summary>
    [HarmonyPatch(typeof(HarvestablePOIStates.Instance), "RechargePOI")]
    internal static class HarvestablePOIStates_RechargePOI_Patch
    {
        private static bool Prefix(HarvestablePOIStates.Instance __instance)
        {
            ModOptions cfg = ModSettings.Current;
            if (cfg == null) return true;

            if (cfg.FinitePOIs) return false;
            if (IsMeteorField(__instance)) return false;
            if (MeteorReward.IsPendingRemoval(__instance)) return false;

            return true;
        }

        internal static bool IsMeteorField(HarvestablePOIStates.Instance smi)
        {
            if (smi == null) return false;

            KPrefabID id = smi.GetComponent<KPrefabID>();
            return id != null && id.HasTag(MeteorFieldTag.Id);
        }
    }

    [HarmonyPatch(typeof(HarvestablePOIStates.Instance), "set_poiCapacity")]
    internal static class HarvestablePOIStates_PoiCapacitySetter_Patch
    {
        private static void Postfix(HarvestablePOIStates.Instance __instance)
        {
            if (__instance == null) return;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null) return;

            if (!HarvestablePOIStates_RechargePOI_Patch.IsMeteorField(__instance)) return;

            float capKg = Mathf.Max(0.5f, cfg.MeteorFieldCapacityTons) * 1000f;

            if (__instance.poiCapacity > capKg) __instance.poiCapacity = capKg;
        }
    }
}