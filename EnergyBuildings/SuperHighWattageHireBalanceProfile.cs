using System;

namespace EnergyBuildings
{
	internal sealed class SuperHighWattageHireBalanceProfile
	{
		internal SuperHighWattageHireBalanceProfile(float ceramicMassKg, float plasticMassKg, float highCondutorMassKg, float wattsCapacity)
		{
			this.CeramicMassKg = ceramicMassKg;
			this.PlasticMassKg = plasticMassKg;
			this.HighCondutorMassKg = highCondutorMassKg;
			this.WattsCapacity = wattsCapacity;
	
		}

		internal readonly float CeramicMassKg;

		internal readonly float PlasticMassKg;

		internal readonly float HighCondutorMassKg;

		internal readonly float WattsCapacity;

	}
}
