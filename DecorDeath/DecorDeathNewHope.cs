using System;
using System.Runtime.CompilerServices;
using Klei.AI;
using STRINGS;
using UnityEngine;

namespace DecorDeath
{
	internal static class DecorDeathNewHope
	{
		public static bool IsImmuneToPoorDecor(GameObject gameObject)
		{
			float num;
			return DecorDeathCustomSettings.HasGracePeriod() && DecorDeathTimer.TryGetRemainingTime(out num);
		}

		public static bool HasVanillaNewHope(Effects effects)
		{
			return effects != null && effects.HasEffect("AnewHope");
		}

		public static string BuildVanillaTooltipAddition(string linePrefix)
		{
			return linePrefix + STRINGS.DECOR_DEATH.STATUS.DECORHAZARDIMMUNITYTEXT;
		}

		public static string BuildVanillaTooltip(EffectInstance effectInstance)
		{
			Effect effect = effectInstance.effect;
			string text = effect.description;
			string text2 = Effect.CreateTooltip(effect, false, "\n    • ", true);
			string str = DecorDeathNewHope.BuildVanillaTooltipAddition("\n    • ");
			text2 = (string.IsNullOrEmpty(text2) ? (DUPLICANTS.MODIFIERS.EFFECT_HEADER + str) : (text2 + str));
			text = text + "\n\n" + text2;
			if (effect.duration > 0f)
			{
				text = text + "\n\n" + DUPLICANTS.MODIFIERS.TIME_REMAINING.Replace("{0}", GameUtil.GetFormattedCycles(effectInstance.GetTimeRemaining(), "F1", false));
			}
			return text;
		}

		public static string BuildFallbackTooltip()
		{
			if (!DecorDeathCustomSettings.HasGracePeriod())
			{
				return DUPLICANTS.MODIFIERS.ANEWHOPE.TOOLTIP;
			}
			float seconds;
			if (!DecorDeathTimer.TryGetRemainingTime(out seconds))
			{
				return DUPLICANTS.MODIFIERS.ANEWHOPE.TOOLTIP;
			}
			return string.Format("{0}\n\n{1}{2}\n\n{3}", new object[]
			{
				DUPLICANTS.MODIFIERS.ANEWHOPE.TOOLTIP,
				DUPLICANTS.MODIFIERS.EFFECT_HEADER,
				DecorDeathNewHope.BuildVanillaTooltipAddition("\n    • "),
				DUPLICANTS.MODIFIERS.TIME_REMAINING.Replace("{0}", GameUtil.GetFormattedCycles(seconds, "F1", false))
			});
		}

		public const string EffectId = "AnewHope";
	}
}
