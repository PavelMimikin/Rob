using Framework.Core.BinaryStream;

namespace Models.References.HoldingCell
{
	public static class HoldingCellEntityDescriptionBinarySerializer
	{
		public static void WriteHoldingCellEntityDescription(this IBinaryWriteStream stream0, HoldingCellEntityDescription value)
		{
		}

		public static bool TryReadHoldingCellEntityDescription(this IBinaryReadStream stream0, out HoldingCellEntityDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
