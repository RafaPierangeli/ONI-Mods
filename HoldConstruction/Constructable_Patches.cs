using System;
using HarmonyLib;
using STRINGS.MOD_HOLDCONSTRUCTION;

namespace HoldConstruction
{
	// Token: 0x0200000C RID: 12
	[HarmonyPatch(typeof(Constructable))]
	public class Constructable_Patches : MonoBehaviour_Patches<Constructable>
	{
		// Token: 0x06000017 RID: 23 RVA: 0x00002550 File Offset: 0x00000750
		[HarmonyPatch("OnRefreshUserMenu")]
		[HarmonyPostfix]
		public static void OnRefreshUserMenu_Postfix(Constructable __instance)
		{
			Constructable_Patches.AuxData auxData = __instance.GetAuxData(true);
			bool? flag = (auxData != null) ? new bool?(auxData.IsHeld) : null;
			if (flag != null && flag.GetValueOrDefault())
			{
				Game.Instance.userMenu.AddButton(__instance.gameObject, new KIconButtonMenu.ButtonInfo("action_rocket_restriction_controlled", ACTIONS.HOLD_CONSTRUCTION.NAME_OFF, new System.Action(auxData.OnPressUnhold), global::Action.Disconnect, null, null, null, ACTIONS.HOLD_CONSTRUCTION.TOOLTIP_OFF, true), 1f);
				return;
			}
			Game.Instance.userMenu.AddButton(__instance.gameObject, new KIconButtonMenu.ButtonInfo("action_rocket_restriction_controlled", ACTIONS.HOLD_CONSTRUCTION.NAME, new System.Action(auxData.OnPressHold), global::Action.Disconnect, null, null, null, ACTIONS.HOLD_CONSTRUCTION.TOOLTIP, true), 1f);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000262C File Offset: 0x0000082C
		[HarmonyPatch("PlaceDiggables")]
		[HarmonyPostfix]
		public static void PlaceDiggables_Postfix(Constructable __instance, ref Chore ___buildChore)
		{
			Constructable_Patches.AuxData auxData = __instance.GetAuxData(true);
			bool? flag = (auxData != null) ? new bool?(auxData.IsHeld) : null;
			if (flag != null && flag.GetValueOrDefault())
			{
				if (___buildChore != null)
				{
					___buildChore.Cancel("Construction held");
					___buildChore = null;
				}
				__instance.GetComponent<KSelectable>().SetStatusItem(Db.Get().StatusItemCategories.Main, HoldConstructionMod.ConstructionHeld, null);
			}
		}

		// Token: 0x0200000D RID: 13
		public class AuxData : MonoBehaviour_Patches<Constructable>.BaseAuxData
		{
			// Token: 0x0600001A RID: 26 RVA: 0x000021A6 File Offset: 0x000003A6
			public void OnPressHold()
			{
				this.UpdateHeld(true);
			}

			// Token: 0x0600001B RID: 27 RVA: 0x000021AF File Offset: 0x000003AF
			public void OnPressUnhold()
			{
				this.UpdateHeld(false);
			}

			// Token: 0x0600001C RID: 28 RVA: 0x000026A0 File Offset: 0x000008A0
			private void UpdateHeld(bool value)
			{
				if (this.IsHeld != value)
				{
					this.IsHeld = value;
					if (!value)
					{
						base.Target.GetComponent<KSelectable>().RemoveStatusItem(HoldConstructionMod.ConstructionHeld, false);
					}
					AccessTools.Method(typeof(Constructable), "PlaceDiggables", null, null).Invoke(base.Target, new object[0]);
					Constructable_Patches.OnRefreshUserMenu_Postfix(base.Target);
				}
			}

			// Token: 0x0600001D RID: 29 RVA: 0x000021B8 File Offset: 0x000003B8
			public override string ToString()
			{
				return string.Format("{0} {{ {1} = {2} }}", base.ToString(), "IsHeld", this.IsHeld);
			}

			// Token: 0x04000011 RID: 17
			public bool IsHeld;
		}
	}
}
