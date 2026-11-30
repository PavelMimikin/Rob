using Models.Models.GatherSettlementCollections;
using Models.Models.InventoryItemModel;
using Models.References.Collection;

namespace Game.Battle.Inventory
{
	public static class InventoryCollectionRules
	{
		public static bool GetIsItemRequiredForCollection(IInventoryItemModel itemModel, GatherSettlementCollectionsModel gatherSettlementCollectionsModel, CollectionTableSlotDescription collectionTableSlot)
		{
			return false;
		}
	}
}
