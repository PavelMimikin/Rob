using Framework.Core.BinaryStream;

namespace Models.Physics.Shapes.Data.Hull
{
	public static class HullHalfEdgeDataBinarySerializer
	{
		public static void WriteHullHalfEdgeData(this IBinaryWriteStream stream0, HullHalfEdgeData value)
		{
		}

		public static bool TryReadHullHalfEdgeData(this IBinaryReadStream stream0, out HullHalfEdgeData value0)
		{
			value0 = default(HullHalfEdgeData);
			return false;
		}
	}
}
