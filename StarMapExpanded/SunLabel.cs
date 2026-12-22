using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace StarMapExpanded
{
    /// <summary>
    /// Acesso à lista de rótulos do mapa estelar.
    ///
    /// ClusterNameDisplayScreen.Entry é classe PRIVADA aninhada, GetEntry é privado e
    /// m_entries é privado. O GravitasToolkit compila contra uma Assembly-CSharp
    /// publicizada (NStrip), por isso lá o acesso direto funciona. Aqui não, então
    /// tudo passa por reflection — e compila sem mexer no csproj.
    /// </summary>
    internal static class ClusterLabelAccess
    {
        private static bool resolved;
        private static FieldInfo entriesField;
        private static FieldInfo gridEntityField;
        private static FieldInfo displayGoField;

        internal static bool Ready { get { Resolve(); return entriesField != null && displayGoField != null; } }

        private static void Resolve()
        {
            if (resolved) return;
            resolved = true;

            entriesField = AccessTools.Field(typeof(ClusterNameDisplayScreen), "m_entries");

            Type entryType = typeof(ClusterNameDisplayScreen)
                .GetNestedType("Entry", BindingFlags.NonPublic);

            if (entryType != null)
            {
                gridEntityField = entryType.GetField("grid_entity",
                    BindingFlags.Public | BindingFlags.Instance);
                displayGoField = entryType.GetField("display_go",
                    BindingFlags.Public | BindingFlags.Instance);
            }

            if (entriesField == null || displayGoField == null)
                Debug.LogWarning("[StarMapExpanded] [LABEL] campos do ClusterNameDisplayScreen mudaram.");
        }

        /// <summary>O GameObject do rótulo de uma entidade, ou null.</summary>
        internal static GameObject DisplayFor(ClusterNameDisplayScreen screen, ClusterGridEntity entity)
        {
            Resolve();
            if (entriesField == null || gridEntityField == null || displayGoField == null) return null;
            if (screen == null || entity == null) return null;

            try
            {
                IList list = entriesField.GetValue(screen) as IList;
                if (list == null) return null;

                for (int i = 0; i < list.Count; i++)
                {
                    object entry = list[i];
                    if (entry == null) continue;
                    if (!ReferenceEquals(gridEntityField.GetValue(entry), entity)) continue;
                    return displayGoField.GetValue(entry) as GameObject;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [LABEL] DisplayFor: " + e.Message);
            }
            return null;
        }
    }

    // ----------------------------------------------------------------------

    /// <summary>
    /// Linha de lux e radiação sob o nome de cada asteroide no mapa estelar.
    ///
    /// Portado do SkyEvents (GravitasToolkit). Três armadilhas que só aparecem no original:
    ///  - LayoutElement.ignoreLayout = true: sem isso a linha entra no layout do nome e o empurra;
    ///  - ContentSizeFitter destruído no LocText clonado: sem isso o texto fica invisível;
    ///  - key = "" no clone: sem isso ele tenta resolver a chave do nome e mostra lixo.
    ///
    /// Sem patch em GetGridEntityNameTarget: a linha é filha do rectTransform do nome, então
    /// aparece e some junto com ele. O patch do Gravitas servia para manter os NOMES
    /// visíveis no zoom afastado — outra feature, que aqui não é necessária.
    /// </summary>
    internal static class SunLabel
    {
        internal const string LineName = "SME_SkyLine";

        internal static void RefreshAll()
        {
            ClusterNameDisplayScreen screen = ClusterNameDisplayScreen.Instance;
            if (screen == null || ClusterManager.Instance == null) return;

            foreach (WorldContainer world in ClusterManager.Instance.WorldContainers)
            {
                AsteroidGridEntity asteroid = world.GetComponent<AsteroidGridEntity>();
                if (asteroid != null && !world.IsModuleInterior)
                    screen.UpdateName(asteroid);
            }
        }

        internal static RectTransform LineParent(Transform root)
        {
            LocText name = root.GetComponentInChildren<LocText>(true);
            return name != null ? name.rectTransform : null;
        }

        internal static Transform MakeLine(Transform root)
        {
            LocText name = root.GetComponentInChildren<LocText>(true);
            RectTransform parent = LineParent(root);
            if (name == null || parent == null) return null;

            GameObject go = new GameObject(LineName, typeof(RectTransform));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);

            // Sem isto a linha participa do layout do nome e o desloca.
            go.AddComponent<LayoutElement>().ignoreLayout = true;

            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(300f, 22f);
            rt.anchoredPosition = Vector2.zero;

            HorizontalLayoutGroup row = go.AddComponent<HorizontalLayoutGroup>();
            row.childAlignment = TextAnchor.MiddleCenter;
            row.spacing = 3f;
            row.childForceExpandWidth = false;
            row.childForceExpandHeight = false;
            row.childControlWidth = true;
            row.childControlHeight = true;

            Part(rt, name, "overlay_lights", "Lux");

            GameObject gap = new GameObject("Gap", typeof(RectTransform), typeof(LayoutElement));
            gap.transform.SetParent(rt, false);
            gap.GetComponent<LayoutElement>().preferredWidth = 8f;

            Part(rt, name, "overlay_radiation", "Rads");

            return rt;
        }

        private static void Part(Transform parent, LocText like, string iconName, string name)
        {
            GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            iconGo.transform.SetParent(parent, false);

            Image image = iconGo.GetComponent<Image>();
            image.sprite = Assets.GetSprite(iconName);
            image.preserveAspect = true;
            image.raycastTarget = false;

            LayoutElement element = iconGo.GetComponent<LayoutElement>();
            element.preferredWidth = 20f;
            element.preferredHeight = 20f;

            LocText text = UnityEngine.Object.Instantiate(like, parent, false);
            text.name = name;

            foreach (Transform child in text.transform)
                UnityEngine.Object.Destroy(child.gameObject);

            text.key = "";   // sem isto o clone resolve a chave do nome e mostra lixo

            ContentSizeFitter fitter = text.GetComponent<ContentSizeFitter>();
            if (fitter != null) UnityEngine.Object.DestroyImmediate(fitter);

            text.fontSize = like.fontSize;
            text.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
            text.raycastTarget = false;

            text.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
        }
    }

    // ----------------------------------------------------------------------

    [HarmonyPatch(typeof(ClusterNameDisplayScreen), nameof(ClusterNameDisplayScreen.UpdateName))]
    internal static class ClusterNameDisplayScreen_UpdateName_Patch
    {
        public static void Postfix(ClusterNameDisplayScreen __instance, ClusterGridEntity representedObject)
        {
            try
            {
                if (!ClusterLabelAccess.Ready) return;
                if (representedObject == null) return;
                if (!(representedObject is AsteroidGridEntity)) return;

                GameObject display = ClusterLabelAccess.DisplayFor(__instance, representedObject);
                if (display == null) return;

                WorldContainer world = representedObject.GetComponent<WorldContainer>();
                Transform parent = SunLabel.LineParent(display.transform);

                Transform line = parent != null ? parent.Find(SunLabel.LineName) : null;

                if (!ModSettings.Current.ShowSkyReadings
                    || world == null || world.IsModuleInterior || parent == null)
                {
                    if (line != null) line.gameObject.SetActive(false);
                    return;
                }

                if (line == null) line = SunLabel.MakeLine(display.transform);
                if (line == null) return;
                line.gameObject.SetActive(true);

                Transform luxT = line.Find("Lux");
                Transform radT = line.Find("Rads");

                if (luxT != null)
                {
                    LocText lux = luxT.GetComponent<LocText>();
                    if (lux != null) lux.text = GameUtil.GetFormattedLux(world.sunlight);
                }

                if (radT != null)
                {
                    LocText rad = radT.GetComponent<LocText>();
                    if (rad != null) rad.text = GameUtil.GetFormattedRads(world.cosmicRadiation);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [LABEL] linha: " + e.Message);
            }
        }
    }

    [HarmonyPatch]
    internal static class ClusterMapScreen_GetGridEntityNameTarget_Patch
    {
        private static FieldInfo nameTargetField;
        private static PropertyInfo nameTargetProperty;
        private static bool nameTargetResolved;
        private static bool warned;

        private static MethodBase TargetMethod()
            => AccessTools.Method(typeof(ClusterMapScreen), "GetGridEntityNameTarget",
                new[] { typeof(ClusterGridEntity) });

        public static bool Prepare()
        {
            bool ok = TargetMethod() != null;
            if (!ok)
                Debug.LogWarning("[StarMapExpanded] [LABEL] GetGridEntityNameTarget ausente; "
                    + "o rótulo só aparecerá com o zoom aproximado.");
            return ok;
        }

        public static void Postfix(ClusterMapScreen __instance, ClusterGridEntity entity, ref Transform __result)
        {
            if (__result != null) return;              // o jogo já resolveu
            if (__instance == null || entity == null) return;
            if (!(entity is AsteroidGridEntity)) return;

            try
            {
                ClusterMapVisualizer vis = __instance.GetEntityVisAnim(entity);
                if (vis == null) return;

                Transform target = NameTarget(vis);
                if (target != null) __result = target;
            }
            catch (Exception e)
            {
                if (!warned)
                {
                    warned = true;
                    Debug.LogWarning("[StarMapExpanded] [LABEL] nameTarget: " + e.Message);
                }
            }
        }

        private static Transform NameTarget(ClusterMapVisualizer vis)
        {
            if (!nameTargetResolved)
            {
                nameTargetResolved = true;

                nameTargetField = AccessTools.Field(typeof(ClusterMapVisualizer), "nameTarget");
                if (nameTargetField == null)
                    nameTargetProperty = AccessTools.Property(typeof(ClusterMapVisualizer), "nameTarget");

                if (nameTargetField == null && nameTargetProperty == null)
                    Debug.LogWarning("[StarMapExpanded] [LABEL] nameTarget não encontrado em "
                        + "ClusterMapVisualizer; caindo para o próprio visualizador.");
            }

            if (nameTargetField != null)
                return nameTargetField.GetValue(vis) as Transform;

            if (nameTargetProperty != null && nameTargetProperty.CanRead)
                return nameTargetProperty.GetValue(vis, null) as Transform;

            // Último recurso: o próprio visualizador. O rótulo desce para o centro do
            // planeta em vez de sumir — degradação visível, nunca silenciosa.
            return vis.transform;
        }
    }
}