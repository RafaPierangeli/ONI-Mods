using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Tabela "chuva -> campos que ela pode deixar", com peso para sorteio.
    ///
    /// REGRA DE DLC: chuva vanilla so gera campo vanilla; chuva de DLC so gera campo
    /// daquele DLC. Se o jogador nao tem o DLC, a chuva nao e registrada em
    /// ClusterMapMeteorShowerConfig.CreatePrefabs (RemoveAll por IsCorrectDlcSubscribed),
    /// entao nunca ha referencia a um campo inexistente.
    ///
    /// OS 5% EXISTEM PARA CAMPO SEM CHUVA PROPRIA: carbano, tungstenio, floresta, pântano,
    /// oceano, salgado e helio nao tem evento de meteoro correspondente. Chance minima
    /// mantem esses materiais alcancaveis sem inventar chuva.
    ///
    /// ORDEM IMPORTA: KeyFor usa Contains, entao a chave mais especifica vem primeiro.
    ///   "iceandtrees" antes de "ice"; "lightregolith" antes de "regolith".
    /// </summary>
    internal static class MeteorFieldMap
    {
        internal struct Candidate
        {
            public string PrefabId;
            public int Weight;
            public Candidate(string id, int weight) { PrefabId = id; Weight = weight; }
        }

        private struct Entry
        {
            public string[] Keys;
            public Candidate[] Pool;
        }

        private static readonly Entry[] Table =
        {
            // ---- DLC2: gelo + arvores. Antes de "ice". ----
            E(new[] { "iceandtrees" },
              C("HarvestableSpacePOI_DLC2CeresField", 70),
              C("HarvestableSpacePOI_DLC2CeresOreField", 25),
              C("HarvestableSpacePOI_ForestyOreField", 5)),

              // ---- agua e gelo ----
            E(new[] { "snow" },
              C("HarvestableSpacePOI_FrozenOreField", 75),
              C("HarvestableSpacePOI_OxygenRichAsteroidField", 25)),

            E(new[] { "ice"},
              C("HarvestableSpacePOI_IceAsteroidField", 60),
              C("HarvestableSpacePOI_InterstellarIceField", 35),
              C("HarvestableSpacePOI_FrozenOreField", 5)),

            // ---- regolito: o leve vem antes, senao "regolith" captura os dois ----

            E(new[] { "regolith", "heavydust" },
              C("HarvestableSpacePOI_RockyAsteroidField", 50),
              C("HarvestableSpacePOI_CarbonAsteroidField", 15),
              C("HarvestableSpacePOI_ForestyOreField", 25),
              C("HarvestableSpacePOI_DLC5AquaticMixingField", 5),
              C("HarvestableSpacePOI_DLC5AquaticOreField", 5)),

            E(new[] { "lightdust" },
              C("HarvestableSpacePOI_RockyAsteroidField", 60),
              C("HarvestableSpacePOI_SandyOreField", 40)),

              E(new[] { "heavydust" },
              C("HarvestableSpacePOI_SwampyOreField", 60),
              C("HarvestableSpacePOI_SandyOreField", 40)),

            // ---- biologicos ----
            E(new[] { "biological" },
              C("HarvestableSpacePOI_OrganicMassField", 85),
              C("HarvestableSpacePOI_SwampyOreField", 5),
              C("HarvestableSpacePOI_OilyAsteroidField", 5),
              C("HarvestableSpacePOI_GasGiantCloud", 5)),

            // ---- metais ----
            E(new[] { "copper"},
              C("HarvestableSpacePOI_MetallicAsteroidField", 60),
              C("HarvestableSpacePOI_SatelliteField", 40)),

            E(new[] { "iron" },
              C("HarvestableSpacePOI_OxidizedAsteroidField", 40),
              C("HarvestableSpacePOI_SatelliteField", 60)),

            E(new[] { "gold" },
              C("HarvestableSpacePOI_GildedAsteroidField", 95),
              C("HarvestableSpacePOI_GlimmeringAsteroidField", 5)),

            // ---- radioativo ----
            E(new[] { "uranium"},
              C("HarvestableSpacePOI_RadioactiveAsteroidField", 70),
              C("HarvestableSpacePOI_RadioactiveGasCloud", 30)),

            // ---- nao metalicos ----
            E(new[] { "oxylite" },
              C("HarvestableSpacePOI_OxygenRichAsteroidField", 95),
              C("HarvestableSpacePOI_InterstellarOcean", 5)),

            E(new[] { "bleachstone"},
              C("HarvestableSpacePOI_ChlorineCloud", 75),
              C("HarvestableSpacePOI_SaltyAsteroidField", 15),
              C("HarvestableSpacePOI_RadioactiveAsteroidField", 5),
              C("HarvestableSpacePOI_RadioactiveGasCloud", 5)),

            // ---- fallback ----
            E(new[] { "generico" },
              C("HarvestableSpacePOI_MetallicAsteroidField", 50),
              C("HarvestableSpacePOI_RockyAsteroidField", 30),
              C("HarvestableSpacePOI_DLC5AquaticMixingField", 10),
              C("HarvestableSpacePOI_DLC5AquaticOreField", 10))
        };

        private static readonly Entry[] Normalized;

        static MeteorFieldMap()
        {
            Normalized = new Entry[Table.Length];
            for (int i = 0; i < Table.Length; i++)
            {
                Entry e = Table[i];
                string[] keys = new string[e.Keys.Length];
                for (int k = 0; k < e.Keys.Length; k++)
                    keys[k] = Normalize(e.Keys[k]);
                Normalized[i] = new Entry { Keys = keys, Pool = e.Pool };
            }
        }

        private static Entry E(string[] keys, params Candidate[] pool)
        {
            return new Entry { Keys = keys, Pool = pool };
        }

        private static Candidate C(string id, int weight)
        {
            return new Candidate(id, weight);
        }

        // ==================================================================
        internal static string KeyFor(ClusterMapMeteorShower.Instance smi, out string source)
        {
            source = "generico";
            if (smi == null) return "generico";

            string evt = (smi.def != null) ? smi.def.eventID : null;

            string prefab = null;
            if (smi.gameObject != null)
            {
                KPrefabID kpid = smi.gameObject.GetComponent<KPrefabID>();
                if (kpid != null) prefab = kpid.PrefabTag.Name;
            }

            string proper = null;
            try { proper = (smi.gameObject != null) ? smi.gameObject.GetProperName() : null; }
            catch { proper = null; }

            string[] candidates = { evt, prefab, proper };
            string[] labels = { "eventID", "prefab", "nome" };

            for (int c = 0; c < candidates.Length; c++)
            {
                string norm = Normalize(candidates[c]);
                if (string.IsNullOrEmpty(norm)) continue;

                for (int i = 0; i < Normalized.Length; i++)
                {
                    Entry e = Normalized[i];
                    for (int k = 0; k < e.Keys.Length; k++)
                    {
                        if (string.IsNullOrEmpty(e.Keys[k])) continue;
                        if (!norm.Contains(e.Keys[k])) continue;

                        source = labels[c] + "='" + candidates[c] + "' chave=" + e.Keys[k];
                        return e.Keys[k];
                    }
                }
            }

            source = "generico (nenhuma palavra casou em eventID/prefab/nome)";
            return "generico";
        }

        /// <summary>
        /// Sorteio ponderado, ignorando candidato cujo prefab nao existe em Assets.
        /// Cobre DLC ausente sem manter lista de IDs: Assets.GetPrefab devolve null quando
        /// o conteudo nao esta inscrito.
        /// </summary>
        internal static string Pick(string key)
        {
            Entry chosen = FindEntry(Normalize(key));

            if (chosen.Pool == null || chosen.Pool.Length == 0)
                return FirstAvailable("HarvestableSpacePOI_MetallicAsteroidField");

            int total = 0;
            for (int i = 0; i < chosen.Pool.Length; i++)
                if (PrefabAvailable(chosen.Pool[i].PrefabId))
                    total += Mathf.Max(0, chosen.Pool[i].Weight);

            if (total <= 0) return FirstAvailable("HarvestableSpacePOI_MetallicAsteroidField");

            int roll = Random.Range(0, total);
            for (int i = 0; i < chosen.Pool.Length; i++)
            {
                if (!PrefabAvailable(chosen.Pool[i].PrefabId)) continue;
                roll -= Mathf.Max(0, chosen.Pool[i].Weight);
                if (roll < 0) return chosen.Pool[i].PrefabId;
            }

            return FirstAvailable("HarvestableSpacePOI_MetallicAsteroidField");
        }

        internal static bool PrefabAvailable(string id)
        {
            if (string.IsNullOrEmpty(id)) return false;
            return Assets.GetPrefab(new Tag(id)) != null;
        }

        private static string FirstAvailable(string preferred)
        {
            if (PrefabAvailable(preferred)) return preferred;
            if (PrefabAvailable("HarvestableSpacePOI_RockyAsteroidField"))
                return "HarvestableSpacePOI_RockyAsteroidField";
            return "HarvestableSpacePOI_MetallicAsteroidField";
        }

        internal static string DescribePool(string key)
        {
            Entry e = FindEntry(Normalize(key));
            if (e.Pool == null || e.Pool.Length == 0) return "?";

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int p = 0; p < e.Pool.Length; p++)
            {
                if (p > 0) sb.Append(", ");
                sb.Append(e.Pool[p].PrefabId.Replace("HarvestableSpacePOI_", ""));
                sb.Append(" ").Append(e.Pool[p].Weight).Append("%");
            }
            return sb.ToString();
        }

        private static Entry FindEntry(string norm)
        {
            for (int i = 0; i < Normalized.Length; i++)
            {
                string[] keys = Normalized[i].Keys;
                if (keys == null) continue;
                for (int k = 0; k < keys.Length; k++)
                    if (keys[k] == norm) return Normalized[i];
            }
            return Normalized[Normalized.Length - 1];
        }

        // internal static void Validate(List<string> problems)
        // {
        //     for (int i = 0; i < Normalized.Length; i++)
        //     {
        //         string[] keys = Normalized[i].Keys;
        //         if (keys == null) continue;

        //         for (int k = 0; k < keys.Length; k++)
        //         {
        //             for (int j = 0; j < Normalized.Length; j++)
        //             {
        //                 if (j == i) continue;
        //                 string[] other = Normalized[j].Keys;
        //                 if (other == null) continue;

        //                 for (int m = 0; m < other.Length; m++)
        //                 {
        //                     if (other[m] != keys[k]) continue;
        //                     problems.Add("chave '" + keys[k] + "' aparece nas entradas "
        //                         + i + " e " + j + "; a segunda nunca será sorteada");
        //                 }
        //             }
        //         }
        //     }

        //     // Colisao de Contains: chave curta que apareceria dentro de outra mais longa.
        //     for (int i = 0; i < Normalized.Length; i++)
        //     {
        //         string[] a = Normalized[i].Keys;
        //         if (a == null) continue;

        //         for (int k = 0; k < a.Length; k++)
        //         {
        //             for (int j = 0; j < i; j++)
        //             {
        //                 string[] b = Normalized[j].Keys;
        //                 if (b == null) continue;

        //                 for (int m = 0; m < b.Length; m++)
        //                 {
        //                     if (a[k] == b[m]) continue;
        //                     if (!a[k].Contains(b[m])) continue;
        //                     problems.Add("chave '" + b[m] + "' (entrada " + j
        //                         + ") tambem casa com '" + a[k] + "' (entrada " + i
        //                         + "); a entrada " + j + " vence por vir antes");
        //                 }
        //             }
        //         }
        //     }
        // }

        private static string Normalize(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";

            System.Text.StringBuilder sb = new System.Text.StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = char.ToLowerInvariant(s[i]);
                if (char.IsLetterOrDigit(c)) sb.Append(c);
            }
            return sb.ToString();
        }
    }
}