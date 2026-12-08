
using System.Collections.Generic;
using Klei.AI;
using PeterHan.PLib.Options;

namespace BlowDryer
{
	public class Effects
	{
		public static List<Effect> GenerateEffectsList()
		{
			return new List<Effect>
			{
				Effects.CreateGreatHair()
			};
		}

		public static Effect CreateGreatHair()
		{

			string name = STRINGS.DUPLICANTS.MODIFIERS.GREATHAIR.NAME;
			string tooltip = STRINGS.DUPLICANTS.MODIFIERS.GREATHAIR.TOOLTIP;

			BlowDryerMod.options = POptions.ReadSettings<BlowDryerOptions>() ?? new BlowDryerOptions();
			Effect greatHair = new Effect("GreatHair", name, tooltip, 240f, true, true, false, null, 0f, null)
			{
				SelfModifiers = new List<AttributeModifier>()
			};
			bool decorEnabled = BlowDryerMod.options.DecorEnabled;
			if (decorEnabled)
			{
				greatHair.SelfModifiers.Add(new AttributeModifier(Db.Get().Attributes.Decor.Id, BlowDryerMod.options.Decor, name, false, false, true));
			}
			bool moraleEnabled = BlowDryerMod.options.MoraleEnabled;
			if (moraleEnabled)
			{
				greatHair.SelfModifiers.Add(new AttributeModifier(Db.Get().Attributes.QualityOfLife.Id, BlowDryerMod.options.Morale, name, false, false, true));
			}
			return greatHair;
		}

		public const string GreatHairId = "GreatHair";
	}
}