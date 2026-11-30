using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Collection
{
	public static class CollectionTableUpgradeSlotDescriptionBinarySerializer
	{
		public static void WriteCollectionTableUpgradeSlotDescription(this IBinaryWriteStream stream0, CollectionTableUpgradeSlotDescription value)
		{
		}

		public static bool TryReadCollectionTableUpgradeSlotDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CollectionTableUpgradeSlotDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
