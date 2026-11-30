using Framework.Core.BinaryStream;

namespace Models.References.Location
{
	public static class LocationSpatialDescriptionBinarySerializer
	{
		public static void WriteLocationSpatialDescription(this IBinaryWriteStream stream0, LocationSpatialDescription value)
		{
		}

		public static bool TryReadLocationSpatialDescription(this IBinaryReadStream stream0, out LocationSpatialDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
