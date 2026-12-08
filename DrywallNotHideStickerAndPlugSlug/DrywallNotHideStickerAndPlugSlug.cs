using HarmonyLib;
using KMod;

namespace DrywallNotHideStickerAndPlugSlug
{
	public class DrywallNotHidePatch
	{
		public class Mod_OnLoad : UserMod2
		{
			public override void OnLoad(Harmony harmony)
			{
				base.OnLoad(harmony);
			}
		}

		[HarmonyPatch(typeof(ExteriorWallConfig), "CreateBuildingDef")]
		public static class ExteriorWallConfig_CreateBuildingDef_Path
		{

			public static void Postfix(BuildingDef __result)
			{
				__result.SceneLayer = Grid.SceneLayer.LogicGatesFront;
			}
		}

		[HarmonyPatch(typeof(CrownMouldingConfig))]
		[HarmonyPatch("CreateBuildingDef")]
		public static class CrownMouldingConfig_Patch
		{
			public static void Postfix(ref BuildingDef __result)
			{
				__result.PermittedRotations = PermittedRotations.R360;
			}
		}


		[HarmonyPatch(typeof(ThermalBlockConfig), "CreateBuildingDef")]
		public static class ThermalBlockConfig_CreateBuildingDef_Path
		{

			public static void Postfix(BuildingDef __result)
			{
				__result.SceneLayer = Grid.SceneLayer.LogicGatesFront;
			}
		}

		[HarmonyPatch(typeof(StickerBomb), "OnSpawn")]
		public static class StickerBomb_OnSpawn_LayerFix
		{

			public static void Postfix(StickerBomb __instance)
			{
				KBatchedAnimController component = __instance.GetComponent<KBatchedAnimController>();
				if (component == null)
				{
					return;
				}
				component.SetSceneLayer(Grid.SceneLayer.GasFront);
			}
		}


		[HarmonyPatch(typeof(ConduitSleepStates), "GetSleepingLayer")]
		public static class ConduitSleepStates_GetSleepingLayer_Patch
		{

			public static void Postfix(ref Grid.SceneLayer __result)
			{
				__result = Grid.SceneLayer.GasFront;
			}
		}
	}
}