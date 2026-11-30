using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References
{
	public static class BreachConfigBinarySerializer
	{
		public static void WriteBreachConfig(this IBinaryWriteStream stream0, BreachConfig value)
		{
		}

		public static bool TryReadBreachConfig(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out BreachConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
