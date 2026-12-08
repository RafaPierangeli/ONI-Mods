using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;

namespace ViolentVolcano
{
	public class ViolentVolcanoMod : UserMod2
	{
		public override void OnLoad(Harmony harmony)
		{
			PUtil.InitLibrary(true);
			new POptions().RegisterOptions(this, typeof(ModOptions));
			ViolentVolcanoMod.Config = POptions.ReadSettings<ModOptions>();
			if (ViolentVolcanoMod.Config == null)
			{
				ViolentVolcanoMod.Config = new ModOptions();
			}
            base.OnLoad(harmony);

		}
		internal static ModOptions Config;

	}

	[HarmonyPatch(typeof(Localization), "Initialize")]
	public static class Localization_Initialize_Patch
	{
		public static void Postfix()
		{
			LocalisationUtil.Translate(typeof(STRINGS), true);
		}
	}

}
