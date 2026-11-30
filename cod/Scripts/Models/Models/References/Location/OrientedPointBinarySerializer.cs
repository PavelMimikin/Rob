using Framework.Core.BinaryStream;

namespace Models.References.Location
{
	public static class OrientedPointBinarySerializer
	{
		public static void WriteOrientedPoint(this IBinaryWriteStream stream0, OrientedPoint value)
		{
		}

		public static bool TryReadOrientedPoint(this IBinaryReadStream stream0, out OrientedPoint value0)
		{
			value0 = null;
			return false;
		}
	}
}
