using Framework.Core.BinaryStream;

namespace Models.References.HoldingCell
{
	public static class HoldingCellConfigBinarySerializer
	{
		public static void WriteHoldingCellConfig(this IBinaryWriteStream stream0, HoldingCellConfig value)
		{
		}

		public static bool TryReadHoldingCellConfig(this IBinaryReadStream stream0, out HoldingCellConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
