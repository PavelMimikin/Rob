using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Collection
{
	public static class CollectionTableDescriptionBinarySerializer
	{
		public static void WriteCollectionTableDescription(this IBinaryWriteStream stream0, CollectionTableDescription value)
		{
		}

		public static bool TryReadCollectionTableDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CollectionTableDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
