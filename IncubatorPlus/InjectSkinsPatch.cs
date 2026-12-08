using System;
using Database;
using HarmonyLib;

namespace IncubatorPlus
{
	[HarmonyPatch(typeof(BuildingFacades), "PostProcess")]
	public static class InjectSkinsPatch
	{
		public static void Postfix(BuildingFacades __instance)
		{
			for (int i = 0; i < SkinRegistry.All.Length; i++)
			{
				try
				{
					InjectSkinsPatch.Inject(__instance, SkinRegistry.All[i]);
				}
				catch (Exception ex)
				{
					string str = "[IncubatorPlus] failed to add ";
					string id = SkinRegistry.All[i].Id;
					string str2 = ": ";
					Exception ex2 = ex;
					Debug.LogError(str + id + str2 + ((ex2 != null) ? ex2.ToString() : null));
				}
			}
		}

		private static void Inject(BuildingFacades facades, SkinDef skin)
		{
			if (facades.TryGet(skin.Id) != null)
			{
				return;
			}
			BuildingDef buildingDef = Assets.GetBuildingDef(skin.PrefabId);
			if (buildingDef == null)
			{
				Debug.LogWarning("[IncubatorPlus] building not found: " + skin.PrefabId + " for " + skin.Id);
				return;
			}
			if (Assets.GetAnim(skin.AnimFile) == null)
			{
				Debug.LogWarning("[IncubatorPlus] anim not found: " + skin.AnimFile);
				return;
			}
			facades.Add(skin.Id, skin.Name, skin.Description, PermitRarity.Universal, skin.PrefabId, skin.AnimFile, null, new string[0], new string[0], null);
			BuildingFacadeResource buildingFacadeResource = facades.TryGet(skin.Id);
			if (buildingFacadeResource == null)
			{
				Debug.LogWarning("[IncubatorPlus] Add() did not register " + skin.Id);
				return;
			}
			buildingFacadeResource.Init();
			if (Db.Get().Permits.TryGet(skin.Id) == null)
			{
				Db.Get().Permits.Add(buildingFacadeResource);
			}
			Debug.Log(string.Concat(new string[]
			{
				"[IncubatorPlus] facade added: ",
				skin.Id,
				" (anim ",
				skin.AnimFile,
				") defFacades=",
				buildingDef.AvailableFacades.Count.ToString(),
				" permit=",
				(Db.Get().Permits.TryGet(skin.Id) != null).ToString()
			}));
		}
	}
}
