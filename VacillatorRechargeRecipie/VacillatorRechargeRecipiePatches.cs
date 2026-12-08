using System.Collections.Generic;
using HarmonyLib;
using STRINGS;
using UnityEngine;


namespace VacillatorRechargeRecipie
{
   
	[HarmonyPatch(typeof(SupermaterialRefineryConfig), "ConfigureBuildingTemplate")]
	public static class Vacillator_Recharge_Recipe
	{
		public static void Postfix()
		{
			Tag material = SimHashes.Fullerene.CreateTag();
			Tag material2 = SimHashes.Aluminum.CreateTag();
			Tag material3 = SimHashes.Steel.CreateTag();
			Tag material4 = SimHashes.Niobium.CreateTag();
			Tag material5 = TagManager.Create("GeneShufflerRecharge");
			ComplexRecipe.RecipeElement[] array = new ComplexRecipe.RecipeElement[]
			{
				new ComplexRecipe.RecipeElement(material, 25f),
				new ComplexRecipe.RecipeElement(material2, 25f),
				new ComplexRecipe.RecipeElement(material3, 250f),
				new ComplexRecipe.RecipeElement(material4, 250f)
			};
			ComplexRecipe.RecipeElement[] array2 = new ComplexRecipe.RecipeElement[]
			{
				new ComplexRecipe.RecipeElement(material5, 1f, ComplexRecipe.RecipeElement.TemperatureOperation.Heated, false)
			};
			ComplexRecipe complexRecipe = new ComplexRecipe(ComplexRecipeManager.MakeRecipeID("SupermaterialRefinery", array, array2), array, array2);
			complexRecipe.time = 60f;
			complexRecipe.nameDisplay = ComplexRecipe.RecipeNameDisplay.Result;
			complexRecipe.description = ITEMS.INDUSTRIAL_PRODUCTS.GENE_SHUFFLER_RECHARGE.DESC;
			complexRecipe.fabricators = new List<Tag>
			{
				TagManager.Create("SupermaterialRefinery")
			};
		}
	}
}