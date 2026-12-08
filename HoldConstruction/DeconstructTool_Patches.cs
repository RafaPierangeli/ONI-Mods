using System;
using HarmonyLib;
using STRINGS.MOD_HOLDCONSTRUCTION;
using UnityEngine;

namespace HoldConstruction
{
	// Token: 0x02000010 RID: 16
	[HarmonyPatch(typeof(DeconstructTool))]
	public class DeconstructTool_Patches : MonoBehaviour_Patches<DeconstructTool>
	{
		// Token: 0x06000025 RID: 37
		[HarmonyPatch("OnActivateTool")]
		[HarmonyPostfix]
		public static void OnActivateTool_Postfix()
		{
			ToolMenu.Instance.PriorityScreen.GetAuxData(true).Enable(ACTIONS.DECONSTRUCT_AND_HOLD.TOOLTIP, ACTIONS.DECONSTRUCT_AND_HOLD.TOOLTIP_OFF, "status_item_no_filter_set", null, false);
		}

		// Token: 0x06000027 RID: 39
		[HarmonyPatch(typeof(DragTool), "OnKeyDown")]
		[HarmonyPrefix]
		public static void OnKeyDown_Prefix(DragTool __instance, KButtonEvent e)
		{
			if (!(__instance is DeconstructTool))
			{
				return;
			}
			if (!e.Consumed && e.TryConsume(global::Action.AlternateView))
			{
				ToolMenu.Instance.PriorityScreen.GetAuxData(true).Toggle(new bool?(true));
			}
		}

		// Token: 0x06000028 RID: 40
		[HarmonyPatch(typeof(DragTool), "OnKeyUp")]
		[HarmonyPrefix]
		public static void OnKeyUp_Prefix(DragTool __instance, KButtonEvent e)
		{
			if (!(__instance is DeconstructTool))
			{
				return;
			}
			if (!e.Consumed && e.TryConsume(global::Action.AlternateView))
			{
				ToolMenu.Instance.PriorityScreen.GetAuxData(true).Toggle(new bool?(false));
			}
		}

		// Token: 0x06000052 RID: 82
		[HarmonyPatch("OnDeactivateTool")]
		[HarmonyPrefix]
		public static void OnDeactivateTool_Prefix(DeconstructTool __instance, InterfaceTool new_tool)
		{
			ToolMenu.Instance.PriorityScreen.GetAuxData(true).Disable();
		}

		// Token: 0x06000053 RID: 83
		[HarmonyPatch("DeconstructCell")]
		[HarmonyPostfix]
		public static void DeconstructCell_Postfix(DeconstructTool __instance, int cell)
		{
			try
			{
				PriorityScreen priorityScreen = ToolMenu.Instance.PriorityScreen;
				if (!(priorityScreen == null))
				{
					PriorityScreen_Patches.AuxData prioAux = priorityScreen.GetAuxData(false);
					if (prioAux != null && prioAux.isOn)
					{
						for (int i = 0; i < 45; i++)
						{
							GameObject gameObject = Grid.Objects[cell, i];
							if (!(gameObject == null))
							{
								Deconstructable deconstructable = gameObject.GetComponent<Deconstructable>();
								if (!(deconstructable == null))
								{
									string filterLayerFromGameObject = __instance.GetFilterLayerFromGameObject(gameObject);
									if (__instance.IsActiveLayer(filterLayerFromGameObject))
									{
										Deconstructable_Patches.AuxData auxData = deconstructable.GetAuxData(true);
										if (auxData != null)
										{
											auxData.UpdateWillHold(true);
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception e)
			{
				global::Debug.LogWarning("HoldConstruction DeconstructCell_Postfix: " + e.Message);
			}
		}
	}
}
