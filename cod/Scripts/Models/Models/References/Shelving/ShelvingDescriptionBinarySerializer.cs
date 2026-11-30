using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Shelving
{
	public static class ShelvingDescriptionBinarySerializer
	{
		public static void WriteShelvingDescription(this IBinaryWriteStream stream0, ShelvingDescription value)
		{
		}

		public static bool TryReadShelvingDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out ShelvingDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
