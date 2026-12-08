using System.Collections.Generic;
using Klei.AI;

namespace IncubatorPlus
{
	public class IncubatorPlusEffects
	{
		public static List<Effect> GenerateEffectsList()
		{
			return new List<Effect>
			{
				IncubatorPlusEffects.IncubatorEffects(),
				IncubatorRoomEffects(),
				IncubatorWildnessEffect()
			};
		}

		public static Effect IncubatorEffects()
		{

			string name = MODSTRINGS.CREATURES.MODIFIERS.INCUBATOR_BONUS.NAME;
			string tooltip = MODSTRINGS.CREATURES.MODIFIERS.INCUBATOR_BONUS.TOOLTIP;

			Effect incubatorBonus = new Effect("IncubatorBonus", name, tooltip, 0f, true, true, false, null, -1f, null)
			{
				SelfModifiers = new List<AttributeModifier>()
			};
			incubatorBonus.SelfModifiers.Add(new AttributeModifier(Db.Get().Amounts.Incubation.deltaAttribute.Id, 0.0333334f, name, false, false, false));

			return incubatorBonus;
		}

		public static Effect IncubatorRoomEffects()
		{

			string name = MODSTRINGS.CREATURES.MODIFIERS.INCUBATOR_ROOM.NAME;
			string tooltip = MODSTRINGS.CREATURES.MODIFIERS.INCUBATOR_ROOM.TOOLTIP;

			Effect incubatorRoomBonus = new Effect("IncubatorRoomBonus", name, tooltip, 0f, true, true, false, null, -1f, null)
			{
				SelfModifiers = new List<AttributeModifier>()
			};
			incubatorRoomBonus.SelfModifiers.Add(new AttributeModifier(Db.Get().Amounts.Incubation.deltaAttribute.Id, 0.016667f, name, false, false, false));

			return incubatorRoomBonus;
		}

		public static Effect IncubatorWildnessEffect()
		{
			string name = MODSTRINGS.CREATURES.MODIFIERS.INCUBATOR_WILDNESS.NAME;
			string tooltip = MODSTRINGS.CREATURES.MODIFIERS.INCUBATOR_WILDNESS.TOOLTIP;

			Effect incubatorWildnessDown = new Effect("IncubatorWildnessDown", name, tooltip, 0f, true, true, false, null, -1f, 0f, null, "");

			incubatorWildnessDown.Add(new AttributeModifier(
				Db.Get().Amounts.Wildness.deltaAttribute.Id,
				-0.016667f,   // ver cálculo abaixo
				name,
				false,        // aditivo
				false,
				false));

			return incubatorWildnessDown;
		}

		public const string IncubatorBonusID = "IncubatorBonus";

		public const string IncubatorRoomBonusID = "IncubatorRoomBonus";

		public const string IncubatorWildnessDownID = "IncubatorWildnessDown";
	}
}