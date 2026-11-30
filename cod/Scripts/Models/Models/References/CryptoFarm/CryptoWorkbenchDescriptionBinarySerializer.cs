using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.CryptoFarm
{
	public static class CryptoWorkbenchDescriptionBinarySerializer
	{
		public static void WriteCryptoWorkbenchDescription(this IBinaryWriteStream stream0, CryptoWorkbenchDescription value)
		{
		}

		public static bool TryReadCryptoWorkbenchDescription(this IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CryptoWorkbenchDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
