using System;
using System.Collections.Generic;
using System.Reflection;
using Database;
using HarmonyLib;
using Klei.AI;
using KSerialization;
using STRINGS;
using TUNING;
using UnityEngine;
using UnityEngine.UI;

namespace DecorDeath
{
	public static class DecorDeathPatches
	{


		[HarmonyPatch(typeof(Localization), "Initialize")]
		public static class Localization_Initialize_Patch
		{
			public static void Postfix()
			{
				LocalisationUtil.Translate(typeof(STRINGS), true);
			}
		}

		[HarmonyPatch(typeof(Db), "Initialize")]
		internal static class DecorDeath_Db_Initialize_Patch
		{
			private static void Postfix()
			{
				DecorDeathBionics.Initialize();
				DecorDeathEffects.Initialize();
				DecorDeathStatusItems.Initialize();
			}
		}

		[HarmonyPatch(typeof(SkillsScreen), "GetRowPosition")]
		internal static class DecorDeath_SkillsScreen_GetRowPosition_Patch
		{

			private static void Postfix(SkillsScreen __instance, string skillID, ref float __result)
			{
				if (skillID != "DecorDeathBionicsD3")
				{
					return;
				}
				__result = __instance.GetRowPosition(Db.Get().Skills.BionicsD2.Id);
			}
		}

		[HarmonyPatch(typeof(CustomGameSettings), "OnPrefabInit")]
	internal static class DecorDeath_CustomGameSettings_OnPrefabInit_Patch
	{
		
		private static void Postfix(CustomGameSettings __instance)
		{
			DecorDeathCustomSettings.EnsureRegistered(__instance);
		}
	}

	[HarmonyPatch(typeof(BaseMinionConfig), "BaseOnSpawn")]
	internal static class DecorDeath_BaseMinionConfig_BaseOnSpawn_Patch
	{
		private static void Postfix(GameObject go)
		{
			go.AddOrGet<DecorDeathMesmerizedMonitor>();
			go.AddOrGet<DecorDeathNewHopeMonitor>();
			go.AddOrGet<DecorDeathDazzledMonitor>();
			go.AddOrGet<DecorDeathUninspiredMonitor>();
			DecorDeathMonitor.Instance smi = go.GetSMI<DecorDeathMonitor.Instance>();
			if (smi != null)
			{
				if (!smi.IsRunning())
				{
					smi.StartSM();
				}
				return;
			}
			StateMachineController component = go.GetComponent<StateMachineController>();
			if (component == null)
			{
				return;
			}
			new DecorDeathMonitor.Instance(component, new DecorDeathMonitor.Def()).StartSM();
		}
	}

	[HarmonyPatch(typeof(BreathMonitor), "UpdateRecoverBreathCell", new Type[]
	{
		typeof(BreathMonitor.Instance)
	})]
	internal static class DecorDeath_BreathMonitor_UpdateRecoverBreathCell_Patch
	{

		private static bool Prefix(BreathMonitor.Instance smi)
		{
			if (!smi.canRecoverBreath)
			{
				return false;
			}
			DecorDeathSafetyQuery decorDeathSafetyQuery = new DecorDeathSafetyQuery(Game.Instance.safetyConditions.RecoverBreathChecker, smi.GetComponent<KMonoBehaviour>(), int.MaxValue);
			decorDeathSafetyQuery.Reset();
			smi.navigator.RunQuery(decorDeathSafetyQuery);
			int num = decorDeathSafetyQuery.GetResultCell();
			if (!GasBreatherFromWorldProvider.GetBestBreathableCellAroundSpecificCell(num, GasBreatherFromWorldProvider.DEFAULT_BREATHABLE_OFFSETS, smi.breather).IsBreathable)
			{
				num = PathFinder.InvalidCell;
			}
			smi.sm.recoverBreathCell.Set(num, smi, false);
			return false;
		}
	}

	[HarmonyPatch(typeof(EffectInstance), "ResolveTooltip")]
	internal static class DecorDeath_EffectInstance_ResolveTooltip_Patch
	{

		private static bool Prefix(EffectInstance __instance, string str, object data, ref string __result)
		{
			if (__instance.effect.Id != "AnewHope" || !DecorDeathCustomSettings.HasGracePeriod())
			{
				return true;
			}
			__result = DecorDeathNewHope.BuildVanillaTooltip(__instance);
			return false;
		}
	}

	[HarmonyPatch(typeof(Game), "OnPrefabInit")]
	internal static class DecorDeath_Game_OnPrefabInit_Patch
	{
		private static void Postfix(Game __instance)
		{
			__instance.gameObject.AddOrGet<DecorDeathNotificationMonitor>();
		}
	}

	[HarmonyPatch(typeof(Game), "OnSpawn")]
	internal static class DecorDeath_Game_OnSpawn_Patch
	{

		private static void Postfix(Game __instance)
		{
			__instance.gameObject.AddOrGet<DecorDeathNotificationMonitor>().RefreshNow();
		}
	}

	[HarmonyPatch(typeof(NotificationScreen), "OnPrefabInit")]
	internal static class DecorDeath_NotificationScreen_OnPrefabInit_Patch
	{

		private static void Postfix(NotificationScreen __instance)
		{
			DecorDeathNotification.RegisterPrefab(__instance);
			Game instance = Game.Instance;
			if (instance == null)
			{
				return;
			}
			DecorDeathNotificationMonitor component = instance.gameObject.GetComponent<DecorDeathNotificationMonitor>();
			if (component == null)
			{
				return;
			}
			component.RefreshNow();
		}
	}

	[HarmonyPatch(typeof(WattsonMessage), "OnPrefabInit")]
	internal static class DecorDeath_WattsonMessage_OnPrefabInit_Patch
	{
		private static void Postfix(WattsonMessage __instance)
		{
			if (!DecorDeathWelcomeMessage.ShouldOverrideDefaultMessage())
			{
				return;
			}
			DecorDeath_WattsonMessage_OnPrefabInit_Patch.MessageField(__instance).SetText(DecorDeathWelcomeMessage.PlaceholderBody);
		}

		private static readonly AccessTools.FieldRef<WattsonMessage, LocText> MessageField = AccessTools.FieldRefAccess<WattsonMessage, LocText>("message");
	}

	}
}