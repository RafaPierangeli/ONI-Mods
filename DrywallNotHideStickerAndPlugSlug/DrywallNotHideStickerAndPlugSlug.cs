using HarmonyLib;
using KMod;
using UnityEngine;
using System.Collections.Generic;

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
				__result.SceneLayer = Grid.SceneLayer.InteriorWall;
			}
		}

		[HarmonyPatch(typeof(CanvasConfig), "CreateBuildingDef")]
		public static class Canvas_Patch
		{
			public static void Postfix(BuildingDef __result)
			{
				__result.SceneLayer = Grid.SceneLayer.GasFront;
			}
		}

		[HarmonyPatch(typeof(CanvasWideConfig), "CreateBuildingDef")]
		public static class CanvasWide_Patch
		{
			public static void Postfix(BuildingDef __result)
			{
				__result.SceneLayer = Grid.SceneLayer.GasFront;
			}
		}

		[HarmonyPatch(typeof(WoodSculptureConfig), "CreateBuildingDef")]
		public static class WoodSculpture_Patch
		{
			public static void Postfix(BuildingDef __result)
			{
				__result.SceneLayer = Grid.SceneLayer.GasFront;
			}
		}

		[HarmonyPatch(typeof(CanvasTallConfig), "CreateBuildingDef")]
		public static class CanvasTall_Patch
		{
			public static void Postfix(BuildingDef __result)
			{
				__result.SceneLayer = Grid.SceneLayer.GasFront;
			}
		}

		[HarmonyPatch(typeof(LaunchPad.LaunchPadTower), "AddTowerRow")]
		public static class LaunchPadTower_AddTowerRow_Patch
		{
			private static readonly AccessTools.FieldRef<LaunchPad.LaunchPadTower, List<KBatchedAnimController>>
				Controllers = AccessTools.FieldRefAccess<LaunchPad.LaunchPadTower, List<KBatchedAnimController>>("towerAnimControllers");

			public static void Postfix(LaunchPad.LaunchPadTower __instance)
			{
				List<KBatchedAnimController> list = Controllers(__instance);
				if (list != null && list.Count > 0)
					list[list.Count - 1].SetSceneLayer(Grid.SceneLayer.GasFront);
			}
		}

		[HarmonyPatch(typeof(SplatWorkable), "OnSpawn")]
		public static class Splat_Patch
		{
			static void Postfix(SplatWorkable __instance)
			{
				KBatchedAnimController anim = __instance.GetComponent<KBatchedAnimController>();
				if (anim != null) anim.SetSceneLayer(Grid.SceneLayer.GasFront);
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
				__result.SceneLayer = Grid.SceneLayer.InteriorWall;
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