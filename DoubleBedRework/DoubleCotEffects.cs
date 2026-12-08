using Klei.AI;

namespace DoubleBed
{
	internal static class DoubleCotEffects
	{
		public const string MORALE_ID = "DoubleCotRoomMorale";
		public const string STAMINA_ID = "DoubleRoomStamina";
		public const string BED_STAMINA_ID = "DoubleCotStamina";
		public const float DURATION = 600f;
		public const float MORALE_BONUS = 3f;        // +3 moral
		public const float STAMINA_MULTIPLIER = 0.333334f;
		public const float DOUBLEBED_STAMINA_MULTIPLIER = 0.166667f;
		private const string MORALE_STOMP_GROUP = "Bedroom";

		public static void Register()
		{
			if (Db.Get().effects.Exists(MORALE_ID))
			{
				return;
			}

			// ── Moral ──
			Effect morale = new Effect(
				MORALE_ID,
				STRINGS.DUPLICANTS.MODIFIERS.DOUBLECOTROOMMORALE.NAME,
				STRINGS.DUPLICANTS.MODIFIERS.DOUBLECOTROOMMORALE.TOOLTIP,
				DURATION,
				true,
				false,
				false,
	stompGroup: MORALE_STOMP_GROUP);

			morale.Add(new AttributeModifier(
				"QualityOfLife",
				MORALE_BONUS,
				STRINGS.DUPLICANTS.MODIFIERS.DOUBLECOTROOMMORALE.NAME));

			Db.Get().effects.Add(morale);

			// ── Vigor ───
			Effect stamina = new Effect(
				STAMINA_ID,
				STRINGS.DUPLICANTS.MODIFIERS.DOUBLEROOMSTAMINA.NAME,
				STRINGS.DUPLICANTS.MODIFIERS.DOUBLEROOMSTAMINA.TOOLTIP,
				DURATION,
				true,
				false,
				false);


			stamina.Add(new AttributeModifier(
				Db.Get().Amounts.Stamina.deltaAttribute.Id,
				STAMINA_MULTIPLIER,
				STRINGS.DUPLICANTS.MODIFIERS.DOUBLEROOMSTAMINA.NAME,
				false, false, true));   // is_multiplier

			Db.Get().effects.Add(stamina);

			Effect doubleBedStamina = new Effect(
				BED_STAMINA_ID,
				STRINGS.DUPLICANTS.MODIFIERS.DOUBLECOTSTAMINA.NAME,
				STRINGS.DUPLICANTS.MODIFIERS.DOUBLECOTSTAMINA.TOOLTIP,
				DURATION,
				true,
				false,
				false,
				null,
				0f,
				null);

			doubleBedStamina.Add(new AttributeModifier(
				Db.Get().Amounts.Stamina.deltaAttribute.Id,
				DOUBLEBED_STAMINA_MULTIPLIER,
				STRINGS.DUPLICANTS.MODIFIERS.DOUBLECOTSTAMINA.NAME,
				false, false, true));   // is_multiplier

			Db.Get().effects.Add(doubleBedStamina);
		}
	}
}