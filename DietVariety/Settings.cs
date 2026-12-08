using System;
using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace DietVariety
{
	
	[RestartRequired]
	[ConfigFile("DietVariety.Settings.json", true, false)]
	[Serializable]
	internal class Settings
	{

		public static Settings Instance
		{
			get
			{
				if (Settings._instance == null)
				{
					Settings._instance = JsonSerializer<Settings>.Deserialize("");
				}
				if (Settings._instance == null)
				{
					Settings._instance = new Settings();
					JsonSerializer<Settings>.Serialize(Settings._instance, "");
				}
				return Settings._instance;
			}
		}


		[JsonProperty]
		[Limit(0.0, 15.0)]
		[Option("Min Food Types Required", "Duplicants need that many different meals to satisfy their requirements and reach 0 morale bonus.", null)]
		public int MinFoodTypesRequired { get; set; }

	
		[JsonProperty]
		[Limit(1.0, 25.0)]
		[Option("Max Meals Counted", "This many meals will be counted. Older meals will not be tracked.", null)]
		public int MaxMealsCounted { get; set; }

		
		[JsonProperty]
		[Limit(0.0, 5.0)]
		[Option("Morale PerFood Type", "Each unique meal will grant that much morale bonus.", null)]
		public float MoralePerFoodType { get; set; }

		
		public ushort PreferencePenaltyForEatenTypes { get; set; }

		
		public static void PLib_Initalize()
		{
			Settings._instance = POptions.ReadSettings<Settings>();
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000026BC File Offset: 0x000008BC
		public Settings()
		{
			this.MinFoodTypesRequired = 5;
			this.MoralePerFoodType = 1f;
			this.MaxMealsCounted = 15;
			this.PreferencePenaltyForEatenTypes = 100;
		}

		
		private static Settings _instance;
	}
}
