using System;
using STRINGS;

namespace IncubatorPlus
{
	internal static class IncubatorRoomConstraints
	{
		public static readonly Tag IncubatorRoom = new Tag("IncubatorRoom");

		public static readonly RoomConstraints.Constraint HAS_INCUBATOR =
			new RoomConstraints.Constraint(
				bc => bc.HasTag(IncubatorRoomConstraints.IncubatorRoom),
				null,
				times_required: 2,
				name: MODSTRINGS.ROOMS.CRITERIA.INCUBATORROOM.NAME,
				description: MODSTRINGS.ROOMS.CRITERIA.INCUBATORROOM.DESCRIPTION

		);

		// public static readonly RoomConstraints.Constraint ONLY_DOUBLE_COTS =
		// 	new RoomConstraints.Constraint(
		// 		(Func<KPrefabID, bool>)null,
		// 		room =>
		// 		{
		// 			if (room == null) return false;
		// 			foreach (KPrefabID b in room.buildings)
		// 			{
		// 				if (b == null) continue;
		// 				if (b.HasTag(RoomConstraints.ConstraintTags.BedType)
		// 					&& !b.HasTag(IncubatorRoomConstraints.IncubatorRoom))
		// 					return false;
		// 			}
		// 			return true;
		// 		},
		// 		1,
		// 		name: STRINGS.ROOMS.CRITERIA.ONLYDOUBLECOTS.NAME,
		// 		description: STRINGS.ROOMS.CRITERIA.ONLYDOUBLECOTS.DESCRIPTION);

	}
}