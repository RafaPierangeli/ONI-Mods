using System;

namespace DecorDeath
{
    internal sealed class DecorDeathMesmerizedStatusData
    {
        public DecorDeathMesmerizedStatusData(int worldId)
        {
            this.WorldId = worldId;
        }

        public int WorldId { get; }
    }
}
