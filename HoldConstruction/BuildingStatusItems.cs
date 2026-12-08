// using System;
// using System.Runtime.CompilerServices;
// using Database;

// namespace HoldConstruction
// {
// 	public class BuildingStatusItems
// 	{
	
// 		public static BuildingStatusItems Get()
// 		{
// 			return BuildingStatusItems.instances.GetValue(Db.Get().BuildingStatusItems, (BuildingStatusItems si) => new BuildingStatusItems(si));
// 		}

// 		public BuildingStatusItems(BuildingStatusItems statusItems)
// 		{
// 			Debug.Log("Instantiating status items");
// 			this.ConstructionHeld = statusItems.Add(new StatusItem("ConstructionHeld", "MOD_HOLDCONSTRUCTION", "status_item_rocket_restricted", StatusItem.IconType.Custom, NotificationType.Neutral, false, OverlayModes.None.ID, true, 129022, null));
// 			this.DeconstructAndHold = statusItems.Add(new StatusItem("DeconstructAndHold", "MOD_HOLDCONSTRUCTION", "status_item_no_filter_set", StatusItem.IconType.Custom, NotificationType.Neutral, false, OverlayModes.None.ID, true, 129022, null));
// 		}

// 		private static ConditionalWeakTable<BuildingStatusItems, BuildingStatusItems> instances = new ConditionalWeakTable<BuildingStatusItems, BuildingStatusItems>();

// 		public StatusItem ConstructionHeld;

// 		public StatusItem DeconstructAndHold;
// 	}
// }


using System;
using System.Runtime.CompilerServices;
using Database;

namespace HoldConstruction
{
	public class BuildingStatusItems
	{
		// Mantém a tabela associando a classe do jogo à sua classe personalizada do mod
		private static ConditionalWeakTable<Database.BuildingStatusItems, BuildingStatusItems> instances = new ConditionalWeakTable<Database.BuildingStatusItems, BuildingStatusItems>();

		public StatusItem ConstructionHeld;
		public StatusItem DeconstructAndHold;

		public static BuildingStatusItems Get()
		{
			// Especifica explicitamente Database.BuildingStatusItems no delegate
			return BuildingStatusItems.instances.GetValue(Db.Get().BuildingStatusItems, (Database.BuildingStatusItems si) => new BuildingStatusItems(si));
		}

		// O argumento agora aponta corretamente para a classe nativa do Oxygen Not Included
		public BuildingStatusItems(Database.BuildingStatusItems statusItems)
		{
			Debug.Log("Instantiating status items");
			this.ConstructionHeld = statusItems.Add(new StatusItem("ConstructionHeld", "MOD_HOLDCONSTRUCTION", "status_item_rocket_restricted", StatusItem.IconType.Custom, NotificationType.Neutral, false, OverlayModes.None.ID, true, 129022, null));
			this.DeconstructAndHold = statusItems.Add(new StatusItem("DeconstructAndHold", "MOD_HOLDCONSTRUCTION", "status_item_no_filter_set", StatusItem.IconType.Custom, NotificationType.Neutral, false, OverlayModes.None.ID, true, 129022, null));
		}
	}
}
