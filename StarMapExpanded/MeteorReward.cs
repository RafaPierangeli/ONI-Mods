using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace StarMapExpanded
{

    [HarmonyPatch(typeof(ClusterMapMeteorShower), "HandleDestruction")]
    internal static class ClusterMapMeteorShower_HandleDestruction_Patch
    {
        private static void Prefix(ClusterMapMeteorShower.Instance smi)
        {
            MeteorReward.OnShotDown(smi);
        }
    }

    internal static class MeteorReward
    {
        private const float EmptyThresholdKg = 0.5f;
        // private const float EmptyGraceSeconds = 8f;

        private const float EmptyGraceSeconds = 1f;          // era 8
        private const float MaxEmptyWithCraftSeconds = 20f;  // teto absoluto
        private const float RegisterGraceSeconds = 1.5f;
        private const float DiscoverInterval = 5f;
        private const int MaxRegistrationTries = 6;

        private static readonly FieldInfo TotalCapacityField =
            AccessTools.Field(typeof(HarvestablePOIConfigurator.HarvestablePOIInstanceConfiguration),
                              "poiTotalCapacity");

        private sealed class Field
        {
            public GameObject Go;
            public ClusterGridEntity Ent;
            public AxialI Cell;
            public int WorldId;
            public float SpawnedAt;
            public bool RegistrationChecked;
            public int RegistrationTries;
            public float NextRegistrationTry;
            public float EmptySince = -1f;
            public bool Notified;
        }

        private static readonly Dictionary<int, Field> tracked = new Dictionary<int, Field>(8);
        private static readonly List<int> scratch = new List<int>(8);
        private static readonly List<ClusterGridEntity> buffer = new List<ClusterGridEntity>(32);

        private static bool readyLogged;
        private static bool resolveFailedLogged;
        private static int spawnedThisSession;
        private static int removedThisSession;
        private static int skippedByChance;
        private static float nextDiscover;
        private static string lastChanceLog;

        public static void OnSaveLoaded()
        {
            tracked.Clear();
            scratch.Clear();
            buffer.Clear();

            readyLogged = false;
            resolveFailedLogged = false;
            spawnedThisSession = 0;
            removedThisSession = 0;
            skippedByChance = 0;
            nextDiscover = 0f;
            lastChanceLog = null;
        }

        // ==================================================================

        public static void EnsureReady()
        {
            if (readyLogged) return;
            readyLogged = true;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null) return;

                        System.Collections.Generic.List<string> problems =
                new System.Collections.Generic.List<string>();
            MeteorFieldMap.Validate(problems);

            for (int i = 0; i < problems.Count; i++)
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] tabela: " + problems[i]);

            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                + "[REWARD] sistema pronto | gerar=" + (cfg.SpawnMiningFieldOnKill ? "SIM" : "NAO")
                + " chance=" + cfg.SpawnChancePercent.ToString("0") + "%"
                + " cap=" + cfg.MeteorFieldCapacityTons.ToString("0.#") + "t"
                + " finitos=" + (cfg.FinitePOIs ? "SIM" : "NAO")
                + " removem=" + (cfg.RemoveExhaustedFields ? "SIM" : "NAO")
                + " notifica=" + (cfg.NotifyNewMiningField ? "SIM" : "NAO"));

            Tabela();
        }

        /// <summary>Loga a tabela completa uma vez por sessao, para auditoria.</summary>
        private static void Tabela()
        {
            string[] keys =
            {
                "gold", "glimmering", "copper", "iron", "metallic", "oxidized",
                "radioactive", "ice", "ocean", "salty", "slimy", "rocky", "sandy",
                "chlorine", "oil", "carbon", "gas", "ceres", "aquatic", "prehistoric", "generico"
            };

            for (int i = 0; i < keys.Length; i++)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] tabela '" + keys[i] + "' -> " + MeteorFieldMap.DescribePool(keys[i]));
            }
        }

        public static void OnShotDown(ClusterMapMeteorShower.Instance smi)
        {
            if (smi == null || smi.gameObject == null) return;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null || !cfg.SpawnMiningFieldOnKill) return;

            AxialI cell = smi.ClusterGridPosition();
            if (cell == AxialI.INVALID)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] celula invalida; campo nao gerado.");
                return;
            }

            string source;
            string key = MeteorFieldMap.KeyFor(smi, out source);

            // ---- Sorteio de chance ----
            float chance = Mathf.Clamp(cfg.SpawnChancePercent, 0f, 100f);
            if (chance < 100f)
            {
                float roll = Random.Range(0f, 100f);
                if (roll >= chance)
                {
                    skippedByChance++;
                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                        + "[REWARD] chance negada: roll=" + roll.ToString("0.#")
                        + " >= " + chance.ToString("0") + "% | chave=" + key
                        + " | skip nesta sessao=" + skippedByChance);
                    return;
                }
            }

            // ---- Escolha do prefab ----
            string picked = (cfg.MeteorFieldPrefabId ?? "").Trim();
            if (string.IsNullOrEmpty(picked)) picked = MeteorFieldMap.Pick(key);

            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                + "[REWARD] meteoro '" + smi.gameObject.GetProperName()
                + "' | " + source
                + " | sorteado " + picked);

            SpawnAt(ClusterGrid.Instance, cell, smi.DestinationWorldID, picked,
                    cfg.MeteorFieldCapacityTons, "meteoro:" + key);
        }

        /// <summary>
        /// Ponto unico de spawn. capacityTons define a massa escavavel e ZERA os recursos que
        /// o prefab traria de brinde. API usada tambem pelos demolidores menores da v10.
        /// </summary>
        internal static void SpawnAt(ClusterGrid grid, AxialI cell, int worldId,
                                     string prefabId, float capacityTons, string source)
        {
            if (grid == null) return;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null) return;

            if (HasPOIAt(grid, cell))
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] ja existe POI em " + ClusterPathTools.Fmt(cell)
                    + "; campo nao gerado (" + source + ").");
                return;
            }

            GameObject prefab = Assets.GetPrefab(new Tag(prefabId ?? ""));
            if (prefab == null)
            {
                if (!resolveFailedLogged)
                {
                    resolveFailedLogged = true;
                    UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                        + "[REWARD] prefab inexistente: '" + prefabId + "'. Campo nao gerado.");
                }
                return;
            }

            GameObject go = null;

            try
            {
                go = Util.KInstantiate(prefab, null, null);
                if (go == null) return;

                KPrefabID kpid = go.GetComponent<KPrefabID>();
                if (kpid != null) kpid.AddTag(MeteorFieldTag.Id, true);

                // ---- Zera o brinde do prefab: databanks e initialLiberatedResources ----
                ClearOneTimeResources(go);

                // ---- Posicao antes de ativar ----
                HarvestablePOIClusterGridEntity poiEnt = go.GetComponent<HarvestablePOIClusterGridEntity>();
                if (poiEnt != null)
                {
                    poiEnt.Init(cell);
                }
                else
                {
                    ClusterGridEntity e0 = go.GetComponent<ClusterGridEntity>();
                    if (e0 == null)
                    {
                        UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                            + "[REWARD] prefab sem ClusterGridEntity; abortado.");
                        Util.KDestroyGameObject(go);
                        return;
                    }
                    e0.Location = cell;
                }

                go.SetActive(true);

                ClusterGridEntity placed = go.GetComponent<ClusterGridEntity>();
                if (placed == null) { Util.KDestroyGameObject(go); return; }

                float capKg = Mathf.Max(0.5f, capacityTons) * 1000f;
                HarvestablePOIStates.Instance poi = placed.GetSMI<HarvestablePOIStates.Instance>();
                if (poi != null) ApplyCapacity(poi, capKg);

                tracked[go.GetInstanceID()] = new Field
                {
                    Go = go,
                    Ent = placed,
                    Cell = cell,
                    WorldId = worldId,
                    SpawnedAt = Time.unscaledTime,
                    RegistrationChecked = false,
                    RegistrationTries = 0,
                    NextRegistrationTry = 0f,
                    EmptySince = -1f
                };

                spawnedThisSession++;

                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[REWARD] campo criado em "
                    + ClusterPathTools.Fmt(cell) + " world=" + worldId
                    + " | prefab=" + prefabId.Replace("HarvestableSpacePOI_", "")
                    + " | cap=" + capacityTons.ToString("0.#") + "t (" + capKg.ToString("0") + "kg)"
                    + " | origem=" + source
                    + " | total=" + spawnedThisSession);

                if (cfg.NotifyNewMiningField) Notify(placed, worldId, capacityTons);
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] falha ao gerar campo: " + ex.Message);

                if (go != null) Util.KDestroyGameObject(go);
            }
        }

        // ==================================================================

        /// <summary>
        /// Esvazia ClusterGridOneTimeResourceSpawner.Def.thingsToSpawn.
        ///
        /// Criado em HarvestablePOIConfig.CreateHarvestablePOI a partir de
        /// poiType.initialDataBanks e poiType.initialLiberatedResources. E o que fazia o campo
        /// mostrar "Data Bank 50, Iridium 10.7t, Gold 10.1t" independente do poiCapacity.
        /// </summary>
        private static void ClearOneTimeResources(GameObject go)
        {
            try
            {
                ClusterGridOneTimeResourceSpawner.Def def = go.GetDef<ClusterGridOneTimeResourceSpawner.Def>();
                if (def == null) return;

                if (def.thingsToSpawn != null && def.thingsToSpawn.Count > 0)
                {
                    int count = def.thingsToSpawn.Count;
                    def.thingsToSpawn = new System.Collections.Generic.List<ClusterGridOneTimeResourceSpawner.Data>();

                    UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                        + "[REWARD] recursos bonus do prefab removidos (" + count + " entradas).");
                }
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] nao consegui zerar thingsToSpawn: " + ex.Message
                    + " — o campo virá com o brinde do prefab.");
            }
        }

        private static void Notify(ClusterGridEntity field, int worldId, float capacityTons)
        {
            try
            {
                KSelectable sel = field.GetComponent<KSelectable>();
                string name = sel != null ? sel.GetName() : field.Name;

                string planet = "?";
                WorldContainer w = (ClusterManager.Instance != null)
                                    ? ClusterManager.Instance.GetWorld(worldId) : null;
                if (w != null) planet = w.GetProperName();

                string title = string.Format(
                    (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.FIELD_TITLE, planet);

                Notification n = new Notification(
                    title: title,
                    type: NotificationType.MessageImportant,
                    tooltip: (list, data) => string.Format(
                        (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.FIELD_TOOLTIP,
                        name, planet, capacityTons.ToString("0.#")),
                    tooltip_data: field,
                    expires: false,
                    delay: 0f,
                    custom_click_callback: new Notification.ClickCallback(OnClick),
                    custom_click_data: field,
                    click_focus: field.transform,
                    volume_attenuation: true,
                    clear_on_click: true,
                    show_dismiss_button: true);

                Notifier notifier = (Game.Instance != null)
                    ? Game.Instance.GetComponent<Notifier>() : null;

                if (notifier == null) return;

                notifier.Add(n, "");
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] falha ao notificar: " + ex.Message);
            }
        }

        private static void OnClick(object data)
        {
            ClusterGridEntity field = data as ClusterGridEntity;
            if (field == null) return;

            ClusterFocus.Focus(field);
        }

        // ==================================================================

        public static void Audit(ClusterGrid grid)
        {
            if (grid == null) return;

            DiscoverExisting(grid);

            if (tracked.Count == 0) return;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null) return;

            float now = Time.unscaledTime;
            scratch.Clear();

            foreach (KeyValuePair<int, Field> kv in tracked)
            {
                Field f = kv.Value;
                if (f == null || f.Go == null) { scratch.Add(kv.Key); continue; }

                if (!f.RegistrationChecked)
                {
                    if (now - f.SpawnedAt < RegisterGraceSeconds) continue;
                    if (now < f.NextRegistrationTry) continue;

                    ConfirmRegistration(grid, kv.Key, f);
                    continue;
                }

                if (!cfg.RemoveExhaustedFields) continue;

                HarvestablePOIStates.Instance poi = f.Ent.GetSMI<HarvestablePOIStates.Instance>();
                if (poi == null) continue;

                if (poi.poiCapacity > EmptyThresholdKg) { f.EmptySince = -1f; continue; }

                if (f.EmptySince < 0f) f.EmptySince = now;
                if (now - f.EmptySince < EmptyGraceSeconds) continue;

                // Foguete na célula não trava a remoção para sempre: os modulos de mineracao
                // reconsultam GetPOIAtCurrentLocation() a cada update, entao destruir com
                // nave presente e seguro. Guarda apenas como curto adiamento.
                if (HasCraftAt(f.Cell) && now - f.EmptySince < MaxEmptyWithCraftSeconds) continue;

                scratch.Add(kv.Key);

                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] campo esgotado e removido em " + ClusterPathTools.Fmt(f.Cell)
                    + " world=" + f.WorldId
                    + " | removidos=" + (removedThisSession + 1));
            }

            for (int i = 0; i < scratch.Count; i++)
            {
                Field f;
                if (tracked.TryGetValue(scratch[i], out f) && f != null && f.Go != null)
                {
                    MeteorReward.ForgetCap(f.Ent.GetSMI<HarvestablePOIStates.Instance>());
                    Util.KDestroyGameObject(f.Go);
                    if (f.EmptySince >= 0f) removedThisSession++;
                }
                tracked.Remove(scratch[i]);
            }

            scratch.Clear();
        }

        private static void ConfirmRegistration(ClusterGrid grid, int id, Field f)
        {
            if (IsOnCell(grid, f.Cell, f.Ent))
            {
                f.RegistrationChecked = true;
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] registro confirmado em " + ClusterPathTools.Fmt(f.Cell)
                    + " (tentativa " + (f.RegistrationTries + 1) + ")");
                return;
            }

            AxialI actual = FindCellOf(grid, f.Ent);

            if (actual != AxialI.INVALID)
            {
                if (actual != f.Cell)
                {
                    UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                        + "[REWARD] registrado em celula diferente: pedido="
                        + ClusterPathTools.Fmt(f.Cell) + " real=" + ClusterPathTools.Fmt(actual));
                    f.Cell = actual;
                }
                f.RegistrationChecked = true;
                return;
            }

            if (f.RegistrationTries < MaxRegistrationTries)
            {
                f.RegistrationTries++;
                f.NextRegistrationTry = Time.unscaledTime + 1f;
                return;
            }

            UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                + "[REWARD] campo NAO esta na grade apos " + MaxRegistrationTries
                + " tentativas; removido.");
            tracked.Remove(id);
            if (f.Go != null) Util.KDestroyGameObject(f.Go);
        }

        private static void DiscoverExisting(ClusterGrid grid)
        {
            float now = Time.unscaledTime;
            if (now < nextDiscover) return;
            nextDiscover = now + DiscoverInterval;

            buffer.Clear();

            foreach (KeyValuePair<AxialI, List<ClusterGridEntity>> kv in grid.cellContents)
            {
                List<ClusterGridEntity> list = kv.Value;
                if (list == null) continue;

                for (int i = 0; i < list.Count; i++)
                {
                    ClusterGridEntity e = list[i];
                    if (e == null || e.Layer != EntityLayer.POI) continue;

                    KPrefabID kpid = e.GetComponent<KPrefabID>();
                    if (kpid == null || !kpid.HasTag(MeteorFieldTag.Id)) continue;
                    if (tracked.ContainsKey(e.gameObject.GetInstanceID())) continue;

                    buffer.Add(e);
                }
            }

            for (int i = 0; i < buffer.Count; i++)
            {
                ClusterGridEntity e = buffer[i];
                if (e == null) continue;

                int id = e.gameObject.GetInstanceID();
                if (tracked.ContainsKey(id)) continue;

                int worldId = ClusterUtil.GetAsteroidWorldIdAtLocation(e.Location);

                tracked[id] = new Field
                {
                    Go = e.gameObject,
                    Ent = e,
                    Cell = e.Location,
                    WorldId = worldId,
                    SpawnedAt = now,
                    RegistrationChecked = true,
                    EmptySince = -1f
                };

                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] campo existente readotado em " + ClusterPathTools.Fmt(e.Location)
                    + "; sera removido quando esgotar.");
            }

            buffer.Clear();
        }

        // ==================================================================

        private static bool HasPOIAt(ClusterGrid grid, AxialI cell)
        {
            List<ClusterGridEntity> list = grid.GetEntitiesOnCell(cell);
            if (list == null) return false;

            for (int i = 0; i < list.Count; i++)
                if (list[i] != null && list[i].Layer == EntityLayer.POI) return true;

            return false;
        }

        private static bool HasCraftAt(AxialI cell)
        {
            foreach (Clustercraft c in Components.Clustercrafts)
            {
                if (c != null && c.Location == cell) return true;
            }
            return false;
        }

        // private static void ApplyCapacity(HarvestablePOIStates.Instance poi, float capKg)
        // {
        //     if (poi.configuration != null)
        //     {
        //         float max = poi.configuration.GetMaxCapacity();   // forca Init()

        //         if (TotalCapacityField != null && max > capKg)
        //             TotalCapacityField.SetValue(poi.configuration, capKg);
        //         else if (TotalCapacityField == null)
        //             UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
        //                 + "[REWARD] poiTotalCapacity inacessivel; hover mostra teto natural, "
        //                 + "mas o clamp mantem o campo finito.");
        //     }

        //     poi.poiCapacity = capKg;
        // }

                /// <summary>
        /// Capacidade imposta no spawn, por InstanceID da SMI.
        ///
        /// NECESSÁRIO PORQUE O POSTFIX DE DeltaPOICapacity CLAMPA PELO CONFIG ATUAL:
        /// o mini-demolidor spawna com cap = MeteorFieldCapacityTons * 2. Sem este registro,
        /// a primeira mineragem reduziria o campo ao valor do config (×1), desfazendo o bônus.
        /// </summary>
        private static readonly Dictionary<int, float> forcedCaps = new Dictionary<int, float>(8);

        internal static float ForcedCapOf(HarvestablePOIStates.Instance poi)
        {
            if (poi == null || poi.gameObject == null) return -1f;

            float cap;
            if (forcedCaps.TryGetValue(poi.gameObject.GetInstanceID(), out cap)) return cap;
            return -1f;
        }

        internal static void ForgetCap(HarvestablePOIStates.Instance poi)
        {
            if (poi == null || poi.gameObject == null) return;
            forcedCaps.Remove(poi.gameObject.GetInstanceID());
        }

        private static void ApplyCapacity(HarvestablePOIStates.Instance poi, float capKg)
        {
            if (poi == null) return;

            if (poi.configuration != null)
            {
                float natural = poi.configuration.GetMaxCapacity();   // forca Init()

                // SEM a condição "max > capKg": ela deixava o valor natural quando o prefab
                // tinha teto menor que o nosso, e era o caso do texto dizendo 21.3 t com
                // poiCapacity em 1 t. Escrevemos sempre.
                if (TotalCapacityField != null)
                {
                    TotalCapacityField.SetValue(poi.configuration, capKg);
                }
                else
                {
                    UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                        + "[REWARD] poiTotalCapacity inacessivel; o texto do card pode mostrar "
                        + "o teto natural do prefab (" + natural.ToString("0.#") + " kg).");
                }
            }

            poi.poiCapacity = capKg;
            forcedCaps[poi.gameObject.GetInstanceID()] = capKg;

            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                + "[REWARD] capacidade aplicada: poiCapacity=" + poi.poiCapacity.ToString("0")
                + " kg | GetMaxCapacity="
                + (poi.configuration != null ? poi.configuration.GetMaxCapacity().ToString("0") : "?")
                + " kg | pedido=" + capKg.ToString("0") + " kg");
        }

        private static bool IsOnCell(ClusterGrid grid, AxialI cell, ClusterGridEntity target)
        {
            List<ClusterGridEntity> list = grid.GetEntitiesOnCell(cell);
            if (list == null) return false;

            for (int i = 0; i < list.Count; i++)
                if (ReferenceEquals(list[i], target)) return true;

            return false;
        }

        private static AxialI FindCellOf(ClusterGrid grid, ClusterGridEntity target)
        {
            foreach (KeyValuePair<AxialI, List<ClusterGridEntity>> kv in grid.cellContents)
            {
                List<ClusterGridEntity> list = kv.Value;
                if (list == null) continue;

                for (int i = 0; i < list.Count; i++)
                    if (ReferenceEquals(list[i], target)) return kv.Key;
            }
            return AxialI.INVALID;
        }
    }
}