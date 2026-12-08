using System;

namespace EnergyBuildings
{
	internal sealed class LargeBatteryBalanceProfile
	{
		internal LargeBatteryBalanceProfile(float lBMassKg, float joulesCapacity, float joulesLostPerSecond, float selfHeatKilowatts)
		{
			this.LBMassKg = lBMassKg;
			this.LBJoulesCapacity = joulesCapacity;
			this.LBJoulesLostPerSecond = joulesLostPerSecond;
			this.LBSelfHeatKilowatts = selfHeatKilowatts;
		}

		internal readonly float LBMassKg;

		internal readonly float LBJoulesCapacity;

		internal readonly float LBJoulesLostPerSecond;

		internal readonly float LBSelfHeatKilowatts;
	}
}