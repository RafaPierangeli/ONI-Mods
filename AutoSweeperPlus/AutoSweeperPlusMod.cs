using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
using UnityEngine;

namespace AutoSweeperPlus
{
	public class AutoSweeperPlusMod : UserMod2
	{
		internal static ModOptions Config;

		internal static ModOptions Options
		{
			get
			{
				if (Config == null)
					Config = POptions.ReadSettings<ModOptions>() ?? new ModOptions();
				return Config;
			}
		}

		public override void OnLoad(Harmony harmony)
		{
			PUtil.InitLibrary(true);
			new POptions().RegisterOptions(this, typeof(ModOptions));
			Config = POptions.ReadSettings<ModOptions>();
			if (Config == null)
				Config = new ModOptions();

			base.OnLoad(harmony);

			ArmVisuals.Install(harmony);
			PlantHuskBonus.Install(harmony);

			Log("carregado");
		}

		internal static void Log(string message)
		{
			Debug.Log("[AutoSweeperPlus] " + message);
		}

		internal static void Warn(string message)
		{
			Debug.LogWarning("[AutoSweeperPlus] " + message);
		}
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