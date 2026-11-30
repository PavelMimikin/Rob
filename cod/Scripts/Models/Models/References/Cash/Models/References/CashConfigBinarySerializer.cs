using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Cash.Models.References
{
	public static class CashConfigBinarySerializer
	{
		public static void WriteCashConfig(this IBinaryWriteStream stream0, CashConfig value)
		{
		}

		public static bool TryReadCashConfig(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CashConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
