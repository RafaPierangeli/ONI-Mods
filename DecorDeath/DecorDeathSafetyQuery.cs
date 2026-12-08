using System;
using System.Runtime.CompilerServices;

namespace DecorDeath
{

	internal sealed class DecorDeathSafetyQuery : PathFinderQuery
	{
		public DecorDeathSafetyQuery(SafetyChecker checker, KMonoBehaviour cmp, int maxCost)
		{
			this.checker = checker;
			this.cmp = cmp;
			this.maxCost = maxCost;
		}
		public void Reset()
		{
			this.targetCell = PathFinder.InvalidCell;
			this.targetCost = int.MaxValue;
			this.targetConditions = 0;
			this.targetDecor = float.MinValue;
			this.context = new SafetyChecker.Context(this.cmp);
		}

		public override bool IsMatch(int cell, int parent_cell, int cost)
		{
			bool flag = false;
			int safetyConditions = this.checker.GetSafetyConditions(cell, cost, this.context, out flag);
			if (safetyConditions != 0)
			{
				float effectiveDecorAtCell = DecorDeathDecor.GetEffectiveDecorAtCell(this.cmp.gameObject, cell, float.MinValue);
				bool flag2 = DecorDeathMonitor.GetDamageForCell(this.cmp.gameObject, cell) <= 0f;
				bool flag3 = this.targetCell == PathFinder.InvalidCell || DecorDeathMonitor.GetDamageForCell(this.cmp.gameObject, this.targetCell) <= 0f;
				if (safetyConditions > this.targetConditions || (safetyConditions == this.targetConditions && flag2 && !flag3) || (safetyConditions == this.targetConditions && flag2 == flag3 && cost < this.targetCost) || (safetyConditions == this.targetConditions && cost == this.targetCost && effectiveDecorAtCell > this.targetDecor))
				{
					this.targetCell = cell;
					this.targetConditions = safetyConditions;
					this.targetCost = cost;
					this.targetDecor = effectiveDecorAtCell;
					if (flag && flag2)
					{
						return true;
					}
				}
			}
			return cost >= this.maxCost;
		}

		public override int GetResultCell()
		{
			return this.targetCell;
		}

		private int targetCell;

		private int targetCost;

		private int targetConditions;

		private float targetDecor;

		private readonly int maxCost;

		private readonly SafetyChecker checker;

		private readonly KMonoBehaviour cmp;

		private SafetyChecker.Context context;
	}
}
