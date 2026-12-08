using System;
using UnityEngine;

namespace BlowDryer
{
	public sealed class BlowDryerCheckpoint : WorkCheckpoint<BlowDryer.Work>
	{
		private bool CheckForOtherSink(bool dir)
		{
			GameObject blowdryer = base.gameObject;
			bool stop = true;
			int cell = Grid.PosToCell(blowdryer);
    bool flag = blowdryer != null && Grid.IsValidCell(cell);
			if (flag)
			{
				cell = Grid.OffsetCell(cell, new CellOffset(dir ? 2 : -2, 0));
				bool flag2 = Grid.IsValidBuildingCell(cell);
				if (flag2)
				{
					GameObject nBlowDryer = Grid.Objects[cell, 1];
					bool flag3;
					if (!(nBlowDryer == null) && !(blowdryer.PrefabID() != nBlowDryer.PrefabID()))
					{
						Operational component = nBlowDryer.GetComponent<Operational>();
						if (component != null && component.IsOperational)
						{
							WorkableReactable.AllowedDirection allowedDirection = this.direction.allowedDirection;
							DirectionControl component2 = nBlowDryer.GetComponent<DirectionControl>();
							WorkableReactable.AllowedDirection? allowedDirection2 = (component2 != null) ? new WorkableReactable.AllowedDirection?(component2.allowedDirection) : null;
							flag3 = !(allowedDirection == allowedDirection2.GetValueOrDefault() & allowedDirection2 != null);
							goto IL_D9;
						}
					}
					flag3 = true;
					IL_D9:
					stop = flag3;
				}
			}
			return stop;
		}

		protected override bool MustStop(GameObject reactor, float direction)
		{
			PrimaryElement element = reactor.GetComponent<PrimaryElement>();
			return (element != null && element.GetComponent<Klei.AI.Effects>().HasEffect("WetFeet")) || (element.GetComponent<Klei.AI.Effects>().HasEffect("SoakingWet") && this.CheckForOtherSink(direction > 0f));
		}

		private const int OFFSET = 2;
	}
}