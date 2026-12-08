using System;
using HarmonyLib;
using STRINGS;
using STRINGS.MOD_HOLDCONSTRUCTION;

namespace HoldConstruction
{
	// Token: 0x02000018 RID: 24
	[HarmonyPatch(typeof(HoverTextConfiguration))]
	public class HoverTextConfiguration_Patches : MonoBehaviour_Patches<HoverTextConfiguration>
	{
		
		// [HarmonyPatch("DrawInstructions")]
		// [HarmonyPostfix]
		// public static void DrawInstructions_Postfix(HoverTextConfiguration __instance, HoverTextScreen screen, HoverTextDrawer drawer)
		// {
		// 	HoverTextConfiguration_Patches.AuxData auxData = __instance.GetAuxData(false);
		// 	if (auxData != null && auxData.altText != null)
		// 	{
		// 		TextStyleSetting standard = __instance.Styles_Instruction.Standard;
		// 		string text = (GameUtil.ActionToBinding(global::Action.AlternateView).mKeyCode == KKeyCode.LeftAlt) ? Modifier.Alt.ToString() : GameUtil.GetActionString(global::Action.AlternateView);
		// 		if (!KInputManager.currentControllerIsGamepad)
		// 		{
		// 			text = "[" + text + "]";
		// 		}
		// 		drawer.NewLine(26);
		// 		drawer.DrawText(UI.FormatAsHotkey(text) + " + ", standard);
		// 		drawer.DrawIcon(screen.GetSprite("icon_mouse_left"), 20);
		// 		drawer.DrawText(auxData.altText, standard);
		// 	}
		// }
		[HarmonyPatch("DrawInstructions")]
[HarmonyPostfix]
public static void DrawInstructions_Postfix(HoverTextConfiguration __instance, HoverTextScreen screen, HoverTextDrawer drawer)
{
    HoverTextConfiguration_Patches.AuxData auxData = null;
    try
    {
        auxData = __instance.GetAuxData(false);
    }
    catch (InvalidCastException)
    {
        auxData = null; // nunca derruba o jogo
    }
    if (auxData == null || auxData.altText == null)
        return;
    try
    {
        TextStyleSetting standard = __instance.Styles_Instruction.Standard;
        string text = (GameUtil.ActionToBinding(global::Action.AlternateView).mKeyCode == KKeyCode.LeftAlt) ? Modifier.Alt.ToString() : GameUtil.GetActionString(global::Action.AlternateView);
        if (!KInputManager.currentControllerIsGamepad)
            text = "[" + text + "]";
        drawer.NewLine(26);
        drawer.DrawText(UI.FormatAsHotkey(text) + " + ", standard);
        drawer.DrawIcon(screen.GetSprite("icon_mouse_left"), 20);
        drawer.DrawText(auxData.altText, standard);
    }
    catch (Exception e)
    {
        Debug.LogWarning("[HoldConstruction] Erro ao desenhar instrução: " + e.Message);
    }
}

		
		[HarmonyPatch(typeof(BuildToolHoverTextCard), "UpdateHoverElements")]
		[HarmonyPrefix]
		public static void BuildToolHoverTextCard_UpdateHoverElements_Prefix(BuildToolHoverTextCard __instance)
		{
			__instance.GetAuxData(true).altText = ACTIONS.HOLD_CONSTRUCTION.NAME.ToString().ToUpper();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000237B File Offset: 0x0000057B
		[HarmonyPatch(typeof(DeconstructToolHoverTextCard), "UpdateHoverElements")]
		[HarmonyPrefix]
		public static void DeconstructToolHoverTextCard_UpdateHoverElements_Prefix(DeconstructToolHoverTextCard __instance)
		{
			__instance.GetAuxData(true).altText = ACTIONS.DECONSTRUCT_AND_HOLD.NAME.ToString().ToUpper();
		}

		
		public class AuxData : MonoBehaviour_Patches<HoverTextConfiguration>.BaseAuxData
		{
			
			public string altText;
		}
	}
}
