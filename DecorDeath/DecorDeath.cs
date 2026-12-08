using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
using HarmonyLib;
using KMod;

namespace DecorDeath
{
	public class DecorDeath : UserMod2
	{
		public override void OnLoad(Harmony harmony)
		{
            PUtil.InitLibrary(true);
            new POptions().RegisterOptions(this, typeof(DecorDeathOptions));
            ConfigsClass.ReadSettings();
			base.OnLoad(harmony);
		}
	}
}
