using System;

namespace IncubatorPlus
{
	internal static class IncubatorRoom
	{
		public const string ID = "IncubatorRoom";
		private static RoomType instance;

		public static RoomType Get()
		{
			if (IncubatorRoom.instance != null)
			{
				return IncubatorRoom.instance;
			}

			IncubatorRoom.instance = new RoomType(
				ID,
				MODSTRINGS.ROOMS.TYPES.INCUBATORROOM.NAME,
				MODSTRINGS.ROOMS.TYPES.INCUBATORROOM.DESCRIPTION,
				MODSTRINGS.ROOMS.TYPES.INCUBATORROOM.TOOLTIP,
				MODSTRINGS.ROOMS.TYPES.INCUBATORROOM.EFFECT,
				Db.Get().RoomTypeCategories.Agricultural,
				IncubatorRoomConstraints.HAS_INCUBATOR,
				new RoomConstraints.Constraint[]
				{
					RoomConstraints.MINIMUM_SIZE_24,
					RoomConstraints.MAXIMUM_SIZE_120,
					RoomConstraints.DECORATIVE_ITEM_2,
					RoomConstraints.IS_BACKWALLED,
					RoomConstraints.NO_INDUSTRIAL_MACHINERY,
				},
				new RoomDetails.Detail[]
				{
					RoomDetails.SIZE,
					RoomDetails.BUILDING_COUNT
				},
				priority: 5,
				upgrade_paths: null,
				single_assignee: false,
				priority_building_use: false,
				effects: new string[]
		{

			IncubatorPlusEffects.IncubatorRoomBonusID,
			IncubatorPlusEffects.IncubatorWildnessDownID
		},
				sortKey: 13);

			return IncubatorRoom.instance;
		}
	}
}