using System;
using System.Collections.Generic;
using HarmonyLib;
using STRINGS.MOD_HOLDCONSTRUCTION;
using UnityEngine;

namespace HoldConstruction
{
	// Token: 0x0200000E RID: 14
	[HarmonyPatch(typeof(Deconstructable))]
	public class Deconstructable_Patches : MonoBehaviour_Patches<Deconstructable>
	{
		// Token: 0x0600001F RID: 31 RVA: 0x0000270C File Offset: 0x0000090C
		[HarmonyPatch("OnRefreshUserMenu")]
		[HarmonyPostfix]
		public static void OnRefreshUserMenu_Postfix(Deconstructable __instance)
		{
			if (__instance == null)
			{
				return;
			}
			Deconstructable_Patches.AuxData auxData = __instance.GetAuxData(true);
			PriorityScreen priorityScreen = auxData.PriorityScreen;
			PriorityScreen_Patches.AuxData auxData2 = (priorityScreen != null) ? priorityScreen.GetAuxData(true) : null;
			global::Debug.Log(string.Format("In OnRefreshUserMenu for {0}, prioAux = {1}", __instance, auxData2));
			if (__instance.allowDeconstruction && __instance.chore != null)
			{
				global::Debug.Log("Enabling prioAux");
				if (auxData2 != null)
				{
					auxData2.Enable(ACTIONS.DECONSTRUCT_AND_HOLD.TOOLTIP, ACTIONS.DECONSTRUCT_AND_HOLD.TOOLTIP_OFF, "status_item_no_filter_set", __instance, auxData.WillHold);
					return;
				}
			}
			else
			{
				global::Debug.Log("Disabling prioAux");
				if (auxData2 != null)
				{
					auxData2.Disable();
				}
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000027AC File Offset: 0x000009AC
		[HarmonyPatch("CancelDeconstruction")]
		[HarmonyPostfix]
		public static void CancelDeconstruction_Postfix(Deconstructable __instance)
		{
			if (__instance == null)
			{
				return;
			}
			Deconstructable_Patches.AuxData auxData = __instance.GetAuxData(false);
			if (auxData == null)
			{
				return;
			}
			auxData.UpdateWillHold(false);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000027D8 File Offset: 0x000009D8
		[HarmonyPatch("SpawnItemsFromConstruction", new Type[]
		{
			typeof(float),
			typeof(byte),
			typeof(int),
			typeof(WorkerBase)
		})]
		[HarmonyPostfix]
		public static void SpawnItemsFromConstruction_Postfix(Deconstructable __instance, List<GameObject> __result)
		{
			Deconstructable_Patches.AuxData auxData = __instance.GetAuxData(false);
			bool? flag = (auxData != null) ? new bool?(auxData.WillHold) : null;
			if (flag != null && flag.GetValueOrDefault())
			{
				Building component = __instance.GetComponent<Building>();
				GameObject gameObject = component.Def.Instantiate(component.transform.position, component.Orientation, __instance.constructionElements, component.gameObject.layer);
				Constructable component2 = gameObject.GetComponent<Constructable>();
				Storage component3 = gameObject.GetComponent<Storage>();
				foreach (GameObject go in __result)
				{
					component3.Store(go, true, false, true, false);
				}
				component2.GetAuxData(true).OnPressHold();
				gameObject.GetComponent<KSelectable>().Select();
			}
		}

		// Token: 0x0200000F RID: 15
		public class AuxData : MonoBehaviour_Patches<Deconstructable>.BaseAuxData
		{
			// Token: 0x06000023 RID: 35 RVA: 0x000028CC File Offset: 0x00000ACC
			public void UpdateWillHold(bool value)
			{
				if (base.Target == null)
				{
					return;
				}
				if (value != this.WillHold)
				{
					global::Debug.Log(string.Format("Updating WillHold of {0} to {1}", base.Target, value));
					this.WillHold = value;
					if (value)
					{
						base.Target.GetComponent<KSelectable>().AddStatusItem(HoldConstructionMod.DeconstructAndHold, null);
					}
					else
					{
						base.Target.GetComponent<KSelectable>().RemoveStatusItem(HoldConstructionMod.DeconstructAndHold, false);
					}
					Deconstructable_Patches.OnRefreshUserMenu_Postfix(base.Target);
				}
			}

			// Token: 0x04000012 RID: 18
			public bool WillHold;

			// Token: 0x04000013 RID: 19
			public PriorityScreen PriorityScreen;
		}
	}
}
