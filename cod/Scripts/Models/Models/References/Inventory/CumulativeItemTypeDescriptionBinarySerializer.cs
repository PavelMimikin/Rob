using Framework.Core.BinaryStream;

namespace Models.References.Inventory
{
	public static class CumulativeItemTypeDescriptionBinarySerializer
	{
		public static void WriteCumulativeItemTypeDescription(this IBinaryWriteStream stream0, CumulativeItemTypeDescription value)
		{
		}

		public static bool TryReadCumulativeItemTypeDescription(this IBinaryReadStream stream0, out CumulativeItemTypeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
