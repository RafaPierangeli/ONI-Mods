using System;
using Newtonsoft.Json;

namespace CritterProofDoors
{
	public class Config
	{

		[JsonProperty]
		public bool TreatDefaultDoorsAsCritterProof { get; set; }

		[JsonProperty]
		public bool UseCustomTextures { get; set; } = true;

		[JsonProperty]
		public bool EnablePneumaticCritterProofDoor { get; set; } = true;

		[JsonProperty]
		public bool EnableCritterProofManualAirlock { get; set; } = true;

		[JsonProperty]
		public bool EnableCritterProofMechanisedAirlock { get; set; } = true;
	}
}
