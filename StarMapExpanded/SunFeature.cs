using Klei.CustomSettings;

namespace StarMapExpanded
{
    /// <summary>Estado central do sol. Um lugar so para a pergunta "o sol existe neste jogo?".</summary>
    internal static class SunFeature
    {
        /// <summary>Opcao ligada e DLC de cluster espacial presente.</summary>
        internal static bool Enabled
        {
            get
            {
                ModOptions cfg = ModSettings.Current;
                if (cfg == null || !cfg.EnableSun) return false;
                return DlcManager.FeatureClusterSpaceEnabled();
            }
        }

        internal static readonly AxialI Cell = AxialI.ZERO;


        internal static bool ShouldInjectIntoWorldGen()
        {
            if (!Enabled) return false;

            if (CgmBridge.Available && CgmBridge.ControlsLayout)
            {
                // CGM é dono do layout. Só injetamos se o jogador NÃO usou o editor —
                // se usou e deixou o sol fora, a ausência é a escolha dele.
                return !CgmBridge.PlayerUsedStarmapEditor;
            }
            return true;
        }
    }
}