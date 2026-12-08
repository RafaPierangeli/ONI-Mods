// using System.Collections;
// using UnityEngine;

// namespace NewSkills
// {
//     // Host persistente para as coroutines de cor (o popup não é MonoBehaviour).
//     public class DigPopupHost : MonoBehaviour
//     {
//         private static DigPopupHost _instance;

//         public static DigPopupHost Instance
//         {
//             get
//             {
//                 if (_instance == null)
//                 {
//                     GameObject go = new GameObject("NewSkills_DigPopupHost");
//                     DontDestroyOnLoad(go);
//                     _instance = go.AddComponent<DigPopupHost>();
//                 }
//                 return _instance;
//             }
//         }
//     }

//     public static class DigEfficiencyPopup
//     {
//         private static readonly Color Red    = new Color(1f, 0.30f, 0.30f);
//         private static readonly Color Yellow = new Color(1f, 0.85f, 0.20f);
//         private static readonly Color Green  = new Color(0.40f, 1f, 0.40f);

//         private const float Duration = 1.5f;

//         // Chamado no Prefix, depois de calcular pct e antes do vanilla rodar.
//         public static void Show(GameObject digger, int pct)
//         {
//             if (digger == null || PopFXManager.Instance == null)
//                 return;

//             string text = string.Format(ModStrings.DUPLICANTS.ATTRIBUTES.DIGGING_EFFICIENCY.POPUP, pct);
//             PopFX popFx = PopFXManager.Instance.SpawnFX(
//                 PopFXManager.Instance.sprite_Resource, text, digger.transform, Duration, false);

//             if (popFx == null)
//                 return;

//             DigPopupHost.Instance.StartCoroutine(Recolor(popFx, ColorFor(pct)));
//         }

//         // 50% = vermelho, 75% = amarelo, 100% = verde.
//         public static Color ColorFor(int pct)
//         {
//             float t = Mathf.InverseLerp(50f, 100f, pct);
//             return t < 0.5f
//                 ? Color.Lerp(Red, Yellow, t * 2f)
//                 : Color.Lerp(Yellow, Green, (t - 0.5f) * 2f);
//         }

//         // Aplica a cor depois que o PopFX inicializa, pelo tempo de vida do popup.
//         private static IEnumerator Recolor(PopFX popFx, Color color)
//         {
//             yield return null;

//             float elapsed = 0f;
//             while (elapsed < Duration && popFx != null)
//             {
//                 if (popFx.TextDisplay != null)
//                     popFx.TextDisplay.color = color;

//                 elapsed += Time.unscaledDeltaTime;
//                 yield return null;
//             }
//         }
//     }
// }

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