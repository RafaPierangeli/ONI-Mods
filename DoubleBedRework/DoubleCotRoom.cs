using System;

namespace DoubleBed
{
	internal static class DoubleCotRoom
	{
		public const string ID = "DoubleCotRoom";
		private static RoomType instance;

		public static RoomType Get()
		{
			if (DoubleCotRoom.instance != null)
			{
				return DoubleCotRoom.instance;
			}

			DoubleCotRoom.instance = new RoomType(
				ID,
				STRINGS.ROOMS.TYPES.DOUBLECOTROOM.NAME,
				STRINGS.ROOMS.TYPES.DOUBLECOTROOM.DESCRIPTION,
				STRINGS.ROOMS.TYPES.DOUBLECOTROOM.TOOLTIP,
				STRINGS.ROOMS.TYPES.DOUBLECOTROOM.EFFECT,
				Db.Get().RoomTypeCategories.Sleep,
				DoubleCotConstraints.HAS_DOUBLE_COT,
				new RoomConstraints.Constraint[]
				{
					DoubleCotConstraints.ONLY_DOUBLE_COTS,
					RoomConstraints.MINIMUM_SIZE_24,
					RoomConstraints.MAXIMUM_SIZE_120,
					DoubleCotConstraints.CeilingHeight(5),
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

			DoubleCotEffects.MORALE_ID,
	        DoubleCotEffects.STAMINA_ID
		},
				sortKey: 4);

			return DoubleCotRoom.instance;
		}
	}
}