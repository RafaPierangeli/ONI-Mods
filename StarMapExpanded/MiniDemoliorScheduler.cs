using HarmonyLib;
using KSerialization;
using UnityEngine;

namespace StarMapExpanded
{
    /// <summary>
    /// Scheduler global, no SaveGame (mesmo padrão do BlastScheduler de referência).
    ///
    /// UM ROLL POR CICLO: Sim1000ms roda 600x por ciclo (1 ciclo = 600 s). Rollar a cada tick
    /// daria ~99,8% por ciclo em vez de 1%. A guarda lastRolledCycle garante um sorteio por
    /// fronteira de ciclo, e é serializada para recarregar o save não dar um roll extra.
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class MiniDemoliorScheduler : KMonoBehaviour, ISim1000ms
    {
        [Serialize] private int lastRolledCycle = -1;
        [Serialize] private int spawnedTotal;

        [Serialize] private float nextRollAt = -1f;
        //[Serialize] private int spawnedTotal;

        public void Sim1000ms(float dt)
        {
            ModOptions cfg = ModSettings.Current;
            if (cfg == null || !cfg.EnableMiniDemolior) return;

            if (!DlcManager.IsContentSubscribed("DLC4_ID")) return;

            float now = GameUtil.GetCurrentTimeInCycles() * 600f;

            // Fase aleatória: o primeiro sorteio cai num segundo qualquer do ciclo, não no
            // início. Antes, todos os spawns aconteciam no mesmo instante do ciclo — o que
            // também fazia vários impactores partirem juntos da borda.
            if (nextRollAt < 0f)
            {
                nextRollAt = now + UnityEngine.Random.Range(0f, 600f);
                return;
            }

            if (now < nextRollAt) return;

            nextRollAt = now + 600f;

            if (GameUtil.GetCurrentTimeInCycles() < cfg.MiniDemoliorGraceCycles) return;

            ClusterGrid grid = ClusterGrid.Instance;
            if (grid == null) return;

            if (MiniDemolior.CountVanilla(grid) > 0) return;
            if (MiniDemolior.CountActive() >= cfg.MiniDemoliorMaxSimultaneous) return;
            if (cfg.MiniDemoliorChancePercent <= 0f) return;

            if (UnityEngine.Random.Range(0f, 100f) >= cfg.MiniDemoliorChancePercent) return;

            string detail;
            if (MiniDemolior.TryLaunch(cfg, out detail))
            {
                spawnedTotal++;
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[MINI] criado | ciclo " + GameUtil.GetCurrentTimeInCycles().ToString("0.00")
                    + " | " + detail + " | total=" + spawnedTotal);
            }
            else if (OrbitMotor.Diagnostics)
            {
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[MINI] roll passou, lancamento falhou: " + detail);
            }
        }
    }

    [HarmonyPatch(typeof(SaveGame), "OnPrefabInit")]
    internal static class SaveGame_MiniDemoliorAttach
    {
        private static void Postfix(SaveGame __instance)
        {
            __instance.gameObject.AddOrGet<MiniDemoliorScheduler>();
        }
    }
}