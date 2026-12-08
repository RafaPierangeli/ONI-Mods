
using System.Collections.Generic;
using Klei.AI;
//using PeterHan.PLib.Options;

namespace ShowerPlus
{
	public class Effects
	{
		public static List<Effect> GenerateEffectsList()
		{
			return new List<Effect>
			{
				Effects.CreatePipOnShower()
			};
		}

		public static Effect CreatePipOnShower()
		{

			string name = STRINGS.DUPLICANTS.MODIFIERS.SHOWERPLUSEFFECT.NAME;
			string tooltip = STRINGS.DUPLICANTS.MODIFIERS.SHOWERPLUSEFFECT.TOOLTIP;

			//BlowDryerMod.options = POptions.ReadSettings<BlowDryerOptions>() ?? new BlowDryerOptions();
			Effect pipOnShower = new Effect("PipOnShower", name, tooltip, 120f, true, true, false, null, 0f, null)
			{
				SelfModifiers = new List<AttributeModifier>()
			};
			
			//bool moraleEnabled = BlowDryerMod.options.MoraleEnabled;
			//if (moraleEnabled)
			//{
				pipOnShower.SelfModifiers.Add(new AttributeModifier(Db.Get().Amounts.Stress.deltaAttribute.Id, -0.00833333f, name, false, false, true));
			//}
			return pipOnShower;
		}

		public const string PipOnShower = "PipOnShower";
	}
}