namespace StarMapExpanded
{
    internal static class WormholeOptions
    {
        internal static bool Enabled
        {
            get
            {
                ModOptions cfg = ModSettings.Current;
                return cfg != null && cfg.EnableWormholes;
            }
        }

        /// <summary>
        /// O mundo novo recebe os pares pela geração do jogo?
        ///
        /// Espelha SunFeature.ShouldInjectIntoWorldGen: com o CGM no comando, o layout é
        /// do jogador e é o Cgm_EnsureWormholeGroup_Patch que coloca o grupo. Injetar
        /// aqui também duplicaria.
        /// </summary>
        internal static bool ShouldInjectIntoWorldGen()
        {
            if (!Enabled) return false;
            if (!DlcManager.FeatureClusterSpaceEnabled()) return false;

            if (CgmBridge.Available && CgmBridge.ControlsLayout)
                return !CgmBridge.PlayerUsedStarmapEditor;

            return true;
        }

        private static int Pairs
        {
            get
            {
                ModOptions cfg = ModSettings.Current;
                if (cfg == null) return 1;
                return cfg.WormholePairs < 2 ? 1 : 2;
            }
        }

        /// <summary>Pares que o editor do CGM mostra ao abrir.</summary>
        internal static int PairsInEditor => Pairs;

        /// <summary>Pares que uma colônia vanilla nova recebe no primeiro load.</summary>
        internal static int PairsInNewSave => Pairs;
    }
}