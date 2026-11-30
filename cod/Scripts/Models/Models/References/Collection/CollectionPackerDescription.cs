using Models.References.Inventory;

namespace Models.References.Collection
{
	public static class CollectionPackerDescription
	{
		public static bool TryGetItemInfoBySlot(CollectionDescription collectionDescription, CollectionItemSlotDescription itemSlotDescription, out InventoryItemDescription inventoryItemDescription, out int count)
		{
			inventoryItemDescription = null;
			count = default(int);
			return false;
		}
	}
}
