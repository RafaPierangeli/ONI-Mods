using HarmonyLib;
using Klei.AI;
using UnityEngine;
using TUNING;

namespace NewSkills
{
    
    [HarmonyPatch(typeof(JoyBehaviourMonitor.Instance), "ShouldBeOverjoyed")]
    internal static class JoyPeaksPatch
    {
        // <<< Calibre aqui: 1.5 = +50% na chance rolada >>>
        private const float ChanceMultiplier = 2f;

        private static bool Prefix(
            JoyBehaviourMonitor.Instance __instance, ref bool __result)
        {
            // SM Update roda na main thread (SIM_200ms) — GetComponent seguro.
            var navigator = __instance.gameObject.GetComponent<Navigator>();
            if (navigator == null || !PerkState.HasPerk(navigator, "JoyPeaks"))
                return true; // sem perk: vanilla decide

            // Re-implementação fiel do vanilla, com o nosso multiplicador.
            float qol = Db.Get().Attributes.QualityOfLife
                .Lookup(__instance.gameObject).GetTotalValue();
            float expectation = Db.Get().Attributes.QualityOfLifeExpectation
                .Lookup(__instance.gameObject).GetTotalValue();
            float delta = qol - expectation;

            if (delta < TRAITS.JOY_REACTIONS.MIN_MORALE_EXCESS)
            {
                __result = false;
                return false;
            }

            float chance = MathUtil.ReRange(
                delta,
                TRAITS.JOY_REACTIONS.MIN_MORALE_EXCESS,
                TRAITS.JOY_REACTIONS.MAX_MORALE_EXCESS,
                TRAITS.JOY_REACTIONS.MIN_REACTION_CHANCE,
                TRAITS.JOY_REACTIONS.MAX_REACTION_CHANCE) * ChanceMultiplier;

            __result = Random.Range(0f, 100f) <= Mathf.Min(chance, 100f);
            return false;
        }
    }
}