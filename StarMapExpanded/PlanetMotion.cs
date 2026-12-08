using System.Collections.Generic;

namespace StarMapExpanded
{
        internal sealed class PlanetMotion
    {
        public int WorldId;

        /// <summary>0 = vai e volta, 1 = anel.</summary>
        public int Pattern;

        /// <summary>Celulas ABSOLUTAS da rota. Independe de direcao.</summary>
        public List<AxialI> Route;

        public int Index;

        /// <summary>
        /// Sentido de TRAVESSIA apenas (+1 / -1). Nao entra na geometria da rota:
        /// trocar o sentido nao pode mover o planeta de lugar.
        /// </summary>
        public int Direction = 1;

        public float SecondsPerStep = 1800f;
        public float Phase;

        public long LastStep = long.MinValue;
        public int Cooldown;
        public int ConfigVersion = -1;

        public bool Ready;

        internal int Len { get { return Route != null ? Route.Count : 0; } }
        internal int Wrap(int i)
        {
            int n = Len;
            if (n == 0) return 0;
            i %= n;
            if (i < 0) i += n;
            return i;
        }
    }

    /// <summary>Resumo do movimento para o hover. Somente leitura.</summary>
    internal struct PlanetMotionStatus
    {
        public bool Discovered;
        public float SecondsToNextStep;
        public bool IsRing;
        public int StepIndex;
        public int Total;
        public bool BlockedNow;
    }
}