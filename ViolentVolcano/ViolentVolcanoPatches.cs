using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace ViolentVolcano
{
    public static class VolcanoRuntime
    {
        public const float GRAVITY = 16f;
        public const float MAGMA_VAPOR_LIMIT = 2356.85f;

        private const float DEG2RAD = 0.017453292f;
        private const float TEMPERATURE_JITTER = 20f;
        private const float SPAWN_HEIGHT = 4f;
        private const string MOD_ORIGIN_ID = "ViolentVolcano";
        private const float ROCK_GAS_MAX_MASS = 2000f;

        private const float NOTIFY_DELAY = 1.5f;
private const float NOTIFY_RETRY = 5f;
        

        private sealed class EruptionRoll
        {
            public bool violent;
            public bool hasModification;
            public Geyser.GeyserModification modification;

            public bool notifyPending;   // notificacao aguardando o jogo classificar
    public float notifyDelay;    // segundos restantes antes de decidir
        }

        private static readonly ConditionalWeakTable<Geyser, EruptionRoll> rolls =
            new ConditionalWeakTable<Geyser, EruptionRoll>();

        private static GameObject cometPrefab;
        private static AccessTools.FieldRef<Comet, float> remainingTileDamageRef;

        static VolcanoRuntime()
        {
            try
            {
                remainingTileDamageRef = AccessTools.FieldRefAccess<Comet, float>("remainingTileDamage");
            }
            catch (Exception e)
            {
                remainingTileDamageRef = null;
                Debug.LogWarning("[ViolentVolcano] campo remainingTileDamage nao encontrado: " +
                                 "o dano a tiles nao vai escalar. " + e.Message);
            }
        }

        public static ModOptions Cfg
        {
            get
            {
                if (ViolentVolcanoMod.Config == null)
                    ViolentVolcanoMod.Config = new ModOptions();
                return ViolentVolcanoMod.Config;
            }
        }

        public static bool IsCandidate(Geyser geyser)
        {
            if (geyser == null || geyser.configuration == null) return false;
            return geyser.configuration.typeId == "small_volcano"
                || geyser.configuration.typeId == "big_volcano";
        }

        // ---------- ciclo da erupção ----------


        public static void OnEruptionStart(Geyser geyser)
        {
            if (!IsCandidate(geyser)) return;

            rolls.Remove(geyser);

            EruptionRoll roll = new EruptionRoll();
            float chance = Mathf.Clamp((float)Cfg.ViolentChance, 0f, 100f);
            roll.violent = UnityEngine.Random.value * 100f < chance;

            // if (roll.violent)
            // {
            //     ApplyMagmaBoost(geyser, roll);

            //     if (Cfg.NotifyViolentEruption)
            //     {
            //         try { VolcanoNotifications.NotifyViolentEruption(geyser); }
            //         catch (Exception e)
            //         { Debug.LogWarning("[ViolentVolcano] notificacao falhou: " + e); }
            //     }
            // }
            if (roll.violent)
{
    ApplyMagmaBoost(geyser, roll);

    if (Cfg.NotifyViolentEruption)
    {
        // Nao da para decidir aqui: o jogo so marca overpressure alguns ticks
        // depois de o emissor tentar e falhar. Agenda e decide no Update.
        roll.notifyPending = true;
        roll.notifyDelay = NOTIFY_DELAY;
    }
}

            rolls.Add(geyser, roll);
        }

        /// <summary>
/// Decide a notificacao adiada: o jogo ja classificou a erupcao em erupting ou
/// overpressure, entao basta ler o estado em vez de adivinhar por geometria.
/// </summary>
public static void TickNotification(Geyser.StatesInstance smi, float dt)
{
    Geyser geyser = smi.master;
    if (geyser == null) return;
    if (!rolls.TryGetValue(geyser, out EruptionRoll roll)) return;
    if (!roll.notifyPending) return;

    roll.notifyDelay -= Mathf.Max(dt, 0.1f);
    if (roll.notifyDelay > 0f) return;

    bool overpressure = smi.IsInsideState(smi.sm.erupt.overpressure);

//     if (overpressure && Cfg.SuppressNotificationWhenBlocked)
// {
//     roll.notifyPending = NOTIFY_RETRY;
//     return;
// }
if (overpressure)
    {
        if (Cfg.SuppressNotificationWhenBlocked)
        {
            // Saida bloqueada: a erupcao existe mas nao produz nada.
            // Reagenda em vez de descartar: se o vulcao desentupir no meio
            // dela, o jogador ainda e avisado de uma erupcao que rende.
            roll.notifyDelay = NOTIFY_RETRY;
            return;
        }
    }

    roll.notifyPending = false;

    try { VolcanoNotifications.NotifyViolentEruption(geyser); }
    catch (Exception e)
    { Debug.LogWarning("[ViolentVolcano] notificacao falhou: " + e); }
}

        public static void OnEruptionEnd(Geyser geyser)
        {
            if (geyser == null) return;

            if (rolls.TryGetValue(geyser, out EruptionRoll roll) && roll.hasModification)
                RemoveOurModifications(geyser);

            VolcanoNotifications.Clear(geyser);
            rolls.Remove(geyser);
        }

        public static bool IsViolent(Geyser geyser)
        {
            if (geyser == null) return false;
            return rolls.TryGetValue(geyser, out EruptionRoll r) && r.violent;
        }

        // ---------- magma extra ----------

        private static void ApplyMagmaBoost(Geyser geyser, EruptionRoll roll)
        {
            float pct = Mathf.Clamp((float)Cfg.MassBonusPercent, 0f, 500f);
            if (pct <= 0f) return;

            roll.modification = new Geyser.GeyserModification
            {
                originID = MOD_ORIGIN_ID,
                massPerCycleModifier = pct / 100f
            };

            geyser.AddModification(roll.modification);
            roll.hasModification = true;
        }

        private static void RemoveOurModifications(Geyser geyser)
        {
            if (geyser.modifications == null) return;

            for (int i = geyser.modifications.Count - 1; i >= 0; i--)
            {
                Geyser.GeyserModification m = geyser.modifications[i];
                if (m.originID == MOD_ORIGIN_ID)
                    geyser.RemoveModification(m);
            }
        }

        // ---------- cometas ----------

        private static GameObject GetCometPrefab()
        {
            if (cometPrefab != null) return cometPrefab;

            cometPrefab = Assets.GetPrefab(MagmaCometConfig.ID);
            if (cometPrefab == null)
            {
                Debug.LogError("[ViolentVolcano] Assets.GetPrefab('" + MagmaCometConfig.ID +
                               "') = null. Verifique IEntityConfig/GetDlcIds() no MagmaCometConfig.");
            }
            return cometPrefab;
        }



        public static void Burst(Geyser.StatesInstance smi)
        {
            Geyser master = smi.master;
            if (master == null || master.configuration == null) return;

            GameObject prefab = GetCometPrefab();
            if (prefab == null) return;

            ModOptions cfg = Cfg;

            int count = Mathf.Clamp(cfg.CometCount, 1, 6);      // seu valor
            float dmgPct = Mathf.Clamp((float)cfg.DamagePercent, 0f, 200f) / 100f;  // seu valor
            float tempOffset = Mathf.Clamp((float)cfg.TemperatureOffset, 0f, 100f);
            float massKg = Mathf.Clamp((float)cfg.CometMassKg, 10f, 200f);

            Comet prefabComet = prefab.GetComponent<Comet>();
            int baseEntityDamage = prefabComet != null ? prefabComet.entityDamage : 0;
            float baseTileDamage = prefabComet != null ? prefabComet.totalTileDamage : 0f;

            // meteoro QUENTE: magma + offset, ±20. Sem teto — o corpo não derrete.
            float center = master.configuration.GetTemperature() + tempOffset;
            float hi = center + TEMPERATURE_JITTER;
            float lo = center - TEMPERATURE_JITTER;

            Vector3 origin = master.transform.GetPosition() + Vector3.up * SPAWN_HEIGHT;
            bool createTiles = cfg.CreateNaturalTiles;
            KPrefabID self = master.GetComponent<KPrefabID>();

            for (int i = 0; i < count; i++)
            {
                GameObject go = Util.KInstantiate(prefab, origin, Quaternion.identity,
                                                  null, null, true, 0);
                if (go == null) continue;

                Comet comet = go.GetComponent<Comet>();
                if (comet == null) { Util.KDestroyGameObject(go); continue; }

                // ⚠️ ANTES do SetActive: OnSpawn lê massRange / temperatureRange
                comet.massRange = new Vector2(massKg * 0.8f, massKg * 1.2f);
                comet.temperatureRange = new Vector2(lo, hi);
                comet.explosionTemperatureRange = new Vector2(lo, hi);   // tile herda a temperatura

                comet.entityDamage = Mathf.Max(0, Mathf.RoundToInt(baseEntityDamage * dmgPct));
                comet.totalTileDamage = Mathf.Max(0f, baseTileDamage * dmgPct);

                if (remainingTileDamageRef != null)
                    remainingTileDamageRef(comet) = comet.totalTileDamage;

                comet.ignoreObstacleForDamage.Set(self);
                if (!createTiles) comet.addTiles = 0;

                go.SetActive(true);

                float deg = UnityEngine.Random.Range(
                    30f + i * 40f - i * 10f,
                    30f + (i + 1) * 40f + (3 - i) * 10f);

                float rad = deg * DEG2RAD;
                float vx = -Mathf.Cos(rad) * 6f;
                vx = vx < 0f ? Mathf.Max(-5f, Mathf.Min(-1.5f, vx))
                             : Mathf.Max(5f, vx);

                comet.Velocity = new Vector2(vx, Mathf.Sin(rad) * 10f);

                KBatchedAnimController anim = go.GetComponent<KBatchedAnimController>();
                if (anim != null) anim.Rotation = -deg - 90f;
            }
        }

        // ---------- gás de rocha ----------

        public static void EmitRockGas(Geyser.StatesInstance smi, float dt)
        {
            int pct = Mathf.Clamp(Cfg.RockGasPercent, 0, 100);
            if (pct <= 0) return;

            Geyser master = smi.master;
            if (master == null || master.configuration == null) return;

            Element rockGas = ElementLoader.FindElementByHash(SimHashes.RockGas);
            if (rockGas == null) return;

            int cell = Grid.OffsetCell(Grid.PosToCell(master.gameObject),
                                       master.outputOffset.x, master.outputOffset.y);
            if (!Grid.IsValidCell(cell)) return;
            if (Grid.Solid[cell]) return;
            if (Grid.Mass[cell] > ROCK_GAS_MAX_MASS) return;

            float mass = master.configuration.GetEmitRate() * (pct / 100f) * Mathf.Max(dt, 0.1f);
            if (mass <= 0f) return;

            float temp = Mathf.Max(MAGMA_VAPOR_LIMIT + 200f, rockGas.defaultValues.temperature);

            SimMessages.EmitMass(cell, rockGas.idx, mass, temp, byte.MaxValue, 0, -1);
        }
    }

    [HarmonyPatch(typeof(Geyser.States), nameof(Geyser.States.InitializeStates))]
    public static class GeyserStates_InitializeStates_Patch
    {
        public static void Postfix(Geyser.States __instance)
        {
            // 1) sorteio + boost de magma, no início da erupção
            __instance.erupt
                .Enter(smi => VolcanoRuntime.OnEruptionStart(smi.master))
                .Exit(smi => VolcanoRuntime.OnEruptionEnd(smi.master));

                 __instance.erupt
        .Update((smi, dt) => VolcanoRuntime.TickNotification(smi, dt),
                UpdateRate.SIM_1000ms, false);

            // 2) cometas e gás de rocha, só enquanto o emissor está expelindo
            __instance.erupt.erupting
                .Update((smi, dt) =>
                {
                    if (!VolcanoRuntime.IsViolent(smi.master)) return;
                    VolcanoRuntime.Burst(smi);
                    VolcanoRuntime.EmitRockGas(smi, dt);
                }, UpdateRate.SIM_1000ms, false);

            // 3) cometas mesmo pressurizado: erupção enterrada deixa de ser desperdício
            __instance.erupt.overpressure
                .Update((smi, dt) =>
                {
                    if (!VolcanoRuntime.Cfg.CometsWhenBlocked) return;
                    if (!VolcanoRuntime.IsViolent(smi.master)) return;
                    VolcanoRuntime.Burst(smi);
                    VolcanoRuntime.EmitRockGas(smi, dt);
                }, UpdateRate.SIM_1000ms, false);
        }
    }

    [HarmonyPatch(typeof(Comet), nameof(Comet.Sim33ms))]
    public static class Comet_Sim33ms_Patch
    {
        private static void Prefix(Comet __instance, float dt)
        {
            if (__instance.EXHAUST_ELEMENT != SimHashes.Magma) return;

            Vector2 v = __instance.Velocity;
            v.y -= VolcanoRuntime.GRAVITY * dt;
            __instance.Velocity = v;

            __instance.GetComponent<KBatchedAnimController>().Rotation =
                -Vector2.SignedAngle(v, Vector2.down);
        }
    }
}