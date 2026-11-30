using Framework.Core.BinaryStream;

namespace Models.References.Location
{
	public static class LocationEnterPointBinarySerializer
	{
		public static void WriteLocationEnterPoint(this IBinaryWriteStream stream0, LocationEnterPoint value)
		{
		}

		public static bool TryReadLocationEnterPoint(this IBinaryReadStream stream0, out LocationEnterPoint value0)
		{
			value0 = null;
			return false;
		}
	}
}
