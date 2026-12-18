namespace StarMapExpanded
{
    /// <summary>
    /// Porta unica dos logs de diagnostico do mod.
    ///
    /// DESLIGADO por padrao: o Player.log do jogador nao recebe nada nosso.
    /// Ligado pela opcao de Debug quando precisamos investigar um bug report.
    ///
    /// POR QUE NAO [Conditional("DEBUG")]: isso remove a chamada no build de Release —
    /// exatamente o build que o jogador usa. Precisamos poder ligar o log NO save dele.
    /// </summary>
    internal static class Diag
    {
        internal static bool On
        {
            get
            {
                ModOptions cfg = ModSettings.Current;
                return cfg != null && cfg.VerboseLogs;
            }
        }

        internal static void Log(string msg)
        {
            if (!On) return;
            UnityEngine.Debug.Log(StarMapExpandedMod.LOG_PREFIX + msg);
        }

        internal static void Warn(string msg)
        {
            if (!On) return;
            UnityEngine.Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX + msg);
        }
    }
}