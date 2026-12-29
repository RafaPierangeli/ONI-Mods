using UnityEngine;

namespace NewSkills
{
    public static class DigEfficiencyPopup
    {
        private static readonly Color Red    = new Color(1f, 0.30f, 0.30f);
        private static readonly Color Yellow = new Color(1f, 0.85f, 0.20f);
        private static readonly Color Green  = new Color(0.40f, 1f, 0.40f);

        private const float Duration = 1.5f;

        // Chamado no Prefix, depois de calcular pct.
        // A cor vai no próprio texto (rich text do TMP), sem tocar no PopFX.
        public static void Show(GameObject digger, int pct)
        {
            if (digger == null || PopFXManager.Instance == null)
                return;

            string hex = ColorUtility.ToHtmlStringRGB(ColorFor(pct));
            string value = string.Format(
                ModStrings.DUPLICANTS.ATTRIBUTES.DIGGING_EFFICIENCY.POPUP, pct);
            string text = "<color=#" + hex + ">" + value + "</color>";

            PopFXManager.Instance.SpawnFX(
                PopFXManager.Instance.sprite_Resource, text, digger.transform, Duration, false);
        }

        // 50% = vermelho, 75% = amarelo, 100% = verde.
        public static Color ColorFor(int pct)
        {
            float t = Mathf.InverseLerp(50f, 100f, pct);
            return t < 0.5f
                ? Color.Lerp(Red, Yellow, t * 2f)
                : Color.Lerp(Yellow, Green, (t - 0.5f) * 2f);
        }
    }
}