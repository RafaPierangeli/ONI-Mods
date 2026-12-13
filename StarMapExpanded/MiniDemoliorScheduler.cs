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

        public void Sim1000ms(float dt)
        {
            ModOptions cfg = ModSettings.Current;
            if (cfg == null || !cfg.EnableMiniDemolior) return;

            int cycle = (int)GameUtil.GetCurrentTimeInCycles();
            if (cycle == lastRolledCycle) return;
            lastRolledCycle = cycle;

            // Carência como limiar, não como timer: mudar a opção no menu vale na hora,
            // sem reiniciar contagem e sem estado extra para serializar.
            if (cycle < cfg.MiniDemoliorGraceCycles) return;

            ClusterGrid grid = ClusterGrid.Instance;
            if (grid == null) return;

            // Demolidor do jogo em voo bloqueia, independentemente da carência.
            if (MiniDemolior.CountVanilla(grid) > 0) return;
            if (MiniDemolior.CountActive() >= cfg.MiniDemoliorMaxSimultaneous) return;

            if (cfg.MiniDemoliorChancePercent <= 0f) return;

            if (UnityEngine.Random.Range(0f, 100f) >= cfg.MiniDemoliorChancePercent) return;

            string detail;
            if (MiniDemolior.TryLaunch(cfg, out detail))
            {
                spawnedTotal++;
                UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX
                    + "[MINI] criado no ciclo " + cycle + " | " + detail
                    + " | total=" + spawnedTotal);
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