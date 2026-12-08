using HarmonyLib;
using Klei.AI;
using System.Collections.Generic;
using UnityEngine;
using STRINGS;

namespace DecorEssentials
{

    [HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
    public static class Db_Initialize_Patch
    {
        static void Postfix()
        {
            // Cria os efeitos (incluindo os negativos) no banco ANTES
            // de qualquer save ser carregado, para a restauração funcionar.
            DecorLevelsAndSleep.InitEffects();
        }
    }
    public static class DecorLevelsAndSleep
    {
        private class DecorLevelDef
        {
            public readonly string ID;
            public readonly float MinDecor;
            public readonly int MoraleBonus;
            public readonly LocString Title;
            public readonly LocString Tooltip;

            public DecorLevelDef(string id, float minDecor, int moraleBonus,
                LocString title, LocString tooltip)
            {
                ID = id; MinDecor = minDecor; MoraleBonus = moraleBonus;
                Title = title; Tooltip = tooltip;
            }
        }

        private static DecorLevelDef[] GetDecorLevels()
        {
            float max = ConfigsClass.Configs.MaximumDecor;
            return new[]
            {
        new DecorLevelDef("DecorMinus3", ConfigsClass.Configs.DecorMinus3Min, ConfigsClass.Configs.DecorMinus3Bonus,
            ModStrings.DecorMinus3.DECORMINUS3_NAME, ModStrings.DecorMinus3.DECORMINUS3_TOOLTIP),
        new DecorLevelDef("DecorMinus2", ConfigsClass.Configs.DecorMinus2Min, ConfigsClass.Configs.DecorMinus2Bonus,
            ModStrings.DECORMINUS2_NAME, ModStrings.DECORMINUS2_TOOLTIP),
        new DecorLevelDef("DecorMinus1", ConfigsClass.Configs.DecorMinus1Min, ConfigsClass.Configs.DecorMinus1Bonus,
            ModStrings.DECORMINUS1_NAME, ModStrings.DECORMINUS1_TOOLTIP),
        new DecorLevelDef("Decor0", max * 0f, 0, DUPLICANTS.MODIFIERS.DECOR0.NAME, DUPLICANTS.MODIFIERS.DECOR0.TOOLTIP),
        new DecorLevelDef("Decor1", max * 0.20f, 1, DUPLICANTS.MODIFIERS.DECOR1.NAME, DUPLICANTS.MODIFIERS.DECOR1.TOOLTIP),
        new DecorLevelDef("Decor2", max * 0.40f, 3, DUPLICANTS.MODIFIERS.DECOR2.NAME, DUPLICANTS.MODIFIERS.DECOR2.TOOLTIP),
        new DecorLevelDef("Decor3", max * 0.70f, 6, DUPLICANTS.MODIFIERS.DECOR3.NAME, DUPLICANTS.MODIFIERS.DECOR3.TOOLTIP),
        new DecorLevelDef("Decor4", max * 0.90f, 9, DUPLICANTS.MODIFIERS.DECOR4.NAME, DUPLICANTS.MODIFIERS.DECOR4.TOOLTIP),
        new DecorLevelDef("Decor5", float.MaxValue, 12, DUPLICANTS.MODIFIERS.DECOR5.NAME, DUPLICANTS.MODIFIERS.DECOR5.TOOLTIP)
    };
        }

        public static void InitEffects()
        {
            var effects = Db.Get().effects;
            foreach (var level in GetDecorLevels())
            {
                Effect effect = effects.TryGet(level.ID);

                if (effect != null)
                {
                    effect.Name = level.Title;
                    effect.description = level.Tooltip;
                    effect.duration = 600f;
                    effect.stompGroup = "DecorQuality";

                }
                else
                {
                    effects.Add(effect = new Effect(level.ID, level.Title, level.Tooltip,
                        600f, false, false, false, null, 0f, "DecorQuality", ""));
                }
                effect.SelfModifiers.Clear();
                //effect.SelfModifiers.RemoveAll(m => m.Description == level.Title);
                effect.Add(new AttributeModifier("QualityOfLife", level.MoraleBonus,
                    level.Title, false, false, true));
            }
        }

        // Substitui os níveis de decoração (incluindo os negativos)
        [HarmonyPatch(typeof(DecorMonitor.Instance), MethodType.Constructor,
            new System.Type[] { typeof(IStateMachineTarget) })]
        public static class DecorMonitor_Ctor_Patch
        {
            private static void Postfix(DecorMonitor.Instance __instance,
                List<KeyValuePair<float, string>> ___effectLookup)
            {
                if (!ConfigsClass.Configs.EnableDecorMorale)
                    return;
                if (___effectLookup != null)
                {
                    ___effectLookup.Clear();
                    foreach (var level in GetDecorLevels())
                        ___effectLookup.Add(
                            new KeyValuePair<float, string>(level.MinDecor, level.ID));
                }

            }
        }



        // Duplicantes percebem 50% da decoração enquanto dormem
        [HarmonyPatch(typeof(DecorMonitor.Instance), nameof(DecorMonitor.Instance.Update))]
        public static class DecorMonitor_Update_Patch
        {
            private const float SLEW = 4.166666667f;

            private static bool Prefix(DecorMonitor.Instance __instance, float dt,
                AmountInstance ___amount, AttributeModifier ___modifier,
                ref float ___cycleTotalDecor)
            {
                if (!ConfigsClass.Configs.EnableNightDecor)
                    return true;

                bool cont = true;
                var go = __instance.gameObject;
                if (go != null && go.TryGetComponent(out ChoreDriver driver))
                {
                    int cell = Grid.PosToCell(__instance);
                    if (Grid.IsValidCell(cell))
                    {
                        var chore = driver.GetCurrentChore();
                        cont = false;
                        float decorAtCell = GameUtil.GetDecorAtCell(cell);
                        if (chore != null && chore.choreType == Db.Get().ChoreTypes.Sleep)
                            decorAtCell *= 0.5f;
                        ___cycleTotalDecor += decorAtCell * dt;
                        float value = 0.0f, curDecor = ___amount.value;
                        if (Mathf.Abs(decorAtCell - curDecor) > 0.5f)
                        {
                            if (decorAtCell > curDecor)
                                value = 3.0f * SLEW;
                            else if (decorAtCell < curDecor)
                                value = -SLEW;
                        }
                        else
                        {
                            ___amount.value = decorAtCell;
                        }
                        ___modifier.SetValue(value);
                    }
                }
                return cont;
            }
        }
    }
}