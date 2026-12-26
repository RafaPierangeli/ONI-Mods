using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using ProcGenGame;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Garante par completo em TODA colônia nova, sem depender do que o jogador arrastou.
    ///
    /// POR QUE NO SAVE, E NÃO NO EDITOR: Cluster.Save roda imediatamente depois de
    /// AssignClusterLocations e depois de TODOS os postfixes dele — inclusive o que o CGM
    /// usa para reescrever poiPlacements a partir das posições do editor. É o único ponto
    /// em que as posições finais já são conhecidas e ainda dá tempo de corrigir. É o mesmo
    /// gancho do Cluster_Save_InjectSun_Patch.
    ///
    /// Roda só na geração: nunca num save normal de colônia. Logo nenhum save antigo é
    /// tocado, e uma boca removida pelo jogador não volta numa colônia já existente.
    ///
    /// REGRAS:
    ///   variante sem boca nenhuma     -> não inventa (o jogador pode ter removido o par);
    ///   variante com A e B            -> nada a fazer;
    ///   variante com uma boca só      -> coloca a gêmea numa célula livre perto dela;
    ///   id repetido (duplo-clique)    -> mantém um, remove o resto.
    /// </summary>
    [HarmonyPatch]
    internal static class Cluster_Save_RepairWormholePairs_Patch
    {
        private static MethodBase TargetMethod()
            => AccessTools.Method(typeof(Cluster), "Save", new[] { typeof(BinaryWriter) });

        public static bool Prepare()
        {
            bool ok = TargetMethod() != null;
            if (!ok)
                Debug.LogWarning("[StarMapExpanded] [WORMHOLE] Cluster.Save ausente; "
                    + "par incompleto não será reparado.");
            return ok;
        }

        public static void Prefix(Cluster __instance)
        {
            try
            {
                if (!WormholeOptions.Enabled) return;
                if (__instance == null) return;

                IDictionary pois = __instance.poiPlacements as IDictionary;
                if (pois == null) return;

                int pairs = WormholeOptions.PairsInNewSave;
                if (pairs <= 0) return;

                int maxRing = Math.Max(1, __instance.numRings - 1);

                HashSet<AxialI> planets = new HashSet<AxialI>();
                CollectPlanetCells(__instance, planets);

                List<AxialI> at = new List<AxialI>(2);
                List<AxialI> bt = new List<AxialI>(2);

                for (int v = 0; v < pairs; v++)
                {
                    string a = WormholePrefabs.For(v, false);
                    string b = WormholePrefabs.For(v, true);

                    CellsOf(pois, a, at);
                    CellsOf(pois, b, bt);

                    if (at.Count == 0 && bt.Count == 0) continue;

                    if (at.Count > 1) TrimExtras(pois, at, a);
                    if (bt.Count > 1) TrimExtras(pois, bt, b);

                    bool hasA = at.Count > 0;
                    bool hasB = bt.Count > 0;
                    if (hasA && hasB) continue;

                    AxialI anchor = hasA ? at[0] : bt[0];
                    string missing = hasA ? b : a;

                    AxialI cell;
                    if (!TryFreeCell(pois, planets, anchor, maxRing, out cell))
                    {
                        Debug.LogWarning("[StarMapExpanded] [WORMHOLE] sem célula livre para "
                            + missing + "; par " + v + " ficou incompleto.");
                        continue;
                    }

                    pois[cell] = missing;

                    Debug.Log("[StarMapExpanded] [WORMHOLE] par " + v + " reparado: "
                        + missing + " em " + cell.r + "," + cell.q
                        + " (âncora em " + anchor.r + "," + anchor.q + ")");
                }
            }
            catch (Exception e)
            {
                Debug.LogError("[StarMapExpanded] [WORMHOLE] reparo do par: " + e);
            }
        }

        // ---- leitura do mapa de POIs ----------------------------------

        private static void CellsOf(IDictionary pois, string id, List<AxialI> into)
        {
            into.Clear();
            foreach (DictionaryEntry e in pois)
                if (e.Value as string == id) into.Add((AxialI)e.Key);
        }

        private static void TrimExtras(IDictionary pois, List<AxialI> cells, string id)
        {
            for (int i = 1; i < cells.Count; i++)
                pois.Remove(cells[i]);

            Debug.LogWarning("[StarMapExpanded] [WORMHOLE] " + id + " repetido no layout; "
                + (cells.Count - 1) + " cópia(s) removida(s).");

            cells.RemoveRange(1, cells.Count - 1);
        }

        // ---- escolha da célula ---------------------------------------

        /// <summary>
        /// Célula livre a 2..5 hexes da âncora.
        ///
        /// Perto de propósito: um par de buracos é um atalho, e duas bocas do outro lado do
        /// mapa não seriam atalho nenhum. A distância mínima de 2 evita a própria âncora e
        /// seus vizinhos, onde o outro POI do gerador costuma cair.
        /// </summary>
        private static bool TryFreeCell(IDictionary pois, HashSet<AxialI> planets,
                                        AxialI anchor, int maxRing, out AxialI cell)
        {
            cell = AxialI.INVALID;

            for (int ring = 2; ring <= 5; ring++)
            {
                if (ring > maxRing) break;

                List<AxialI> ringCells = AxialUtil.GetRing(anchor, ring);
                for (int i = 0; i < ringCells.Count; i++)
                {
                    AxialI c = ringCells[i];
                    if (AxialUtil.GetDistance(AxialI.ZERO, c) < SunGeo.InnerRing) continue;
                    if (AxialUtil.GetDistance(AxialI.ZERO, c) > maxRing) continue;
                    if (planets.Contains(c)) continue;
                    if (!IsClear(pois, c)) continue;

                    cell = c;
                    return true;
                }
            }
            return false;
        }

        private static bool IsClear(IDictionary pois, AxialI c)
        {
            foreach (DictionaryEntry e in pois)
            {
                AxialI other = (AxialI)e.Key;
                if (AxialUtil.GetDistance(other, c) < 2) return false;
            }
            return true;
        }

        /// <summary>
        /// Células ocupadas por planetas, se o Cluster expuser isso na hora do Save.
        ///
        /// Defensivo de propósito: se o campo não existir ou não expuser um AxialI, devolve
        /// vazio e o reparo segue só com a checagem de POIs. Não chuta nome de campo além
        /// dos dois que já vimos no código do sol (worldPlacements).
        /// </summary>
        private static void CollectPlanetCells(Cluster cluster, HashSet<AxialI> into)
        {
            into.Clear();
            try
            {
                FieldInfo wf = AccessTools.Field(typeof(Cluster), "worldPlacements");
                if (wf == null) return;

                IEnumerable list = wf.GetValue(cluster) as IEnumerable;
                if (list == null) return;

                foreach (object item in list)
                {
                    if (item == null) continue;

                    Type t = item.GetType();
                    FieldInfo f = FindAxialLocation(t);
                    if (f == null) continue;

                    into.Add((AxialI)f.GetValue(item));
                }
            }
            catch { }
        }

        private static FieldInfo FindAxialLocation(Type t)
        {
            FieldInfo[] fields = t.GetFields(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

            for (int i = 0; i < fields.Length; i++)
            {
                FieldInfo f = fields[i];
                if (f.FieldType != typeof(AxialI)) continue;
                if (f.Name.IndexOf("location", StringComparison.OrdinalIgnoreCase) < 0) continue;
                return f;
            }
            return null;
        }
    }
}