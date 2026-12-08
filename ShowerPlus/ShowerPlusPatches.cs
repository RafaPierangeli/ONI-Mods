using System.Collections.Generic;
using HarmonyLib;
using Klei.AI;
using TUNING;

namespace ShowerPlus
{
    public static class ShowerPatches
    {
        // Multiplicador do ganho vanilla da bexiga aplicado como modificador negativo.
        // Vanilla = +100%/ciclo. Modificador = -11 x taxa vanilla (-1100%).
        // Taxa líquida durante o banho = 100% - 1100% = -1000%/ciclo.
        private const float EXTRA_RATE_MULTIPLIER = -11f;

        [HarmonyPatch(typeof(ModifierSet))]
        [HarmonyPatch("Initialize")]
        public static class ModifierSet_Initialize_Patch
        {
            public static void Postfix(ModifierSet __instance)
            {
                List<Effect> effects = Effects.GenerateEffectsList();
                foreach (Effect e in effects)
                {
                    __instance.effects.Add(e);
                }
            }
        }

        // Modificador ativo por duplicante, chaveado pelo InstanceID do GameObject
        private static readonly Dictionary<int, AttributeModifier> activeModifiers = new Dictionary<int, AttributeModifier>();

        internal static void RemoveModifier(WorkerBase worker)
        {
            int id = worker.gameObject.GetInstanceID();
            AttributeModifier modifier;
            if (activeModifiers.TryGetValue(id, out modifier))
            {
                worker.GetAttributes().Remove(modifier);
                activeModifiers.Remove(id);
            }
        }

        [HarmonyPatch(typeof(Shower), "OnStartWork")]
        public static class Shower_OnStartWork_Patch
        {
            public static void Postfix(WorkerBase worker)
            {
                if (worker == null)
                {
                    return;
                }

                // Garante que não sobra modificador de um banho anterior interrompido
                RemoveModifier(worker);

                if (Db.Get().Amounts.Bladder.Lookup(worker) == null)
                {
                    return;
                }

                string deltaId = Db.Get().Amounts.Bladder.deltaAttribute.Id;
                float vanillaRate = DUPLICANTSTATS.GetStatsFor(GameTags.Minions.Models.Standard).BaseStats.BLADDER_INCREASE_PER_SECOND;

                AttributeModifier modifier = new AttributeModifier(deltaId, EXTRA_RATE_MULTIPLIER * vanillaRate, STRINGS.DUPLICANTS.MODIFIERS.SHOWERPLUS.NAME, false, false);
                worker.GetAttributes().Add(modifier);
                activeModifiers[worker.gameObject.GetInstanceID()] = modifier;
            }
        }

        [HarmonyPatch(typeof(Shower), "OnStopWork")]
        public static class Shower_OnStopWork_Patch
        {
            public static void Postfix(WorkerBase worker)
            {
                if (worker != null)
                {
                    RemoveModifier(worker);
                }
                bool flag = !worker.GetComponent<Klei.AI.Effects>().HasEffect("PipOnShower");
				if (flag)
				{
					worker.GetComponent<Klei.AI.Effects>().Add(Effects.CreatePipOnShower(), true);
				}
            }
        }

        [HarmonyPatch(typeof(Shower), "OnAbortWork")]
        public static class Shower_OnAbortWork_Patch
        {
            public static void Postfix(WorkerBase worker)
            {
                if (worker != null)
                {
                    RemoveModifier(worker);
                }
            }
        }
    }
}