using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CryptoFarm
{
	public static class CryptoWorkbenchConfigBinarySerializer
	{
		public static void WriteCryptoWorkbenchConfig(this IBinaryWriteStream stream0, CryptoWorkbenchConfig value)
		{
		}

		public static bool TryReadCryptoWorkbenchConfig(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CryptoWorkbenchConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
