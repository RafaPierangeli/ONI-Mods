using System;
using STRINGS;

namespace DoubleBed
{
	internal static class DoubleCotConstraints
	{
		public static readonly Tag DoubleCotBed = new Tag("DoubleCotBed");

		public static readonly RoomConstraints.Constraint HAS_DOUBLE_COT =
			new RoomConstraints.Constraint(
				bc => bc.HasTag(DoubleCotConstraints.DoubleCotBed),
				null,
				times_required: 2,
				name: STRINGS.ROOMS.CRITERIA.DOUBLECOT.NAME,
				description: STRINGS.ROOMS.CRITERIA.DOUBLECOT.DESCRIPTION

		);

		public static readonly RoomConstraints.Constraint ONLY_DOUBLE_COTS =
			new RoomConstraints.Constraint(
				(Func<KPrefabID, bool>)null,
				room =>
				{
					if (room == null) return false;
					foreach (KPrefabID b in room.buildings)
					{
						if (b == null) continue;
						if (b.HasTag(RoomConstraints.ConstraintTags.BedType)
							&& !b.HasTag(DoubleCotConstraints.DoubleCotBed))
							return false;
					}
					return true;
				},
				1,
				name: STRINGS.ROOMS.CRITERIA.ONLYDOUBLECOTS.NAME,
				description: STRINGS.ROOMS.CRITERIA.ONLYDOUBLECOTS.DESCRIPTION);

		public static RoomConstraints.Constraint CeilingHeight(int height)
		{
			return new RoomConstraints.Constraint(
				(Func<KPrefabID, bool>)null,
				room => 1 + room.cavity.maxY - room.cavity.minY >= height,
				1,
				name: string.Format(ROOMS.CRITERIA.CEILING_HEIGHT.NAME, height.ToString()),
				description: string.Format(ROOMS.CRITERIA.CEILING_HEIGHT.DESCRIPTION, height.ToString()));
		}
	}
}