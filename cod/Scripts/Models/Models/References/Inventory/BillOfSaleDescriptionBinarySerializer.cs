using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Realm;

namespace Models.References.Inventory
{
	public static class BillOfSaleDescriptionBinarySerializer
	{
		public static void WriteBillOfSaleDescription(this IBinaryWriteStream stream0, BillOfSaleDescription value)
		{
		}

		public static bool TryReadBillOfSaleDescription(this IBinaryReadStream stream0, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out BillOfSaleDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
