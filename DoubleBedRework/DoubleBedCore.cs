using System;
using System.Reflection;
using HarmonyLib;
using TUNING;
using UnityEngine;
using System.Collections.Generic;


namespace DoubleBed
{
	// ==========================================================
	// 1) Def completo para o andar de cima
	// ==========================================================
	internal static class UpperBeds
	{
		private const string TAG = "[DoubleBed] ";

		private static readonly Dictionary<string, BuildingDef> cache = new Dictionary<string, BuildingDef>();


		public static BuildingDef Get(string animFile)
		{
			if (string.IsNullOrEmpty(animFile))
			{
				animFile = "doublebed_kanim";
			}

			BuildingDef cached;
			if (UpperBeds.cache.TryGetValue(animFile, out cached) && cached != null)
			{
				return cached;
			}

			BuildingDef real = Assets.GetBuildingDef(DoubleBedConfig.ID);
			if (real == null)
			{
				Debug.LogError(UpperBeds.TAG + "def real nao encontrado: " + DoubleBedConfig.ID);
				return null;
			}

			// Ja cria com a identidade do locator, e nao com a da cama de baixo.
			BuildingDef def = BuildingTemplates.CreateBuildingDef(
				DoubleBedConfig.ID, 2, 1, animFile, 10, 10f,
				BUILDINGS.CONSTRUCTION_MASS_KG.TIER3, MATERIALS.RAW_MINERALS, 1600f,
				BuildLocationRule.OnFloor, BUILDINGS.DECOR.NONE, NOISE_POLLUTION.NONE, 0.2f);

			// Copia TODOS os campos publicos do def real.
			// E isso que elimina os nulls: BuildingComplete, BuildingPreview,
			// BuildingUnderConstruction, CraftRecipe, EffectDescription, etc.
			int copied = 0;
			try
			{
				FieldInfo[] fields = typeof(BuildingDef).GetFields(BindingFlags.Public | BindingFlags.Instance);
				for (int i = 0; i < fields.Length; i++)
				{
					FieldInfo f = fields[i];
					if (f.IsInitOnly || f.IsLiteral)
					{
						continue;
					}
					f.SetValue(def, f.GetValue(real));
					copied++;
				}
			}
			catch (Exception e)
			{
				Debug.LogError(UpperBeds.TAG + "falha ao copiar campos do def: " + e);
			}

			// DEPOIS da copia: restaura o que precisa ser especifico do andar de cima.
			// A copia acima trouxe PrefabID/Tag/AnimFiles da cama de baixo.
			//def.PrefabID = DoubleBedUpperLocator.ID;
			//def.Tag = new Tag(DoubleBedUpperLocator.ID);
			def.ShowInBuildMenu = false;
			def.DebugOnly = true;
			def.Deprecated = false;

			KAnimFile anim = Assets.GetAnim(animFile);
			def.AnimFiles = new KAnimFile[]
			{
				(anim != null) ? anim : real.AnimFiles[0]
			};

			UpperBeds.cache[animFile] = def;

			Debug.Log(UpperBeds.TAG + "def criado anim=" + animFile +
				" camposCopiados=" + copied +
				" complete=" + (def.BuildingComplete != null) +
				" preview=" + (def.BuildingPreview != null) +
				" recipe=" + (def.CraftRecipe != null));

			return def;
		}}

	// ==========================================================
	// 2) Rede de seguranca: PlanScreen nunca derruba o clique
	// ==========================================================
	// [HarmonyPatch(typeof(PlanScreen), "RefreshCopyBuildingButton")]
	// internal static class PlanScreenGuard
	// {
	// 	// Finalizer captura qualquer excecao do metodo e a descarta.
	// 	// Nao precisamos conhecer a implementacao interna do PlanScreen.
	// 	private static Exception Finalizer(Exception __exception)
	// 	{
	// 		if (__exception != null)
	// 		{
	// 			Debug.LogWarning("PlanScreen.RefreshCopyBuildingButton falhou e foi ignorado: " +
	// 				__exception.GetType().Name + " / " + __exception.Message);
	// 		}
	// 		return null;
	// 	}
	// }

	// ==========================================================
	// 3) Icone e nome da cama de cima seguem a skin da de baixo
	// ==========================================================
	[HarmonyPatch(typeof(BuildingFacade), "ChangeBuilding")]
internal static class FacadeIconPatch
{
	private static void Postfix(BuildingFacade __instance)
	{
		global::DoubleBed.DoubleBed bed = __instance.GetComponent<global::DoubleBed.DoubleBed>();
		if (bed != null)
		{
			bed.SyncUpperIcon();
		}
	}
}
}