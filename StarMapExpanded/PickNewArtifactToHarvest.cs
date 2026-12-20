using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{
    [HarmonyPatch(typeof(ArtifactPOIStates.Instance), "PickNewArtifactToHarvest")]
    internal static class ArtifactPOIStates_PickNewArtifactToHarvest_Patch
    {
        private const string Mug = "artifact_officemug";

        /// <summary>
        /// placedArtifacts e' [Serialize] e nunca e' limpo. Quando o pool de artefatos do
        /// save esgota, ArtifactSelector.GetUniqueArtifactID devolve artifact_officemug e
        /// todo POI novo vira caneca ate o fim do jogo.
        ///
        /// Aqui devolvemos um artefato do pool real. Restrito aos NOSSOS campos
        /// (tag MeteorFieldTag.Id, aplicada em MeteorReward.SpawnAt) para nao alterar o
        /// comportamento dos POIs naturais do mapa.
        ///
        /// Ressalva: como o pool esta esgotado, repeticao e' inevitavel — mas caneca, nao.
        /// </summary>
        private static readonly FieldInfo PlacedField =
            AccessTools.Field(typeof(ArtifactSelector), "placedArtifacts");

        private static void Postfix(ArtifactPOIStates.Instance __instance, ref string __result)
        {
            if (__result != Mug) return;                       // vanilla achou artefato livre
            if (__instance == null || __instance.gameObject == null) return;
            if (ArtifactSelector.Instance == null) return;

            KPrefabID kpid = __instance.gameObject.GetComponent<KPrefabID>();
            if (kpid == null) return;
            if (!kpid.HasTag(MeteorFieldTag.Id)) return;       // nao e campo nosso

            List<string> pool = GetPool(ArtifactType.Space);
            if (pool == null || pool.Count == 0) pool = GetPool(ArtifactType.Any);
            if (pool == null || pool.Count == 0) return;       // mantem a caneca

            int start = UnityEngine.Random.Range(0, pool.Count);

            // Passada 1: prefere um artefato ainda nao colocado neste save.
            for (int i = 0; i < pool.Count; i++)
            {
                string id = pool[(start + i) % pool.Count];
                if (!Valid(id)) continue;
                if (AlreadyPlaced(ArtifactType.Space, id)) continue;

                Reserve(id);
                __result = id;
                return;
            }

            // Passada 2: tudo ja usado -> aceita repeticao (melhor que caneca).
            for (int i = 0; i < pool.Count; i++)
            {
                string id = pool[(start + i) % pool.Count];
                if (!Valid(id)) continue;

                //Reserve(id);
                __result = id;
                return;
            }
            // nenhum artefato valido para este save: fica a caneca do vanilla
        }

        /// <summary>Prefab existe e o DLC esta ativo no save.</summary>
        private static bool Valid(string id)
        {
            if (string.IsNullOrEmpty(id)) return false;
            GameObject prefab = Assets.GetPrefab(new Tag(id));
            if (prefab == null) return false;
            KPrefabID k = prefab.GetComponent<KPrefabID>();
            if (k != null && !Game.IsCorrectDlcActiveForCurrentSave(k)) return false;
            return true;
        }

        /// <summary>
        /// Marca o id como usado, igual ao ramo aleatorio do vanilla
        /// (GetUniqueArtifactID tambem reserva). Sem isto, o mesmo artefato seria
        /// escolhido de novo em todo campo seguinte.
        /// </summary>
        private static void Reserve(string id)
        {
            try { ArtifactSelector.Instance.ReserveArtifactID(id, ArtifactType.Space); }
            catch { /* reserva e' otimizacao; falha nao impede o spawn */ }
        }

        /// <summary>Le placedArtifacts (private [Serialize]) so para preferir ids novos.</summary>
        private static bool AlreadyPlaced(ArtifactType type, string id)
        {
            if (PlacedField == null || ArtifactSelector.Instance == null) return false;
            try
            {
                IDictionary dict = PlacedField.GetValue(ArtifactSelector.Instance) as IDictionary;
                if (dict == null) return false;
                IList list = dict[type] as IList;
                return list != null && list.Contains(id);
            }
            catch { return false; }
        }

        private static List<string> GetPool(ArtifactType type)
        {
            try { return ArtifactConfig.artifactItems[type]; }
            catch { return null; }
        }
    }
}