using Framework.Core.BinaryStream;

namespace Models.Physics.Shapes.Data.Hull
{
	public static class HullFaceDataBinarySerializer
	{
		public static void WriteHullFaceData(this IBinaryWriteStream stream0, HullFaceData value)
		{
		}

		public static bool TryReadHullFaceData(this IBinaryReadStream stream0, out HullFaceData value0)
		{
			value0 = default(HullFaceData);
			return false;
		}
	}
}
