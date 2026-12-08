using System.Collections.Generic;

namespace StarMapExpanded
{
    /// <summary>
    /// Estado de orbita de um PLANETA. Todos os foguetes nele compartilham o ritmo.
    /// Nada aqui precisa ir para o save: a fase vem do GameClock.
    /// </summary>
    internal sealed class PlanetOrbit
    {
        public int WorldId;
        public AxialI Center = AxialI.INVALID;
        public List<AxialI> Ring;
        public float SecondsPerOrbit = 300f;
        public int Direction = 1;

        /// <summary>Ultimo passo processado, derivado do relogio. int.MinValue = ainda nao inicializado.</summary>
        public int LastStep = int.MinValue;

        /// <summary>Ultimo tempo de jogo processado, para deduplicar entre foguetes do mesmo planeta.</summary>
        public double LastTime = -1.0;

        public int ConfigVersion = -1;
    }

    /// <summary>Cache leve por foguete. So o selector, para nao chamar GetComponent por frame.</summary>
    internal sealed class OrbitState
    {
        public ClusterDestinationSelector Selector;

        /// <summary>Planeta ao qual este foguete esta vinculado. -1 = ainda nao definido.</summary>
        public int WorldId = -1;

        public float DiagTimer;
    }
}