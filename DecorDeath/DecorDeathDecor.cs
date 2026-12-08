using System;
using System.Runtime.CompilerServices;
using Klei.AI;
using UnityEngine;

namespace DecorDeath
{

	internal static class DecorDeathDecor
	{
		public static float GetEffectiveDecor(GameObject gameObject)
		{
			return DecorDeathDecor.GetEffectiveDecorAtCell(gameObject, Grid.PosToCell(gameObject), 0f);
		}

		public static float GetEffectiveDecorAtCell(GameObject gameObject, int cell, float invalidValue = 0f)
		{
			if (!Grid.IsValidCell(cell))
			{
				return invalidValue;
			}
			return GameUtil.GetDecorAtCell(cell) + DecorDeathDecor.GetDecorExpectationOffset(gameObject);
		}

		private static float GetDecorExpectationOffset(GameObject gameObject)
		{
			Attributes attributes = gameObject.GetAttributes();
			if (attributes != null)
			{
				return attributes.Add(Db.Get().Attributes.DecorExpectation).GetTotalValue();
			}
			return 0f;
		}
	}
}
