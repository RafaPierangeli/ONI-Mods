using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Klei.CustomSettings;


namespace DecorDeath
{
	
	internal static class DecorDeathCustomSettings
	{
		public static SettingConfig GracePeriod { get; } = new ListSettingConfig("DecorDeathGracePeriod", STRINGS.UI.FRONTEND.CUSTOMGAMESETTINGSSCREEN.SETTINGS.DECORDEATHGRACEPERIOD.NAME, STRINGS.UI.FRONTEND.CUSTOMGAMESETTINGSSCREEN.SETTINGS.DECORDEATHGRACEPERIOD.TOOLTIP, new List<SettingLevel>(6)
		{
			new SettingLevel("Off", STRINGS.UI.FRONTEND.CUSTOMGAMESETTINGSSCREEN.SETTINGS.DECORDEATHGRACEPERIOD.LEVELS.OFF.NAME, STRINGS.UI.FRONTEND.CUSTOMGAMESETTINGSSCREEN.SETTINGS.DECORDEATHGRACEPERIOD.LEVELS.OFF.TOOLTIP, 3L, null),
			new SettingLevel("VeryEasy", "Rose-Tinted Glasses", "These Duplicants decorate christmas trees with Heavi-Watt Wire\n\nProtection lasts 200 cycles", 2L, null),
			new SettingLevel("Easy", "Extended", "The grace period ends later than usual\n\nProtection lasts 100 cycles", 1L, null),
			new SettingLevel("Default", "Default", "Protection lasts 50 cycles", 0L, null),
			new SettingLevel("Hard", "Reduced", "The grace period ends sooner than usual\n\nProtection lasts 20 cycles", 3L, null),
			new SettingLevel("VeryHard", "Art Critics", "There was never any hope\n\nDuplicants are immediately affected by poor decor", 4L, null)
		}, "Default", "VeryEasy", 8L, false, true, null, "", false, null);

		public static void EnsureRegistered(CustomGameSettings settings)
		{
			if (!settings.QualitySettings.ContainsKey("DecorDeathGracePeriod"))
			{
				settings.AddQualitySettingConfig(DecorDeathCustomSettings.GracePeriod);
			}
			if (!settings.CoordinatedQualitySettings.Contains("DecorDeathGracePeriod"))
			{
				settings.CoordinatedQualitySettings.Add("DecorDeathGracePeriod");
			}
			DecorDeathCustomSettings.EnsureCurrentValue(settings);
		}

		public static bool IsPoorDecorDisabled()
		{
			return DecorDeathCustomSettings.GetCurrentLevelId() == "Off";
		}

		public static float GetGracePeriodCycles()
		{
			string currentLevelId = DecorDeathCustomSettings.GetCurrentLevelId();
			float result;
			if (!(currentLevelId == "VeryEasy"))
			{
				if (!(currentLevelId == "Easy"))
				{
					if (!(currentLevelId == "Default"))
					{
						if (!(currentLevelId == "Hard"))
						{
							if (!(currentLevelId == "VeryHard"))
							{
								if (!(currentLevelId == "Off"))
								{
									result = 50f;
								}
								else
								{
									result = 0f;
								}
							}
							else
							{
								result = 0f;
							}
						}
						else
						{
							result = 20f;
						}
					}
					else
					{
						result = 50f;
					}
				}
				else
				{
					result = 100f;
				}
			}
			else
			{
				result = 200f;
			}
			return result;
		}

		public static bool ShouldShowGracePeriodNotificationPreview()
		{
			return DecorDeathCustomSettings.GetCurrentLevelId() == "VeryHard";
		}

		public static bool HasGracePeriod()
		{
			return !DecorDeathCustomSettings.IsPoorDecorDisabled() && DecorDeathCustomSettings.GetGracePeriodCycles() > 0f;
		}

		private static string GetCurrentLevelId()
		{
			CustomGameSettings instance = CustomGameSettings.Instance;
			if (instance == null)
			{
				return "Default";
			}
			DecorDeathCustomSettings.EnsureRegistered(instance);
			return instance.GetCurrentQualitySetting(DecorDeathCustomSettings.GracePeriod).id;
		}

		private static void EnsureCurrentValue(CustomGameSettings settings)
		{
			if (DecorDeathCustomSettings.HasStoredValue(settings))
			{
				return;
			}
			string text;
			if (settings.customGameMode == CustomGameSettings.CustomGameMode.Nosweat)
			{
				text = DecorDeathCustomSettings.GracePeriod.GetNoSweatDefaultLevelId();
			}
			else
			{
				text = DecorDeathCustomSettings.GracePeriod.GetDefaultLevelId();
			}
			string value = text;
			settings.SetQualitySetting(DecorDeathCustomSettings.GracePeriod, value, false);
		}

		private static bool HasStoredValue(CustomGameSettings settings)
		{
			bool result;
			try
			{
				settings.GetCurrentQualitySettingLevelId(DecorDeathCustomSettings.GracePeriod);
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}
	}
}
