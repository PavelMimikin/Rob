using Framework.Core.BinaryStream;

namespace Models.Physics.Shapes.Data.Hull
{
	public static class HullShapeDataBinarySerializer
	{
		public static void WriteHullShapeData(this IBinaryWriteStream stream0, HullShapeData value)
		{
		}

		public static bool TryReadHullShapeData(this IBinaryReadStream stream0, out HullShapeData value0)
		{
			value0 = default(HullShapeData);
			return false;
		}
	}
}
