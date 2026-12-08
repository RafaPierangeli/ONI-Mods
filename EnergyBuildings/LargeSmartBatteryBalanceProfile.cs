using System;

namespace EnergyBuildings
{
	internal sealed class EnergyBuildingsBalanceProfile
	{
		internal EnergyBuildingsBalanceProfile(float steelMassKg, float plasticMassKg, float glassMassKg, float joulesCapacity, float joulesLostPerSecond, float selfHeatKilowatts)
		{
			this.SteelMassKg = steelMassKg;
			this.PlasticMassKg = plasticMassKg;
			this.GlassMassKg = glassMassKg;
			this.JoulesCapacity = joulesCapacity;
			this.JoulesLostPerSecond = joulesLostPerSecond;
			this.SelfHeatKilowatts = selfHeatKilowatts;
		}

		internal readonly float SteelMassKg;

		internal readonly float PlasticMassKg;

		internal readonly float GlassMassKg;

		internal readonly float JoulesCapacity;

		internal readonly float JoulesLostPerSecond;

		internal readonly float SelfHeatKilowatts;
	}
}
