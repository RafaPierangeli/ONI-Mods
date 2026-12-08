using System;
using System.Runtime.CompilerServices;
using Klei.AI;
using UnityEngine;

namespace DecorDeath
{
	internal static class DecorDeathEffects
	{

		public static Effect StressDebuffEffect { get; private set; }

		public static Effect StrongDebuffEffect { get; private set; }

		public static Effect WeakDebuffEffect { get; private set; }

		public static Effect ReducedStrongDebuffEffect { get; private set; }

		public static Effect ReducedWeakDebuffEffect { get; private set; }

		public static void Initialize()
		{
			if (Db.Get().effects.Exists("DecorDeathPoorDecorStress") && Db.Get().effects.Exists("DecorDeathJaded") && Db.Get().effects.Exists("DecorDeathUninspired") && Db.Get().effects.Exists("DecorDeathJadedReduced") && Db.Get().effects.Exists("DecorDeathUninspiredReduced"))
			{
				DecorDeathEffects.StressDebuffEffect = Db.Get().effects.Get("DecorDeathPoorDecorStress");
				DecorDeathEffects.StrongDebuffEffect = Db.Get().effects.Get("DecorDeathJaded");
				DecorDeathEffects.WeakDebuffEffect = Db.Get().effects.Get("DecorDeathUninspired");
				DecorDeathEffects.ReducedStrongDebuffEffect = Db.Get().effects.Get("DecorDeathJadedReduced");
				DecorDeathEffects.ReducedWeakDebuffEffect = Db.Get().effects.Get("DecorDeathUninspiredReduced");
				return;
			}
			DecorDeathEffects.StressDebuffEffect = DecorDeathEffects.CreateStressEffect();
			DecorDeathEffects.StrongDebuffEffect = DecorDeathEffects.CreateStrongEffect("DecorDeathJaded", "Desiludido", -3f, -1f);
			DecorDeathEffects.WeakDebuffEffect = DecorDeathEffects.CreateWeakEffect("DecorDeathUninspired", "Sem inspiração", -1f);
			DecorDeathEffects.ReducedStrongDebuffEffect = DecorDeathEffects.CreateStrongEffect("DecorDeathJadedReduced", "Desiludido (reduzido)", -1f, 0f);
			DecorDeathEffects.ReducedWeakDebuffEffect = DecorDeathEffects.CreateWeakEffect("DecorDeathUninspiredReduced", "Sem inspiração (reduzido)", -1f);
		}

		public static Effect GetStrongDebuffEffect(GameObject gameObject)
		{
			if (!DecorDeathBionics.HasRoseQuartzLenses(gameObject))
			{
				return DecorDeathEffects.StrongDebuffEffect;
			}
			return DecorDeathEffects.ReducedStrongDebuffEffect;
		}

		public static Effect GetWeakDebuffEffect(GameObject gameObject)
		{
			if (!DecorDeathBionics.HasRoseQuartzLenses(gameObject))
			{
				return DecorDeathEffects.WeakDebuffEffect;
			}
			return DecorDeathEffects.ReducedWeakDebuffEffect;
		}

		private static Effect CreateStressEffect()
		{
			Effect effect = new Effect("DecorDeathPoorDecorStress", "Desmoralizado", "Ambientes desagradáveis ​​estão estressando rapidamente este Duplicante.", 0f, true, false, true, null, -1f, 0f, null, "");
			effect.Add(new AttributeModifier(Db.Get().Amounts.Stress.deltaAttribute.Id, 0.041666668f, "Desmoralizado", false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Athletics.Id, -2f, "Desmoralizado", false, false, true));
			Db.Get().effects.Add(effect);
			return effect;
		}

		private static Effect CreateStrongEffect(string id, string name, float penalty, float immunityPenalty)
		{
			Effect effect = new Effect(id, name, "A decoração ruim está sufocando as ambições deste Duplicante.", 0f, true, false, true, null, -1f, 0f, null, "");
			effect.Add(new AttributeModifier(Db.Get().Attributes.Botanist.Id, penalty, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Cooking.Id, penalty, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Learning.Id, penalty, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Machinery.Id, penalty, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Ranching.Id, penalty, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Construction.Id, -4f * penalty / -8f, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Digging.Id, -4f * penalty / -8f, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Art.Id, -2f * penalty / -8f, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Caring.Id, -2f * penalty / -8f, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Amounts.Stamina.deltaAttribute.Id, -0.083333336f * penalty / -8f, name, false, false, true));
			if (immunityPenalty != 0f)
			{
				effect.Add(new AttributeModifier(Db.Get().Attributes.Immunity.Id, immunityPenalty, name, false, false, true));
			}
			Db.Get().effects.Add(effect);
			return effect;
		}

		private static Effect CreateWeakEffect(string id, string name, float penalty)
		{
			Effect effect = new Effect(id, name, "A decoração sem graça tirou um pouco do brilho do entusiasmo deste Duplicante.", 0f, true, false, true, null, -1f, 0f, null, "");
			effect.Add(new AttributeModifier(Db.Get().Attributes.Botanist.Id, penalty, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Cooking.Id, penalty, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Learning.Id, penalty, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Machinery.Id, penalty, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Ranching.Id, penalty, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Art.Id, -2f * penalty / -4f, name, false, false, true));
			effect.Add(new AttributeModifier(Db.Get().Attributes.Caring.Id, -2f * penalty / -4f, name, false, false, true));
			Db.Get().effects.Add(effect);
			return effect;
		}

		public const string StressDebuffEffectId = "DecorDeathPoorDecorStress";

		public const string StrongDebuffEffectId = "DecorDeathJaded";

		public const string WeakDebuffEffectId = "DecorDeathUninspired";

		public const string ReducedStrongDebuffEffectId = "DecorDeathJadedReduced";

		public const string ReducedWeakDebuffEffectId = "DecorDeathUninspiredReduced";

		private const string StressDebuffName = "Demoralized";

		private const string StressDebuffTooltip = "Ambientes desagradáveis ​​estão estressando rapidamente este Duplicante.";

		private const string StrongDebuffName = "Jaded";

		private const string WeakDebuffName = "Sem inspiração";

		private const string ReducedSuffix = " (reduced)";

		private const string StrongDebuffTooltip = "Poor decor is stifling this Duplicant's ambitions";

		private const string WeakDebuffTooltip = "Lackluster decor has taken some of the shine off this Duplicant's enthusiasm";

		private const float StressPerCycle = 10f;

		private const float StressAthleticsPenalty = -2f;

		private const float StrongPenalty = -3f;

		private const float WeakPenalty = -1f;

		private const float ExtraDigConstructionPenalty = -2f;

		private const float CreativeMedicalPenalty = -2f;

		private const float StrongStaminaPerCyclePenalty = -10f;

		private const float StrongImmunityPenalty = -1f;

		private const float PenaltyReductionMultiplier = 0.25f;
	}
}
