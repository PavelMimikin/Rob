using Framework.Core.BinaryStream;

namespace Models.Physics.Shapes.Data.Common
{
	public static class PlaneDataBinarySerializer
	{
		public static void WritePlaneData(this IBinaryWriteStream stream0, PlaneData value)
		{
		}

		public static bool TryReadPlaneData(this IBinaryReadStream stream0, out PlaneData value0)
		{
			value0 = default(PlaneData);
			return false;
		}
	}
}
