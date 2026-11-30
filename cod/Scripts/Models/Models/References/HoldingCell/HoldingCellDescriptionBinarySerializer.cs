using Framework.Core.BinaryStream;

namespace Models.References.HoldingCell
{
	public static class HoldingCellDescriptionBinarySerializer
	{
		public static void WriteHoldingCellDescription(this IBinaryWriteStream stream0, HoldingCellDescription value)
		{
		}

		public static bool TryReadHoldingCellDescription(this IBinaryReadStream stream0, out HoldingCellDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
