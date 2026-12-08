using HarmonyLib;
using KMod;

namespace ArtifactCabinet
{
	public class ArtifactCabinetMod : UserMod2
	{
		public override void OnLoad(Harmony harmony)
		{
			base.OnLoad(harmony);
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