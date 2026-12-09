// using System;
// using System.Collections.Generic;
// using HarmonyLib;
// using UnityEngine;

// namespace StarMapExpanded
// {
//     [HarmonyPatch(typeof(ClusterMapSelectToolHoverTextCard), "UpdateHoverElements")]
//     internal static class ClusterMapSelectToolHoverTextCard_UpdateHoverElements_Patch
//     {
//         public static bool Prefix(List<KSelectable> hoverObjects, ClusterMapSelectToolHoverTextCard __instance)
//         {
//             try
//             {
//                 if (!HoverOrbitText.AnyHasOrbit(hoverObjects)) return true;   // vanilla, intacto
//                 HoverOrbitText.Draw(hoverObjects, __instance);
//                 return false;
//             }
//             catch (Exception e)
//             {
//                 UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX + "erro no hover: " + e);
//                 return false;
//             }
//         }
//     }

//     internal static class HoverOrbitText
//     {
//         private const string LBL_ORBIT   = "Órbita: ";
//         private const string LBL_NEXT    = "Próximo passo: ";
//         private const string LBL_INORBIT = "Em órbita de ";
//         private const string LBL_MOVE    = "Movimento: ";
//         private const string LBL_MOVE_OFF= "Movimento: parado (não descoberto)";
//         private const string LBL_BLOCKED = " (bloqueado)";
//         private const string UNIT_S      = " s";
//         private const string DIR_CW      = " / volta, horário";
//         private const string DIR_CCW     = " / volta, anti-horário";
//         private const string FMT_ROCKETS = " ({0} foguetes)";
//         private const string FMT_RING    = "anel, passo {0}/{1} em ";
//         private const string FMT_PING    = "vai e volta, passo {0}/{1} em ";

//         private static bool configured;

//         public struct ResolvedParams
//         {
//             public float Period;
//             public int Direction;
//             public int Version;
//         }

//         private static readonly Dictionary<int, ResolvedParams> planetCache =
//             new Dictionary<int, ResolvedParams>();

//         public static bool TryGetCached(int id, out ResolvedParams p)
//         {
//             return planetCache.TryGetValue(id, out p);
//         }

//         public static void SetCached(int id, float period, int direction, int version)
//         {
//             ResolvedParams p;
//             p.Period = period;
//             p.Direction = direction;
//             p.Version = version;
//             planetCache[id] = p;
//         }

//         public static bool AnyHasOrbit(List<KSelectable> objs)
//         {
//             if (objs == null) return false;
//             for (int i = 0; i < objs.Count; i++)
//             {
//                 KSelectable k = objs[i];
//                 if (k == null) continue;
//                 if (k.GetComponent<AsteroidGridEntity>() != null) return true;
//                 if (k.GetComponent<Clustercraft>() != null) return true;
//             }
//             return false;
//         }

//         public static void Draw(List<KSelectable> hoverObjects, ClusterMapSelectToolHoverTextCard card)
//         {
//             if (card == null) return;

//             HoverTextScreen screen = HoverTextScreen.Instance;
//             if (screen == null) return;

//             if (!configured)
//             {
//                 try { card.ConfigureHoverScreen(); } catch { }
//                 configured = true;
//             }

//             HoverTextDrawer drawer = screen.BeginDrawing();
//             try
//             {
//                 KSelectable selected = (ClusterMapSelectTool.Instance != null)
//                     ? ClusterMapSelectTool.Instance.GetSelected() : null;

//                 for (int i = 0; i < hoverObjects.Count; i++)
//                 {
//                     KSelectable k = hoverObjects[i];
//                     if (k == null) continue;

//                     drawer.BeginShadowBar(selected == k);

//                     string name = GameUtil.GetUnitFormattedName(k.gameObject, true);
//                     drawer.DrawText(name, card.Styles_Title.Standard);

//                     foreach (StatusItemGroup.Entry entry in k.GetStatusItemGroup())
//                     {
//                         if (entry.category != null && entry.category.Id == "Main")
//                             DrawEntry(drawer, entry, card);
//                     }

//                     foreach (StatusItemGroup.Entry entry in k.GetStatusItemGroup())
//                     {
//                         if (entry.category == null || entry.category.Id != "Main")
//                             DrawEntry(drawer, entry, card);
//                     }

//                     try { DrawOrbitLines(drawer, k, card); }
//                     catch (Exception e)
//                     {
//                         UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX + "hover orbit: " + e);
//                     }

//                     drawer.EndShadowBar();
//                 }
//             }
//             finally
//             {
//                 drawer.EndDrawing();
//             }
//         }

//         private static void DrawEntry(HoverTextDrawer drawer, StatusItemGroup.Entry entry,
//                                       ClusterMapSelectToolHoverTextCard card)
//         {
//             bool warn = IsWarning(entry);
//             TextStyleSetting style = warn ? card.Styles_Warning.Standard : card.Styles_BodyText.Standard;
//             Sprite icon = (entry.item.sprite != null) ? entry.item.sprite.sprite : null;

//             drawer.NewLine(26);
//             if (icon != null) drawer.DrawIcon(icon, style.textColor, 18, 2);
//             drawer.DrawText(entry.GetName(), style);
//         }

//         private static bool IsWarning(StatusItemGroup.Entry item)
//         {
//             NotificationType t = item.item.notificationType;
//             return t == NotificationType.Bad || t == NotificationType.BadMinor
//                 || t == NotificationType.DuplicantThreatening;
//         }

//         private static void DrawOrbitLines(HoverTextDrawer drawer, KSelectable k,
//                                            ClusterMapSelectToolHoverTextCard card)
//         {
//             TextStyleSetting body = card.Styles_BodyText.Standard;

//             // --- caso 1: hover num foguete em orbita ---
//             Clustercraft craft = k.GetComponent<Clustercraft>();
//             if (craft != null)
//             {
//                 AxialI anchor; float period; int dir; float remaining; ClusterGridEntity planet;
//                 if (OrbitMotor.TryGetOrbitInfo(craft, out anchor, out period, out dir,
//                                                out remaining, out planet) && planet != null)
//                 {
//                     drawer.NewLine(26);
//                     drawer.DrawText(LBL_INORBIT + planet.Name, body);

//                     drawer.NewLine(26);
//                     drawer.DrawText(LBL_NEXT + Mathf.CeilToInt(remaining) + UNIT_S, body);
//                 }
//                 return;
//             }

//             // --- caso 2: hover num planeta ---
//             AsteroidGridEntity asteroid = k.GetComponent<AsteroidGridEntity>();
//             if (asteroid == null) return;

//             float p; int d;
//             OrbitMotor.GetPlanetParams(asteroid, out p, out d);

//             drawer.NewLine(26);
//             drawer.DrawText(LBL_ORBIT + Mathf.RoundToInt(p) + UNIT_S
//                             + (d > 0 ? DIR_CW : DIR_CCW), body);
                            
//                             // --- proxima mudanca de rota do planeta ---
//             DrawPlanetMotion(drawer, asteroid, body);

//             // foguetes orbitando este planeta: mostra o passo mais proximo
//             float soonest = float.MaxValue;
//             int count = 0;

//             foreach (Clustercraft c in Components.Clustercrafts)
//             {
//                 if (c == null) continue;

//                 AxialI anc; float per; int dirC; float rem; ClusterGridEntity pl;
//                 if (OrbitMotor.TryGetOrbitInfo(c, out anc, out per, out dirC, out rem, out pl)
//                     && pl == asteroid)
//                 {
//                     count++;
//                     if (rem < soonest) soonest = rem;
//                 }
//             }

//             if (count > 0)
//             {
//                 drawer.NewLine(26);
//                 drawer.DrawText(LBL_NEXT + Mathf.CeilToInt(soonest) + UNIT_S
//                                 + string.Format(FMT_ROCKETS, count), body);
//             }

//         }

//         private static void DrawPlanetMotion(HoverTextDrawer drawer, AsteroidGridEntity asteroid,
//                                              TextStyleSetting body)
//         {
//             PlanetMotionStatus st;
//             if (!PlanetMover.TryGetStatus(asteroid, out st)) return;

//             drawer.NewLine(26);

//             if (!st.Discovered)
//             {
//                 drawer.DrawText(LBL_MOVE_OFF, body);
//                 return;
//             }

//             string route = string.Format(st.IsRing ? FMT_RING : FMT_PING,
//                                          st.StepIndex + 1, st.Total);

//             drawer.DrawText(LBL_MOVE + route
//                             + Mathf.CeilToInt(st.SecondsToNextStep) + UNIT_S
//                             + (st.BlockedNow ? LBL_BLOCKED : ""), body);
//         }
//     }
// }

using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using STRINGS;
using UnityEngine;

namespace StarMapExpanded
{
    [HarmonyPatch(typeof(ClusterMapSelectToolHoverTextCard), "UpdateHoverElements")]
    internal static class ClusterMapSelectToolHoverTextCard_UpdateHoverElements_Patch
    {
        public static bool Prefix(List<KSelectable> hoverObjects, ClusterMapSelectToolHoverTextCard __instance)
        {
            try
            {
                if (!HoverOrbitText.AnyHasOrbit(hoverObjects)) return true;   // vanilla, intacto
                HoverOrbitText.Draw(hoverObjects, __instance);
                return false;
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX + "erro no hover: " + e);
                return false;
            }
        }
    }

    internal static class HoverOrbitText
    {
        private static bool configured;

        // Log único: mostra o caminho REAL da chave e o texto resolvido, para conferir
        // se o .po foi lido. Só aparece com Diagnostics ligado.
        private static bool keysLogged;
        private static readonly FieldInfo LocStringKey =
            AccessTools.Field(typeof(LocString), "key");

        public static bool AnyHasOrbit(List<KSelectable> objs)
        {
            if (objs == null) return false;
            for (int i = 0; i < objs.Count; i++)
            {
                KSelectable k = objs[i];
                if (k == null) continue;
                if (k.GetComponent<AsteroidGridEntity>() != null) return true;
                if (k.GetComponent<Clustercraft>() != null) return true;
            }
            return false;
        }

        public static void Draw(List<KSelectable> hoverObjects, ClusterMapSelectToolHoverTextCard card)
        {
            if (card == null) return;

            HoverTextScreen screen = HoverTextScreen.Instance;
            if (screen == null) return;

            if (!configured)
            {
                try { card.ConfigureHoverScreen(); } catch { }
                configured = true;
            }

            HoverTextDrawer drawer = screen.BeginDrawing();
            try
            {
                KSelectable selected = (ClusterMapSelectTool.Instance != null)
                    ? ClusterMapSelectTool.Instance.GetSelected() : null;

                for (int i = 0; i < hoverObjects.Count; i++)
                {
                    KSelectable k = hoverObjects[i];
                    if (k == null) continue;

                    drawer.BeginShadowBar(selected == k);

                    string name = GameUtil.GetUnitFormattedName(k.gameObject, true);
                    drawer.DrawText(name, card.Styles_Title.Standard);

                    foreach (StatusItemGroup.Entry entry in k.GetStatusItemGroup())
                    {
                        if (entry.category != null && entry.category.Id == "Main")
                            DrawEntry(drawer, entry, card);
                    }

                    foreach (StatusItemGroup.Entry entry in k.GetStatusItemGroup())
                    {
                        if (entry.category == null || entry.category.Id != "Main")
                            DrawEntry(drawer, entry, card);
                    }

                    try { DrawOrbitLines(drawer, k, card); }
                    catch (Exception e)
                    {
                        UnityEngine.Debug.LogError(StarMapExpandedMod.LOG_PREFIX + "hover orbit: " + e);
                    }

                    drawer.EndShadowBar();
                }
            }
            finally
            {
                drawer.EndDrawing();
            }
        }

        private static void DrawEntry(HoverTextDrawer drawer, StatusItemGroup.Entry entry,
                                      ClusterMapSelectToolHoverTextCard card)
        {
            bool warn = IsWarning(entry);
            TextStyleSetting style = warn ? card.Styles_Warning.Standard : card.Styles_BodyText.Standard;
            Sprite icon = (entry.item.sprite != null) ? entry.item.sprite.sprite : null;

            drawer.NewLine(26);
            if (icon != null) drawer.DrawIcon(icon, style.textColor, 18, 2);
            drawer.DrawText(entry.GetName(), style);
        }

        private static bool IsWarning(StatusItemGroup.Entry item)
        {
            NotificationType t = item.item.notificationType;
            return t == NotificationType.Bad || t == NotificationType.BadMinor
                || t == NotificationType.DuplicantThreatening;
        }

        // ==================================================================
        private static void DrawOrbitLines(HoverTextDrawer drawer, KSelectable k,
                                           ClusterMapSelectToolHoverTextCard card)
        {
            TextStyleSetting body = card.Styles_BodyText.Standard;

            // ---- caso 1: hover num foguete em órbita ----
            // O vanilla já imprime "In Orbit: <planeta>" e "Piloted" acima. Repetir o nome
            // do planeta seria ruído. Esta linha acrescenta só o que ele não dá: quando o
            // foguete anda no anel e em que sentido.
            Clustercraft craft = k.GetComponent<Clustercraft>();
            if (craft != null)
            {
                ModOptions cfg = ModSettings.Current;
                if (cfg != null && !cfg.EnableOrbit) return;   // sem órbita, sem "próximo passo"

                AxialI anchor; float period; int dir; float remaining; ClusterGridEntity planet;
                if (!OrbitMotor.TryGetOrbitInfo(craft, out anchor, out period, out dir,
                                                out remaining, out planet)) return;
                if (planet == null) return;

                string sense = dir > 0
                    ? (string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.DIR_CLOCKWISE
                    : (string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.DIR_COUNTERCLOCKWISE;

                drawer.NewLine(26);
                drawer.DrawText(string.Format(
                    (string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.NEXT_STEP_DIR,
                    Mathf.CeilToInt(remaining), sense), body);
                return;
            }

            // ---- caso 2: hover num planeta ----
            AsteroidGridEntity asteroid = k.GetComponent<AsteroidGridEntity>();
            if (asteroid == null) return;

            DrawRoute(drawer, asteroid, body);
            DrawOrbit(drawer, asteroid, body);
            DrawFleet(drawer, asteroid, body);

            if (OrbitMotor.Diagnostics && !keysLogged)
            {
                keysLogged = true;
                LogKeysOnce();
            }
        }

        /// <summary>
        /// "Route: Circle, next step in 11 s" — o deslocamento do planeta ENTRE AS CASAS.
        ///
        /// Vem antes da órbita de propósito: é o movimento macro. A órbita é o giro dos
        /// foguetes em volta dele, micro. Ler do maior para o menor.
        ///
        /// Some por completo quando EnablePlanetMotion está desligado, porque
        /// PlanetMover.TryGetStatus retorna false — e é o correto: sem rota, sem linha.
        /// </summary>
        private static void DrawRoute(HoverTextDrawer drawer, AsteroidGridEntity asteroid,
                                      TextStyleSetting body)
        {
            PlanetMotionStatus st;
            if (!PlanetMover.TryGetStatus(asteroid, out st)) return;

            drawer.NewLine(26);

            if (!st.Discovered)
            {
                drawer.DrawText(MODSTRINGS.UI.STARMAPEXPANDED.HOVER.ROUTE_UNKNOWN, body);
                return;
            }

            string pattern = st.IsRing
                ? (string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.PATTERN_CIRCLE
                : (string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.PATTERN_BACK_AND_FORTH;

            int secs = Mathf.CeilToInt(st.SecondsToNextStep);

            string line = st.BlockedNow
                ? string.Format((string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.ROUTE_BLOCKED, pattern, secs)
                : string.Format((string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.ROUTE, pattern, secs);

            drawer.DrawText(line, body);
        }

        /// <summary>
        /// "Orbit: 240 s / orbit, counter-clockwise" — o giro dos foguetes no anel.
        ///
        /// Se você desligar "Orbita dos foguetes" no config, esta linha desaparece: um
        /// período de órbita sem foguete orbitando seria informação falsa. É uma linha
        /// para reverter, se preferir mostrar sempre.
        /// </summary>
        private static void DrawOrbit(HoverTextDrawer drawer, AsteroidGridEntity asteroid,
                                      TextStyleSetting body)
        {
            ModOptions cfg = ModSettings.Current;
            if (cfg != null && !cfg.EnableOrbit) return;

            float period; int dir;
            OrbitMotor.GetPlanetParams(asteroid, out period, out dir);

            string sense = dir > 0
                ? (string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.DIR_CLOCKWISE
                : (string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.DIR_COUNTERCLOCKWISE;

            drawer.NewLine(26);
            drawer.DrawText(string.Format(
                (string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.ORBIT,
                Mathf.RoundToInt(period), sense), body);
        }

        /// <summary>
        /// "Next step in 14 s (1 rocket)" — o próximo passo dos foguetes neste planeta.
        /// Singular e plural tratados; o vanilla não tem helper acessível aqui.
        /// </summary>
        private static void DrawFleet(HoverTextDrawer drawer, AsteroidGridEntity asteroid,
                                      TextStyleSetting body)
        {
            float soonest = float.MaxValue;
            int count = 0;

            foreach (Clustercraft c in Components.Clustercrafts)
            {
                if (c == null) continue;

                AxialI anc; float per; int dirC; float rem; ClusterGridEntity pl;
                if (OrbitMotor.TryGetOrbitInfo(c, out anc, out per, out dirC, out rem, out pl)
                    && pl == asteroid)
                {
                    count++;
                    if (rem < soonest) soonest = rem;
                }
            }

            if (count <= 0) return;

            string fmt = count == 1
                ? (string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.NEXT_STEP_ONE_ROCKET
                : (string)MODSTRINGS.UI.STARMAPEXPANDED.HOVER.NEXT_STEP_MANY_ROCKETS;

            drawer.NewLine(26);
            drawer.DrawText(string.Format(fmt, Mathf.CeilToInt(soonest), count), body);
        }

        /// <summary>
        /// Diagnóstico: mostra o caminho real de cada chave e o texto resolvido.
        /// Roda uma vez. Se aparecer "EN" e não "PT" com o jogo em português, o .po não
        /// foi lido ou a chave do arquivo está diferente.
        /// </summary>
        private static void LogKeysOnce()
        {
            try
            {
                LogKey("ROUTE", MODSTRINGS.UI.STARMAPEXPANDED.HOVER.ROUTE);
                LogKey("ORBIT", MODSTRINGS.UI.STARMAPEXPANDED.HOVER.ORBIT);
                LogKey("PATTERN_CIRCLE", MODSTRINGS.UI.STARMAPEXPANDED.HOVER.PATTERN_CIRCLE);
                LogKey("NEXT_STEP_DIR", MODSTRINGS.UI.STARMAPEXPANDED.HOVER.NEXT_STEP_DIR);
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[L10N] diagnóstico falhou: " + e.Message);
            }
        }

        private static void LogKey(string name, LocString ls)
        {
            string key = (LocStringKey != null && ls != null)
                ? (LocStringKey.GetValue(ls) as string) : "?";
            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[L10N] " + name
                + " key='" + key + "' texto='" + (string)ls + "'");
        }
    }
}