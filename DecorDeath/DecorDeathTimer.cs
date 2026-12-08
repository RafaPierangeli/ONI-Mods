using System;
using UnityEngine;

namespace DecorDeath
{
	internal static class DecorDeathTimer
	{
		public static float TotalDurationSeconds
		{
			get
			{
				return DecorDeathCustomSettings.GetGracePeriodCycles() * 600f;
			}
		}

		public static float ElapsedSeconds
		{
			get
			{
				return DecorDeathTimer.GetElapsedCycles() * 600f;
			}
		}

		public static bool TryGetRemainingTime(out float remainingTime)
		{
			remainingTime = 0f;
			if (GameClock.Instance == null || !DecorDeathCustomSettings.HasGracePeriod())
			{
				return false;
			}
			remainingTime = DecorDeathTimer.TotalDurationSeconds - DecorDeathTimer.ElapsedSeconds;
			return remainingTime > 0f;
		}

		private static float GetElapsedCycles()
		{
			return Mathf.Max(0f, GameUtil.GetCurrentTimeInCycles() - 1f);
		}
	}
}
