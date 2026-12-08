using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DecorDeath
{

	internal static class DecorDeathMesmerized
	{
		public static bool IsImmuneToPoorDecor(GameObject gameObject)
		{
			DecorDeathMesmerized.WorldBuff worldBuff;
			return DecorDeathMesmerized.TryGetActiveBuff(gameObject, out worldBuff);
		}

		public static bool TryGetActiveBuff(GameObject gameObject, out DecorDeathMesmerized.WorldBuff buff)
		{
			return DecorDeathMesmerized.TryGetActiveBuff(gameObject.GetMyWorldId(), out buff);
		}

		public static bool TryGetActiveBuff(int worldId, out DecorDeathMesmerized.WorldBuff buff)
		{
			buff = default(DecorDeathMesmerized.WorldBuff);
			if (DecorDeathCustomSettings.IsPoorDecorDisabled() || ClusterManager.Instance == null || GameClock.Instance == null)
			{
				return false;
			}
			WorldContainer world = ClusterManager.Instance.GetWorld(worldId);
			if (world == null || world.IsStartWorld || world.IsModuleInterior || !world.IsDupeVisited)
			{
				return false;
			}
			float num = (world.DupeVisitedTimestamp + 10f - GameUtil.GetCurrentTimeInCycles()) * 600f;
			if (num <= 0f)
			{
				return false;
			}
			buff = new DecorDeathMesmerized.WorldBuff(world.id, world.GetProperName(), num);
			return true;
		}

		public const float DurationCycles = 10f;

		public const float DurationSeconds = 6000f;

		internal readonly struct WorldBuff
		{
			public WorldBuff(int worldId, string worldName, float remainingTime)
			{
				this.WorldId = worldId;
				this.WorldName = worldName;
				this.RemainingTime = remainingTime;
			}

			public int WorldId { get; }

			public string WorldName { get; }

			public float RemainingTime { get; }
		}
	}
}
