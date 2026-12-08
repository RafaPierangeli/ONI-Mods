using System;
using System.Collections.Generic;
using HarmonyLib;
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
        private const string LBL_ORBIT   = "Órbita: ";
        private const string LBL_NEXT    = "Próximo passo: ";
        private const string LBL_INORBIT = "Em órbita de ";
        private const string LBL_MOVE    = "Movimento: ";
        private const string LBL_MOVE_OFF= "Movimento: parado (não descoberto)";
        private const string LBL_BLOCKED = " (bloqueado)";
        private const string UNIT_S      = " s";
        private const string DIR_CW      = " / volta, horário";
        private const string DIR_CCW     = " / volta, anti-horário";
        private const string FMT_ROCKETS = " ({0} foguetes)";
        private const string FMT_RING    = "anel, passo {0}/{1} em ";
        private const string FMT_PING    = "vai e volta, passo {0}/{1} em ";

        private static bool configured;

        public struct ResolvedParams
        {
            public float Period;
            public int Direction;
            public int Version;
        }

        private static readonly Dictionary<int, ResolvedParams> planetCache =
            new Dictionary<int, ResolvedParams>();

        public static bool TryGetCached(int id, out ResolvedParams p)
        {
            return planetCache.TryGetValue(id, out p);
        }

        public static void SetCached(int id, float period, int direction, int version)
        {
            ResolvedParams p;
            p.Period = period;
            p.Direction = direction;
            p.Version = version;
            planetCache[id] = p;
        }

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

        private static void DrawOrbitLines(HoverTextDrawer drawer, KSelectable k,
                                           ClusterMapSelectToolHoverTextCard card)
        {
            TextStyleSetting body = card.Styles_BodyText.Standard;

            // --- caso 1: hover num foguete em orbita ---
            Clustercraft craft = k.GetComponent<Clustercraft>();
            if (craft != null)
            {
                AxialI anchor; float period; int dir; float remaining; ClusterGridEntity planet;
                if (OrbitMotor.TryGetOrbitInfo(craft, out anchor, out period, out dir,
                                               out remaining, out planet) && planet != null)
                {
                    drawer.NewLine(26);
                    drawer.DrawText(LBL_INORBIT + planet.Name, body);

                    drawer.NewLine(26);
                    drawer.DrawText(LBL_NEXT + Mathf.CeilToInt(remaining) + UNIT_S, body);
                }
                return;
            }

            // --- caso 2: hover num planeta ---
            AsteroidGridEntity asteroid = k.GetComponent<AsteroidGridEntity>();
            if (asteroid == null) return;

            float p; int d;
            OrbitMotor.GetPlanetParams(asteroid, out p, out d);

            drawer.NewLine(26);
            drawer.DrawText(LBL_ORBIT + Mathf.RoundToInt(p) + UNIT_S
                            + (d > 0 ? DIR_CW : DIR_CCW), body);
                            
                            // --- proxima mudanca de rota do planeta ---
            DrawPlanetMotion(drawer, asteroid, body);

            // foguetes orbitando este planeta: mostra o passo mais proximo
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

            if (count > 0)
            {
                drawer.NewLine(26);
                drawer.DrawText(LBL_NEXT + Mathf.CeilToInt(soonest) + UNIT_S
                                + string.Format(FMT_ROCKETS, count), body);
            }

        }

        private static void DrawPlanetMotion(HoverTextDrawer drawer, AsteroidGridEntity asteroid,
                                             TextStyleSetting body)
        {
            PlanetMotionStatus st;
            if (!PlanetMover.TryGetStatus(asteroid, out st)) return;

            drawer.NewLine(26);

            if (!st.Discovered)
            {
                drawer.DrawText(LBL_MOVE_OFF, body);
                return;
            }

            string route = string.Format(st.IsRing ? FMT_RING : FMT_PING,
                                         st.StepIndex + 1, st.Total);

            drawer.DrawText(LBL_MOVE + route
                            + Mathf.CeilToInt(st.SecondsToNextStep) + UNIT_S
                            + (st.BlockedNow ? LBL_BLOCKED : ""), body);
        }
    }
}