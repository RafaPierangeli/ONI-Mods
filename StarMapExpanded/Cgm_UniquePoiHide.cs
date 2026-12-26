using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Esconde do toolbox os POIs que só podem existir uma vez e já estão no starmap.
    ///
    /// MECÂNICA DO VANILLA — a mesma da Temporal Tear:
    ///   ToolkitItem.SetMissing(bool) -> só troca a COR. Amarelo = não está no mapa,
    ///                                   normal = está. NÃO esconde.
    ///   gameObject.SetActive(false)  -> esconde de verdade.
    /// Em OnMissingChanged o jogo já faz a cor certa para todo id registrado em
    /// ToolboxItems. O SetActive, porém, só acontece para TeapotId e TemporalTearId.
    /// Para os nossos ids falta APENAS o SetActive — nada mais.
    ///
    /// POR QUE UM PATCH SÓ: existiam três implementações nossas (SunToolboxLimiter,
    /// WormholeToolboxLimiter e Cgm_WormholeEditor.ApplyToolbox), cada uma lendo o estado
    /// por um caminho diferente. Uma nunca executava e as outras se contradiziam. Aqui há
    /// uma regra só:
    ///     id na lista e está em ActiveItems -> SetActive(false)
    ///     id na lista e não está           -> SetActive(true)
    ///
    /// LÊ ActiveItems, NÃO OverridePlacements: HexGrid.AddNewPoi chama
    /// AddNewPoiToStarmap (que dispara este callback) ANTES de SO_Starmap.AddPOI gravar.
    /// Ler OverridePlacements aqui veria sempre o estado anterior — foi o que deixava o
    /// item disponível e permitia colocar dois.
    ///
    /// NENHUM CAMINHO É SILENCIOSO: se algo não resolver, sai warning com qual parte
    /// falhou. Nada de return calado.
    /// </summary>
    [HarmonyPatch]
    internal static class Cgm_UniquePoiHide_Patch
    {
        private static MethodBase TargetMethod()
        {
            CgmBridge.Init();
            return CgmBridge.ToolkitTypeRef == null ? null
                : AccessTools.Method(CgmBridge.ToolkitTypeRef, "OnMissingChanged");
        }

        public static bool Prepare() => TargetMethod() != null;

        private static FieldInfo fItems;
        private static FieldInfo fGrid;
        private static FieldInfo fActive;
        private static FieldInfo fDragId;
        private static bool loggedOnce;

        public static void Postfix(object __instance)
        {
            if (__instance == null) return;

            try
            {
                if (fItems == null)
                {
                    Type t = __instance.GetType();
                    fItems = AccessTools.Field(t, "ToolboxItems");
                    fGrid = AccessTools.Field(t, "Grid");

                    if (!loggedOnce)
                    {
                        loggedOnce = true;
                        Debug.Log("[StarMapExpanded] [CGM] hide: ToolboxItems="
                            + (fItems != null) + " Grid=" + (fGrid != null));
                    }
                }

                IDictionary items = fItems != null
                    ? fItems.GetValue(__instance) as IDictionary : null;
                object grid = fGrid != null ? fGrid.GetValue(__instance) : null;

                if (items == null || grid == null)
                {
                    Debug.LogWarning("[StarMapExpanded] [CGM] hide: items=" + (items != null)
                        + " grid=" + (grid != null) + " — nada foi escondido.");
                    return;
                }

                if (fActive == null) fActive = AccessTools.Field(grid.GetType(), "ActiveItems");
                IDictionary active = fActive != null
                    ? fActive.GetValue(grid) as IDictionary : null;

                if (active == null)
                {
                    Debug.LogWarning("[StarMapExpanded] [CGM] hide: ActiveItems não resolvido em "
                        + grid.GetType().FullName);
                    return;
                }

                HashSet<string> onMap = new HashSet<string>();
                foreach (DictionaryEntry e in active)
                {
                    object drag = e.Value;
                    if (drag == null) continue;

                    if (fDragId == null) fDragId = AccessTools.Field(drag.GetType(), "ownId");
                    string id = fDragId != null ? fDragId.GetValue(drag) as string : null;
                    if (id != null) onMap.Add(id);
                }

                List<string> unique = UniqueIds();
                int hidden = 0;
                int shown = 0;

                for (int i = 0; i < unique.Count; i++)
                {
                    string id = unique[i];
                    if (!items.Contains(id)) continue;

                    Component entry = items[id] as Component;
                    if (entry == null) continue;

                    bool show = !onMap.Contains(id);
                    if (entry.gameObject.activeSelf == show) continue;

                    entry.gameObject.SetActive(show);
                    if (show) shown++; else hidden++;
                }

                if (OrbitMotor.Diagnostics)
                {
                    Debug.Log("[StarMapExpanded] [CGM] hide: mapa=" + onMap.Count
                        + " únicos=" + unique.Count + " escondidos=" + hidden
                        + " mostrados=" + shown);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[StarMapExpanded] [CGM] hide: " + e);
            }
        }

        private static List<string> UniqueIds()
        {
            List<string> ids = new List<string>(5);

            if (SunFeature.Enabled) ids.Add(SunEntity.ID);

            if (WormholeOptions.Enabled)
            {
                int pairs = WormholeOptions.PairsInEditor;
                for (int v = 0; v < pairs; v++)
                {
                    ids.Add(WormholePrefabs.For(v, false));
                    ids.Add(WormholePrefabs.For(v, true));
                }
            }

            return ids;
        }
    }
}