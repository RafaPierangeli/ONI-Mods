using System;
using System.Collections.Generic;
using HarmonyLib;
using KMod;

namespace CritterProofDoors
{
	public class CritterProofDoors : UserMod2
	{
		public override void OnLoad(Harmony harmony)
		{
			CritterProofDoors.config = new ConfigManager().LoadConfig<Config>(new Config());
			base.OnLoad(harmony);
		}


		private static void RemoveDebugCells(int cell)
		{
			if (CritterProofDoors.critterProofDoorCells.ContainsKey(cell))
			{
				foreach (int key in CritterProofDoors.critterProofDoorCells.GetValueSafe(cell))
				{
					if (CritterProofDoors.critterProofDoorCells.ContainsKey(key))
					{
						CritterProofDoors.critterProofDoorCells.Remove(key);
					}
				}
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


		private static Dictionary<int, int[]> critterProofDoorCells = new Dictionary<int, int[]>();

		public static Config config;


		[HarmonyPatch(typeof(BuildingComplete), "OnSpawn")]
		public static class BuildingComplete_OnSpawn_Patch
		{
			public static void Postfix(BuildingComplete __instance)
			{
				if (CritterProofDoors.config.TreatDefaultDoorsAsCritterProof)
				{
					return;
				}
				if (__instance.Def.name.ToUpper().Contains("CRITTERPROOF"))
				{
					foreach (int key in __instance.PlacementCells)
					{
						if (!CritterProofDoors.critterProofDoorCells.ContainsKey(key))
						{
							CritterProofDoors.critterProofDoorCells.Add(key, __instance.PlacementCells);
						}
					}
				}
			}
		}

		[HarmonyPatch(typeof(Deconstructable), "TriggerDestroy", new Type[]
		{
			typeof(float),
			typeof(byte),
			typeof(int),
			typeof(WorkerBase)
		})]
		public static class Deconstructable_TriggerDestroy_Patch
		{
			public static void Postfix(Deconstructable __instance)
			{
				if (CritterProofDoors.config.TreatDefaultDoorsAsCritterProof)
				{
					return;
				}
				if (__instance.name.ToUpper().Contains("CRITTERPROOF") && __instance.transform != null)
				{
					CritterProofDoors.RemoveDebugCells(__instance.GetComponent<Building>().PlacementCells[0]);
				}
			}
		}

		[HarmonyPatch(typeof(SandboxDestroyerTool), "OnPaintCell")]
		public static class SandboxDestroyerTool_OnPaintCell_Patch
		{
			// Token: 0x06000026 RID: 38 RVA: 0x00002123 File Offset: 0x00000323
			public static void Postfix(int cell)
			{
				if (CritterProofDoors.config.TreatDefaultDoorsAsCritterProof)
				{
					return;
				}
				CritterProofDoors.RemoveDebugCells(cell);
			}
		}

		[HarmonyPatch(typeof(CreaturePathFinderAbilities), "TraversePath")]
		public static class CreaturePathFinderAbilities_TraversePath_Patch
		{
			public static void Postfix(ref bool __result, ref PathFinder.PotentialPath path)
			{
				int cell = path.cell;
				bool flag;
				if (CritterProofDoors.config.TreatDefaultDoorsAsCritterProof)
				{
					flag = ((Grid.BuildMasks[cell] & Grid.BuildFlags.Door) > ~(Grid.BuildFlags.Solid | Grid.BuildFlags.Foundation | Grid.BuildFlags.Door | Grid.BuildFlags.DupePassable | Grid.BuildFlags.DupeImpassable | Grid.BuildFlags.CritterImpassable | Grid.BuildFlags.FakeFloor));
				}
				else
				{
					flag = CritterProofDoors.critterProofDoorCells.ContainsKey(cell);
				}
				if (__result && flag)
				{
					__result = false;
				}
			}
		}

		[HarmonyPatch(typeof(PauseScreen), "OnQuit")]
		public static class PauseScreen_OnQuit_Patch
		{
			public static void Postfix()
			{
				CritterProofDoors.critterProofDoorCells.Clear();
			}
		}
	}
}
