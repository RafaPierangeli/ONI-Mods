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

        /// <summary>
        /// O jogador controla o layout? Se sim, o layout dele manda: nao injetamos nada.
        ///
        /// Compara pelo ID do cluster customizado do CGM sem referenciar a assembly dele,
        /// entao o mod continua carregando mesmo sem o Sgt instalado.
        /// </summary>
        private static bool PlayerControlsLayout()
        {
            string id = CustomGameSettings.Instance?
                .GetCurrentQualitySetting(CustomGameSettingConfigs.ClusterLayout)?.id;
            return id == "expansion1::clusters/CGMCluster";
        }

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