using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using TUNING;

namespace ArtifactCabinet
{
	public static class ArtifactCabinetPatches
	{
		[HarmonyPatch(typeof(GeneratedBuildings), nameof(GeneratedBuildings.LoadGeneratedBuildings))]
		public static class GeneratedBuildings_Load_Patch
		{
			private static void Prefix()
			{
				ModUtil.AddBuildingToPlanScreen("Base", ArtifactCabinetConfig.ID, "storage","StorageLocker",ModUtil.BuildingOrdering.Before);
			}
		}

		[HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
		public static class Db_Initialize_Patch
		{
			private static void Postfix()
			{
                BuildingUtils.AddBuildingToTech(ArtifactCabinetConfig.ID, "RenaissanceArt");
			}
		}

        private static readonly Tag[] ConveyableCategories = new Tag[]
		{
			GameTags.Artifact,
			GameTags.CharmedArtifact,
			GameTags.TerrestrialArtifact,
		};

		[HarmonyPatch(typeof(Assets), "TryAddSolidTransferArmConveyableTag")]
		public static class TryAddSolidTransferArmConveyableTag_Patch
		{
			// ⚠️ "Coneyable" com erro de digitacao e o nome REAL do campo.
			private static bool Prefix(
				ref KPrefabID prefab,
				ref HashSet<Tag> ___SolidTransferArmConeyableTags)
			{
				if (prefab == null)
					return true;

				bool isArtifact =
					Artifacts.IsArtifact(prefab.PrefabTag) ||
					prefab.HasAnyTags(ConveyableCategories);

				if (isArtifact)
					___SolidTransferArmConeyableTags.Add(prefab.PrefabTag);

				return true;   // deixa o vanilla adicionar as dele tambem
			}
		}

	}
}