using System;
using HarmonyLib;
using System.Collections.Generic;
using Database;
using Klei.AI;

using System.Linq;


namespace DoubleBed
{
	public class DoubleBedPatch
	{

		[HarmonyPatch(typeof(GeneratedBuildings), "LoadGeneratedBuildings")]
		public static class GeneratedBuildings_LoadGeneratedBuildings_Patch
		{
			public static void Prefix()
			{
				ModUtil.AddBuildingToPlanScreen("Furniture", DoubleBedConfig.ID, "beds", "Bed", ModUtil.BuildingOrdering.After);
			}
		}

		// [HarmonyPatch(typeof(Db), "Initialize")]
		// public class Db_Initialize_Patch
		// {
		// 	public static void Postfix()
		// 	{
		// 		//Strings.Add("STRINGS.DUPLICANTS.CHOREGROUPS.SUITS.NAME", "Suits Wearer");
		// 		BuildingUtils.AddBuildingToTech(DoubleBedConfig.ID, "InteriorDecor");
		// 	}
		// }

		[HarmonyPatch(typeof(Building), "CollectRequirementDescriptors")]
		public static class DoubleBedRequirementPatch
		{
			public static bool Prefix(BuildingDef def)
			{
				// Só atua nas definições do mod; prédios vanilla seguem o fluxo normal
				if (def == null || def.PrefabID == null || !def.PrefabID.StartsWith("DoubleBed"))
				{
					return true;
				}
				return def.BuildingComplete != null && def.BuildingComplete.GetComponent<BuildingComplete>() != null;
			}
		}


		[HarmonyPatch(typeof(Db), "Initialize")]
		internal static class DoubleCotRoomDbPatch
		{
			private static bool patched;

			private static void Postfix()
			{
				BuildingUtils.AddBuildingToTech(DoubleBedConfig.ID, "InteriorDecor");
				if (patched) return;
				patched = true;

				try
				{
					RoomTypes roomTypes = Db.Get().RoomTypes;

					// 1) Cria e registra a sala (equivale ao AddCustomSkills)
					DoubleCotEffects.Register();
					RoomType ours = DoubleCotRoom.Get();
					roomTypes.Add(ours);

					// 2) A unica insercao no vanilla (equivale ao RebalanceSkills).
					// O proprio jogo declara { Bedroom, PrivateBedroom } aqui.
					RoomType barracks = roomTypes.Barracks;
					List<RoomType> paths = new List<RoomType>(
						barracks.upgrade_paths ?? new RoomType[0]);

					if (!paths.Contains(ours))
					{
						paths.Add(ours);
						Traverse.Create(barracks).Property("upgrade_paths").SetValue(paths.ToArray());
						Debug.Log("[DoubleBed] Barracks.upgrade_paths = "
							+ string.Join(", ", paths.ConvertAll(p => p.Id).ToArray()));
					}
					string[] probe = { "BarracksStamina", "LuxuryBarracksStamina", "BedroomStamina",
				   "RoomBarracks", "RoomBedroom", "RoomPrivateBedroom" };

					foreach (string id in probe)
					{
						Effect e = Db.Get().effects.TryGet(id);
						if (e == null) { Debug.Log("[DB][stomp] " + id + " ausente"); continue; }
						Debug.Log("[DB][stomp] " + id
							+ " group=[" + (e.stompGroup ?? "null") + "]"
							+ " prio=" + e.stompPriority);
					}
				}
				catch (Exception e)
				{
					Debug.LogError("[DoubleBed] falha no postfix do Db: " + e);
				}
			}
		}

		[HarmonyPatch(typeof(ModifierSet))]
		[HarmonyPatch("Initialize")]
		public class ModifierSet_Initialize_Patch
		{
			public static void Postfix(ModifierSet __instance)
			{
				Effect effect = __instance.effects.Get("RoomPrivateBedroom");
				if (effect == null)
				{
					return;
				}
				//effect.duration = 1f;
				AttributeModifier attributeModifier = effect.SelfModifiers.FirstOrDefault<AttributeModifier>();
				if (attributeModifier == null)
				{
					return;
				}
				attributeModifier.SetValue(5f);

				Effect effect2 = __instance.effects.Get("BedroomStamina");
				if (effect2 == null)
				{
					return;
				}
				//effect.duration = 1f;
				AttributeModifier attributeModifier2 = effect2.SelfModifiers.FirstOrDefault<AttributeModifier>();
				if (attributeModifier2 == null)
				{
					return;
				}
				attributeModifier2.SetValue(0.50001f);
			}
		}


		// public static void AddCustomPerks()
		// {
			
		// 	Effect skillPerks = Db.Get().effects.Get();
		// }
	}

}

