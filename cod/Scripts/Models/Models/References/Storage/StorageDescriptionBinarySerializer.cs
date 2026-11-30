using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Storage
{
	public static class StorageDescriptionBinarySerializer
	{
		public static void WriteStorageDescription(this IBinaryWriteStream stream0, StorageDescription value)
		{
		}

		public static bool TryReadStorageDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out StorageDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
