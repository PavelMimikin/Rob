using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Collection
{
	public static class CollectionRequiredItemBinarySerializer
	{
		public static void WriteCollectionRequiredItem(this IBinaryWriteStream stream0, CollectionRequiredItem value)
		{
		}

		public static bool TryReadCollectionRequiredItem(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CollectionRequiredItem value0)
		{
			value0 = default(CollectionRequiredItem);
			return false;
		}
	}
}
