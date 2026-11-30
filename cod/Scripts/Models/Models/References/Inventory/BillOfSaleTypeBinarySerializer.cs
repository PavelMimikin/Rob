using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class BillOfSaleTypeBinarySerializer
	{
		public static void WriteBillOfSaleType(this IBinaryWriteStream stream, BillOfSaleType value)
		{
		}

		public static bool TryReadBillOfSaleType(this IBinaryReadStream stream, out BillOfSaleType value)
		{
			value = default(BillOfSaleType);
			return false;
		}
	}
}
