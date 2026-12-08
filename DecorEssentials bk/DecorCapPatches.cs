using HarmonyLib;
using Klei.AI;
using STRINGS;
using UnityEngine;

namespace DecorEssentials
{
    // Mostra o valor real de decoração, ignorando o teto de 120

[HarmonyPatch(typeof(GameUtil), nameof(GameUtil.GetFormattedDecor))]
public static class RemoveDecorCap_Patch
{
    public static bool Prefix(float value, bool enforce_max, ref string __result)
    {
        if (!ConfigsClass.Configs.EnableRemoveDecorCap)
            return true;
        if (!enforce_max)
            return true;

        string arg = "";
        if (value > 0f)
            arg = "+";

        // Valor total real (sem clamp) + valor máximo configurado
        string total = string.Format(UI.OVERLAYS.DECOR.VALUE, arg, value);
        string max = string.Format(UI.OVERLAYS.DECOR.MAXIMUM_DECOR, arg, DecorMonitor.MAXIMUM_DECOR_VALUE);
        __result = total + " / " + max;

         // Hard Mode ativo: acrescenta o aviso numa nova linha
        if (ConfigsClass.Configs.EnableHardMode)
            __result += "\n" + DecorEssentials.ModStrings.HARDMODE_NOTICE;

        return false;
    }
}

     [HarmonyPatch(typeof(DecorDisplayer), nameof(DecorDisplayer.GetTooltip))]
public static class AddCapToVitalsTooltip_Patch
{
    static void Postfix(ref string __result, Amount master, AmountInstance instance)
    {
        if (!ConfigsClass.Configs.EnableDecorCapTooltip)
            return;

        if (instance.gameObject.GetSMI<DecorMonitor.Instance>() is DecorMonitor.Instance smi)
        {

            string maxText = string.Format(UI.OVERLAYS.DECOR.MAXIMUM_DECOR, "", DecorMonitor.MAXIMUM_DECOR_VALUE);
            if (__result.IndexOf(maxText, System.StringComparison.Ordinal) >= 0)
                return; // o jogo já mostrou o máximo — não duplica

            __result = string.Format(
                STRINGS.DUPLICANTS.ATTRIBUTES.QUALITYOFLIFE.DESC_FORMAT,
                __result, maxText);
        }
    }
}

[HarmonyPatch(typeof(OverlayModes.Decor))]
public static class OverlayModes_Decor_Color_Patch
{
    [HarmonyPatch(MethodType.Constructor)]
    [HarmonyPostfix]
    static void Postfix(OverlayModes.Decor __instance)
    {
        var condition = new OverlayModes.ColorHighlightCondition(
            (KMonoBehaviour dp) =>
            {
                if (dp == null)
                    return Color.black;

                int cell = Grid.PosToCell(
                    CameraController.Instance.baseCamera.ScreenToWorldPoint(
                        KInputManager.GetMousePos()));

                float decor = (dp as DecorProvider).GetDecorForCell(cell);

                if (decor > 0f)
                    return ConfigsClass.Configs.PositiveColor;
                if (decor < 0f)
                    return Color.Lerp(Color.black,
                        GlobalAssets.Instance.colorSet.decorHighlightNegative, 0.85f);
                return Color.black;
            },
            (KMonoBehaviour dp) => dp != null &&
                SelectToolHoverTextCard.highlightedObjects.Contains(dp.gameObject));

        Traverse.Create(__instance)
            .Field("highlightConditions")
            .SetValue(new OverlayModes.ColorHighlightCondition[] { condition });
    }
}
}