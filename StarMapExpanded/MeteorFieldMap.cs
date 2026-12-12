using System.Collections.Generic;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Tabela "tipo de meteoro -> campos que ele pode deixar", com peso para sorteio.
    ///
    /// Elementos de cada campo vêm de HarvestablePOIConfig.GenerateConfigs:
    ///   MetallicAsteroidField   -> MoltenIron, Cuprite, Obsidian, MoltenLead
    ///   GildedAsteroidField     -> Gold, Fullerene, RefinedCarbon, SedimentaryRock, Regolith
    ///   SatelliteField          -> Sand, IronOre, MoltenCopper, Glass
    ///   GlimmeringAsteroidField -> MoltenTungsten, Wolframite, Carbon, CO2
    ///   OxidizedAsteroidField   -> Rust, SolidCO2
    ///   IceAsteroidField        -> Ice, SolidCO2, Oxygen, SolidMethane
    ///   InterstellarIceField    -> Ice, SolidCO2, SolidOxygen
    ///   OrganicMassField        -> SlimeMold, Algae, ContaminatedOxygen, Dirt
    ///   RockyAsteroidField      -> Katairite, Granite, Sedimentary, Igneous
    ///   SandyOreField           -> SandStone, Algae, Cuprite, Sand
    ///   RadioactiveAsteroidField-> UraniumOre, Sulfur, BleachStone, Rust
    ///   RadioactiveGasCloud     -> UraniumOre, Chlorine, CO2
    ///   ChlorineCloud           -> Chlorine, BleachStone
    ///   OilyAsteroidField       -> SolidCO2, SolidMethane, CrudeOil
    ///   SaltyAsteroidField      -> SaltWater, Brine, SolidCO2
    ///   CarbonAsteroidField     -> Carbon, RefinedCarbon
    ///   HeliumCloud             -> Hydrogen, Water
    ///   GasGiantCloud           -> Methane, LiquidMethane, Hydrogen
    ///   OxygenRichAsteroidField -> Water, ContaminatedOxygen, Ice
    ///   InterstellarOcean       -> SaltWater, Brine, Salt, Ice
    ///   DLC2CeresField          -> Cinnabar, Mercury, Ice
    ///   DLC5AquaticOreField     -> ZincOre, SiltStone, Corallium, Basalt, Coquina
    ///   DLC4PrehistoricOreField -> NickelOre, Peat, Shale, Amber
    ///   DLC4ImpactorDebrisField1-> Iridium, Gold (raro: peso baixo de propósito)
    ///
    /// As CHAVES são normalizadas no construtor estático (sem underscore, minúsculas), então
    /// tanto "interstellar_ice" aqui quanto "Interstellar Ice" no evento casam igual.
    ///
    /// NOTA DE NOMES: o tipo de cada candidato se chama Candidate, não Pick — Pick é o nome do
    /// MÉTODO de sorteio. C# proíbe tipo aninhado e membro com o mesmo nome na mesma classe
    /// (era o erro "already contains a definition for 'Pick'").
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

        // Ordem importa: a primeira que casar vence. Palavras mais específicas primeiro.
        private static readonly Entry[] Table =
        {
            // ---- metais e ligas ----
            E(new[] { "gilded", "gold" },
              C("HarvestableSpacePOI_GildedAsteroidField", 70),
              C("HarvestableSpacePOI_DLC4ImpactorDebrisField1", 30)),

            E(new[] { "glimmering", "tungsten", "wolframite" },
              C("HarvestableSpacePOI_GlimmeringAsteroidField", 85),
              C("HarvestableSpacePOI_DLC4ImpactorDebrisField1", 15)),

            E(new[] { "copper", "cuprite" },
              C("HarvestableSpacePOI_MetallicAsteroidField", 60),
              C("HarvestableSpacePOI_SatelliteField", 40)),

            E(new[] { "iron", "ferrous" },
              C("HarvestableSpacePOI_MetallicAsteroidField", 60),
              C("HarvestableSpacePOI_SatelliteField", 40)),

            E(new[] { "metallic", "metal", "steel" },
              C("HarvestableSpacePOI_MetallicAsteroidField", 80),
              C("HarvestableSpacePOI_SatelliteField", 20)),

            E(new[] { "oxidized", "rust" },
              C("HarvestableSpacePOI_OxidizedAsteroidField", 80),
              C("HarvestableSpacePOI_MetallicAsteroidField", 20)),

            // ---- radioativo ----
            E(new[] { "radioactive", "uranium", "nuclear" },
              C("HarvestableSpacePOI_RadioactiveAsteroidField", 70),
              C("HarvestableSpacePOI_RadioactiveGasCloud", 30)),

            // ---- gelo e água ----
                        E(new[] { "interstellarice" },
              C("HarvestableSpacePOI_InterstellarIceField", 70),
              C("HarvestableSpacePOI_IceAsteroidField", 30)),

            E(new[] { "ice", "frozen", "snow", "cryo" },
              C("HarvestableSpacePOI_IceAsteroidField", 60),
              C("HarvestableSpacePOI_FrozenOreField", 40)),

            E(new[] { "ocean", "water" },
              C("HarvestableSpacePOI_InterstellarOcean", 60),
              C("HarvestableSpacePOI_OxygenRichAsteroidField", 40)),

            E(new[] { "salty", "salt", "brine" },
              C("HarvestableSpacePOI_SaltyAsteroidField", 80),
              C("HarvestableSpacePOI_InterstellarOcean", 20)),


            // ---- rocha e areia ----
            E(new[] { "rocky", "rock", "granite", "igneous", "sedimentary" },
              C("HarvestableSpacePOI_RockyAsteroidField", 60),
              C("HarvestableSpacePOI_SandyOreField", 40)),

            E(new[] { "sandy", "sand" },
              C("HarvestableSpacePOI_SandyOreField", 80),
              C("HarvestableSpacePOI_RockyAsteroidField", 20)),

                          // ---- ids reais de ClusterMapMeteorShowerConfig ----------------------------------
            // Cada chave abaixo foi conferida contra CreatePrefabs(): o normalizado do eventID
            // tem que CONTER a chave. Sem isso, 5 dos 14 meteoros do jogo caíam no generico.

            // "ClusterBiologicalShower" (slime)
            E(new[] { "biological", "slimy", "slime", "organic", "algae" },
              C("HarvestableSpacePOI_OrganicMassField", 100)),

            // "ClusterOxyliteShower" — o campo mais próximo em composição é o rico em oxigênio
            E(new[] { "oxylite" },
              C("HarvestableSpacePOI_OxygenRichAsteroidField", 70),
              C("HarvestableSpacePOI_IceAsteroidField", 30)),

            // "ClusterRegolithShower", "ClusterLightRegolithShower", "MeteorShowerDustEvent"
            E(new[] { "regolith", "dust" },
              C("HarvestableSpacePOI_RockyAsteroidField", 60),
              C("HarvestableSpacePOI_SandyOreField", 40)),

            // "GassyMooteorEvent" — vem antes de "gas" de propósito, senão perde para HeliumCloud
            E(new[] { "moo", "gassy" },
              C("HarvestableSpacePOI_GasGiantCloud", 100)),

            // ---- gases e líquidos ----
            E(new[] { "chlorine", "bleach" },
              C("HarvestableSpacePOI_ChlorineCloud", 100)),

            E(new[] { "oil", "crude", "petroleum" },
              C("HarvestableSpacePOI_OilyAsteroidField", 100)),

            E(new[] { "carbon", "coal" },
              C("HarvestableSpacePOI_CarbonAsteroidField", 100)),

            E(new[] { "helium", "hydrogen", "gas" },
              C("HarvestableSpacePOI_HeliumCloud", 60),
              C("HarvestableSpacePOI_GasGiantCloud", 40)),

            // ---- DLCs ----
            E(new[] { "ceres", "cinnabar", "mercury" },
              C("HarvestableSpacePOI_DLC2CeresField", 70),
              C("HarvestableSpacePOI_DLC2CeresOreField", 30)),

            E(new[] { "aquatic", "zinc", "corallium" },
              C("HarvestableSpacePOI_DLC5AquaticOreField", 70),
              C("HarvestableSpacePOI_DLC5AquaticMixingField", 30)),

            E(new[] { "prehistoric", "nickel", "amber" },
              C("HarvestableSpacePOI_DLC4PrehistoricOreField", 70),
              C("HarvestableSpacePOI_DLC4PrehistoricMixingField", 30)),

            // ---- fallback ----
            E(new[] { "generico" },
              C("HarvestableSpacePOI_MetallicAsteroidField", 50),
              C("HarvestableSpacePOI_RockyAsteroidField", 30),
              C("HarvestableSpacePOI_OxidizedAsteroidField", 20))
        };

        /// <summary>Chaves normalizadas, para a comparação nunca depender do formato original.</summary>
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

        /// <summary>
        /// Descobre a chave do meteoro. Prioridade: eventID (def), prefab id, nome exibido.
        /// Retorna também qual fonte casou, para o log.
        /// </summary>
         /// <summary>
        /// Descobre a chave do meteoro. Prioridade: eventID (def), prefab id, nome exibido.
        /// </summary>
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
        /// Sorteio ponderado. Procura a entrada cujo pool contém a chave — em QUALQUER posição
        /// do array Keys, não só na primeira.
        ///
        /// Era o bug: a entrada de ouro tem Keys = {"gilded","gold"}, então Keys[0] == "gilded".
        /// Comparar só Keys[0] fazia Pick("gold") não encontrar nada, cair no fallback generico
        /// e sortear RockyAsteroidField para um meteoro de OURO.
        /// </summary>
        internal static string Pick(string key)
        {
            string norm = Normalize(key);
            Entry chosen = FindEntry(norm);

            if (chosen.Pool == null || chosen.Pool.Length == 0)
                return "HarvestableSpacePOI_MetallicAsteroidField";

            int total = 0;
            for (int i = 0; i < chosen.Pool.Length; i++) total += Mathf.Max(0, chosen.Pool[i].Weight);
            if (total <= 0) return chosen.Pool[0].PrefabId;

            int roll = Random.Range(0, total);

            for (int i = 0; i < chosen.Pool.Length; i++)
            {
                roll -= Mathf.Max(0, chosen.Pool[i].Weight);
                if (roll < 0) return chosen.Pool[i].PrefabId;
            }

            return chosen.Pool[chosen.Pool.Length - 1].PrefabId;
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

        /// <summary>Primeira entrada que contém a chave em QUALQUER posição. Fallback = generico.</summary>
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

        /// <summary>
        /// Validação de boot: chave duplicada entre entradas faz uma delas nunca ser sorteada.
        /// Loga aqui, não em produção, onde o sintoma seria "todo meteoro de X dá ferro".
        /// </summary>
        internal static void Validate(System.Collections.Generic.List<string> problems)
        {
            for (int i = 0; i < Normalized.Length; i++)
            {
                string[] keys = Normalized[i].Keys;
                if (keys == null) continue;

                for (int k = 0; k < keys.Length; k++)
                {
                    for (int j = 0; j < Normalized.Length; j++)
                    {
                        if (j == i) continue;

                        string[] other = Normalized[j].Keys;
                        if (other == null) continue;

                        for (int m = 0; m < other.Length; m++)
                        {
                            if (other[m] != keys[k]) continue;
                            problems.Add("chave '" + keys[k] + "' aparece nas entradas "
                                + i + " e " + j + "; a segunda nunca será sorteada");
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Minúsculas + sem separadores. Assim "Gold Meteor Shower", "GoldMeteorShower" e
        /// "gold_meteor_shower" viram "goldmeteorshower" e casam com a chave "gold".
        /// Aplicado também às chaves da tabela no construtor estático — era o bug em que
        /// "interstellar_ice" nunca casava com o texto normalizado.
        /// </summary>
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