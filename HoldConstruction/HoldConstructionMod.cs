using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using KMod;
using STRINGS.MOD_HOLDCONSTRUCTION;
using UnityEngine;

namespace HoldConstruction
{
	// Token: 0x02000015 RID: 21
	public class HoldConstructionMod : UserMod2
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002313 File Offset: 0x00000513
		internal static StatusItem ConstructionHeld
		{
			get
			{
				return BuildingStatusItems.Get().ConstructionHeld;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000033 RID: 51 RVA: 0x0000231F File Offset: 0x0000051F
		internal static StatusItem DeconstructAndHold
		{
			get
			{
				return BuildingStatusItems.Get().DeconstructAndHold;
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000029D0 File Offset: 0x00000BD0
		public override void OnLoad(Harmony harmony)
		{
			ModUtil.RegisterForTranslation(typeof(STATUSITEMS));
			base.OnLoad(harmony);
            HoldConstructionToolAction.Register();
        
			string text = Localization.GetCurrentLanguageCode().Replace("_klei", "");
			string text2 = Path.Combine(base.path, "translations", text + ".po");
			if (File.Exists(text2))
			{
				global::Debug.Log("Loading default translations for " + text + " at " + text2);
				Localization.OverloadStrings(Localization.LoadStringsFile(text2, false));
				Localization.RegisterForTranslation(typeof(STATUSITEMS));
				return;
			}
			global::Debug.Log("No default translations for " + text);
		}

		// Token: 0x02000016 RID: 22
		[HarmonyPatch(typeof(KInputController))]
		public class KInputController_Patches
		{
			// Token: 0x06000036 RID: 54 RVA: 0x00002A70 File Offset: 0x00000C70
			[HarmonyPatch("GenerateActionFlagTable")]
			[HarmonyPrefix]
			public static void GenerateActionFlagTable_Prefix(List<KInputBinding> ___mBindings, ref int __state)
			{
				Modifier modifier = Modifier.None;
				__state = ___mBindings.Count;
				foreach (KInputBinding kinputBinding in ___mBindings)
				{
					if (kinputBinding.mAction == global::Action.AlternateView)
					{
						modifier = kinputBinding.mModifier;
						break;
					}
				}
				if (modifier == Modifier.None)
				{
					global::Debug.LogWarning("HoldConstruction: could not find modifiers for AlternateView binding!");
					__state = 0;
					return;
				}
				___mBindings.Add(new KInputBinding(KKeyCode.Mouse0, modifier, global::Action.MouseLeft));
				___mBindings.Add(new KInputBinding(KKeyCode.Mouse0, (Modifier)5, global::Action.ShiftMouseLeft));
			}

			// Token: 0x06000037 RID: 55 RVA: 0x00002333 File Offset: 0x00000533
			[HarmonyPatch("GenerateActionFlagTable")]
			[HarmonyPostfix]
			public static void GenerateActionFlagTable_Postfix(List<KInputBinding> ___mBindings, int __state)
			{
				if (__state != 0 && ___mBindings.Count != __state + 2)
				{
					global::Debug.LogWarning("HoldConstruction: wrong number of bindings in GAFT postfix! Not removing bindings, possible memory leak");
					return;
				}
				___mBindings.RemoveRange(__state, 2);
			}
		}

		// Token: 0x02000017 RID: 23
		[HarmonyPatch(typeof(UserMenuScreen))]
		public class UserMenuScreen_Patches : MonoBehaviour_Patches<UserMenuScreen>
		{
			// Token: 0x06000039 RID: 57 RVA: 0x00002B0C File Offset: 0x00000D0C
			[HarmonyPatch("RefreshPrioritizable")]
			[HarmonyPostfix]
			public static void RefreshPrioritizable_Postfix(GameObject ___selected, UserMenuScreen __instance, PriorityScreen ___priorityScreen)
			{
				PriorityScreen_Patches.AuxData auxData = ___priorityScreen.GetAuxData(true);
				global::Debug.Log(string.Format("In RefreshPrioritizable for {0}, PS AUX = {1} ({2}, {3})", new object[]
				{
					___selected,
					auxData,
					(auxData != null) ? auxData.PrefixButtonContainer : null,
					(auxData != null) ? new bool?(auxData.enabled) : null
				}));
				if (___priorityScreen.isActiveAndEnabled)
				{
					Deconstructable component = ___selected.GetComponent<Deconstructable>();
					if (component)
					{
						component.GetAuxData(true).PriorityScreen = ___priorityScreen;
						Deconstructable_Patches.OnRefreshUserMenu_Postfix(component);
						return;
					}
					auxData.Disable();
				}
			}
		}
	}
}
