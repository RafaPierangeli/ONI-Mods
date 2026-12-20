using System.Collections.Generic;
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
        private const float EmptyThresholdKg = 0.01f;
        private const float RemovalGraceSeconds = 1.5f;

        private const float RegisterGraceSeconds = 1.5f;
        private const float DiscoverInterval = 5f;
        private const int MaxRegistrationTries = 6;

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
            public bool IsNatural;
        }

        private static readonly Dictionary<int, Field> tracked = new Dictionary<int, Field>(8);
        private static readonly List<int> scratch = new List<int>(8);
        private static readonly List<ClusterGridEntity> buffer = new List<ClusterGridEntity>(32);

        //private static bool readyLogged;
        private static bool resolveFailedLogged;
        private static int spawnedThisSession;
        private static int removedThisSession;
        private static int skippedByChance;
        private static float nextDiscover;

        public static void OnSaveLoaded()
        {
            tracked.Clear();
            scratch.Clear();
            buffer.Clear();

            //readyLogged = false;
            resolveFailedLogged = false;
            spawnedThisSession = 0;
            removedThisSession = 0;
            skippedByChance = 0;
            nextDiscover = 0f;
        }

        // ==================================================================
        // public static void EnsureReady()
        // {
        //     if (readyLogged) return;
        //     readyLogged = true;

        //     ModOptions cfg = ModSettings.Current;
        //     if (cfg == null) return;

        //     List<string> problems = new List<string>();
        //     MeteorFieldMap.Validate(problems);
        //     for (int i = 0; i < problems.Count; i++)
        //         UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
        //             + "[REWARD] tabela: " + problems[i]);

        //     UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
        //         + "[REWARD] sistema pronto | gerar=" + (cfg.SpawnMiningFieldOnKill ? "SIM" : "NAO")
        //         + " chance=" + cfg.SpawnChancePercent.ToString("0") + "%"
        //         + " finitos=" + (cfg.FinitePOIs ? "SIM" : "NAO")
        //         + " removemCriados=" + (cfg.RemoveExhaustedFields ? "SIM" : "NAO")
        //         + " removemNaturais=" + (cfg.RemoveExhaustedNaturalFields ? "SIM" : "NAO")
        //         + " notifica=" + (cfg.NotifyNewMiningField ? "SIM" : "NAO")
        //         + " | massa = do prefab (vanilla)");

        //     Tabela();
        // }

        // private static void Tabela()
        // {
        //     string[] keys =
        //     {
        //         "gold", "biological", "copper", "iron", "snow", "oxylite", "regolith", "lightdust", "heavydust",
        //         "ice", "iceandtrees",
        //         "bleachstone", "generico"
        //     };

        //     for (int i = 0; i < keys.Length; i++)
        //     {
        //         UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
        //             + "[REWARD] tabela '" + keys[i] + "' -> " + MeteorFieldMap.DescribePool(keys[i]));
        //     }
        // }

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

            string picked = MeteorFieldMap.Pick(key);

            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                + "[REWARD] meteoro '" + smi.gameObject.GetProperName()
                + "' | " + source
                + " | sorteado " + picked);

            SpawnAt(ClusterGrid.Instance, cell, smi.DestinationWorldID, picked,
                    cfg.MeteorFieldCapacityTons, "meteoro:" + key);
        }

        /// <summary>
        /// Ponto unico de spawn. ZERA os recursos que o prefab traria de brinde.
        ///
        /// capacityTons permanece na assinatura por compatibilidade com o MiniDemolior, mas
        /// NAO define mais a massa do campo: o valor nasce do prefab, como no vanilla.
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

                ClearOneTimeResources(go);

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
                    IsNatural = false
                };

                spawnedThisSession++;

                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[REWARD] campo criado em "
                    + ClusterPathTools.Fmt(cell) + " world=" + worldId
                    + " | prefab=" + prefabId.Replace("HarvestableSpacePOI_", "")
                    + " | origem=" + source
                    + " | total=" + spawnedThisSession);

                if (cfg.NotifyNewMiningField) Notify(placed, worldId);
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] falha ao gerar campo: " + ex.Message);
                if (go != null) Util.KDestroyGameObject(go);
            }
        }

        // ==================================================================
        private static void ClearOneTimeResources(GameObject go)
        {
            try
            {
                ClusterGridOneTimeResourceSpawner.Def def = go.GetDef<ClusterGridOneTimeResourceSpawner.Def>();
                if (def == null) return;

                if (def.thingsToSpawn != null && def.thingsToSpawn.Count > 0)
                {
                    int count = def.thingsToSpawn.Count;
                    def.thingsToSpawn = new List<ClusterGridOneTimeResourceSpawner.Data>();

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

                /// <summary>
        /// Massa e nome sao lidos no TOOLTIP, nao no spawn.
        ///
        /// Motivo: Notify roda logo apos SetActive(true), e a SMI de HarvestablePOI
        /// ainda nao executou StartSM — configuration e' null nesse instante, que era
        /// a origem do "Harvestable mass: ? t.". O delegate do tooltip e' chamado
        /// quando o jogador abre o card, quando a SMI ja esta pronta.
        /// </summary>
        private static void Notify(ClusterGridEntity field, int worldId)
        {
            try
            {
                string planet = ResolveWorldName(field, worldId);

                // Sem asteroide na celula nao existe "near X" honesto: usa o titulo neutro.
                string title = (planet != null)
                    ? string.Format(
                        (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.FIELD_TITLE, planet)
                    : (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.FIELD_TITLE_NO_PLANET;

                Notification n = new Notification(
                    title: title,
                    type: NotificationType.MessageImportant,
                    tooltip: FieldTooltip,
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

        /// <summary>Tooltip montado na abertura do card: SMI ja inicializada.</summary>
        private static string FieldTooltip(List<Notification> list, object data)
        {
            ClusterGridEntity field = data as ClusterGridEntity;
            if (field == null)
                return (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.FIELD_TITLE_NO_PLANET;

            string name = FieldName(field);

        

            float tons = FieldTons(field);
            string mass = (tons > 0f) ? tons.ToString("0.#") : "?";

            return string.Format(
                (string)MODSTRINGS.UI.STARMAPEXPANDED.NOTIFY.FIELD_TOOLTIP,
                name, mass);
        }

        /// <summary>
        /// Nome proprio do campo. KSelectable.GetName() devolve o prefab id
        /// (HarvestableSpacePOI_...) porque ninguem chamou SetName; o nome do jogo
        /// esta em HarvestablePOIClusterGridEntity.m_name.
        /// </summary>
        private static string FieldName(ClusterGridEntity field)
        {
            HarvestablePOIClusterGridEntity poi = field.GetComponent<HarvestablePOIClusterGridEntity>();
            if (poi != null && !string.IsNullOrEmpty(poi.m_name)) return poi.m_name;

            KSelectable sel = field.GetComponent<KSelectable>();
            if (sel != null)
            {
                string n = sel.GetName();
                if (!string.IsNullOrEmpty(n)
                    && !n.StartsWith("HarvestableSpacePOI_",
                                     System.StringComparison.OrdinalIgnoreCase))
                    return n;
            }
            return field.GetProperName();
        }

        /// <summary>Capacidade maxima do campo em toneladas. -1 quando a SMI ainda nao existe.</summary>
        private static float FieldTons(ClusterGridEntity field)
        {
            HarvestablePOIStates.Instance poi = field.GetSMI<HarvestablePOIStates.Instance>();
            if (poi == null || poi.configuration == null) return -1f;
            return poi.poiCapacity / 1000f;
        }

        /// <summary>Mundo dono da celula do campo; null quando esta no vazio entre planetas.</summary>
        private static string ResolveWorldName(ClusterGridEntity field, int worldId)
        {
            int byCell = (field != null)
                ? ClusterUtil.GetAsteroidWorldIdAtLocation(field.Location)
                : -1;

            string name = WorldName(byCell);
            if (name != null) return name;
            return WorldName(worldId);
        }

        private static string WorldName(int worldId)
        {
            if (worldId < 0) return null;
            if (ClusterManager.Instance == null) return null;
            WorldContainer w = ClusterManager.Instance.GetWorld(worldId);
            return (w != null) ? w.GetProperName() : null;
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

                // A opcao depende da ORIGEM do campo: criado aqui ou natural do mapa.
                bool removable = f.IsNatural
                    ? cfg.RemoveExhaustedNaturalFields
                    : cfg.RemoveExhaustedFields;

                if (!removable) continue;

                // SMI precisa estar inicializada: configuration != null garante que
                // poiCapacity ja foi lido de dados reais, nao do default 0.
                if (now - f.SpawnedAt < RemovalGraceSeconds) continue;

                HarvestablePOIStates.Instance poi = f.Ent.GetSMI<HarvestablePOIStates.Instance>();
                if (poi == null || poi.configuration == null) continue;

                if (poi.poiCapacity > EmptyThresholdKg) continue;

                scratch.Add(kv.Key);

                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] campo " + (f.IsNatural ? "NATURAL" : "criado")
                    + " esgotado e removido em " + ClusterPathTools.Fmt(f.Cell)
                    + " world=" + f.WorldId
                    + " | massa=" + poi.poiCapacity.ToString("0.###") + "kg"
                    + " | removidos=" + (removedThisSession + 1));
            }

            for (int i = 0; i < scratch.Count; i++)
            {
                Field f;
                if (tracked.TryGetValue(scratch[i], out f) && f != null && f.Go != null)
                {
                    Util.KDestroyGameObject(f.Go);
                    removedThisSession++;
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

            ModOptions cfg = ModSettings.Current;
            bool includeNatural = (cfg != null && cfg.RemoveExhaustedNaturalFields);

            buffer.Clear();

            foreach (KeyValuePair<AxialI, List<ClusterGridEntity>> kv in grid.cellContents)
            {
                List<ClusterGridEntity> list = kv.Value;
                if (list == null) continue;

                for (int i = 0; i < list.Count; i++)
                {
                    ClusterGridEntity e = list[i];
                    if (e == null || e.Layer != EntityLayer.POI) continue;
                    if (e.GetComponent<HarvestablePOIClusterGridEntity>() == null) continue;

                    int id = e.gameObject.GetInstanceID();
                    if (tracked.ContainsKey(id)) continue;

                    KPrefabID kpid = e.GetComponent<KPrefabID>();
                    bool isMeteor = (kpid != null && kpid.HasTag(MeteorFieldTag.Id));

                    if (!isMeteor && !includeNatural) continue;

                    buffer.Add(e);
                }
            }

            for (int i = 0; i < buffer.Count; i++)
            {
                ClusterGridEntity e = buffer[i];
                if (e == null) continue;

                int id = e.gameObject.GetInstanceID();
                if (tracked.ContainsKey(id)) continue;

                KPrefabID kpid = e.GetComponent<KPrefabID>();
                bool isMeteor = (kpid != null && kpid.HasTag(MeteorFieldTag.Id));

                int worldId = ClusterUtil.GetAsteroidWorldIdAtLocation(e.Location);

                tracked[id] = new Field
                {
                    Go = e.gameObject,
                    Ent = e,
                    Cell = e.Location,
                    WorldId = worldId,
                    SpawnedAt = now,
                    RegistrationChecked = true,
                    IsNatural = !isMeteor
                };

                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[REWARD] campo " + (isMeteor ? "criado" : "NATURAL")
                    + " readotado em " + ClusterPathTools.Fmt(e.Location)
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

        /// <summary>
        /// true quando o campo esta rastreado, e elegivel a remocao pela opcao e ja chegou
        /// a zero. Usado pelo patch de RechargePOI: sem isto, um NewDay que caisse na mesma
        /// janela devolveria ~1,33% da capacidade maxima e o campo sobreviveria.
        /// </summary>
        internal static bool IsPendingRemoval(HarvestablePOIStates.Instance poi)
        {
            if (poi == null || poi.gameObject == null) return false;

            Field f;
            if (!tracked.TryGetValue(poi.gameObject.GetInstanceID(), out f)) return false;
            if (f == null) return false;

            ModOptions cfg = ModSettings.Current;
            if (cfg == null) return false;

            bool removable = f.IsNatural
                ? cfg.RemoveExhaustedNaturalFields
                : cfg.RemoveExhaustedFields;

            if (!removable) return false;

            return poi.poiCapacity <= EmptyThresholdKg;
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