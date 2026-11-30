using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Safe
{
	public static class UnlockSafeDoorConfigBinarySerializer
	{
		public static void WriteUnlockSafeDoorConfig(this IBinaryWriteStream stream0, UnlockSafeDoorConfig value)
		{
		}

		public static bool TryReadUnlockSafeDoorConfig(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out UnlockSafeDoorConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
