using Framework.Core.BinaryStream;

namespace Models.References.PointOfInterest
{
	public static class PointOfInterestDescriptionBinarySerializer
	{
		public static void WritePointOfInterestDescription(this IBinaryWriteStream stream0, PointOfInterestDescription value)
		{
		}

		public static bool TryReadPointOfInterestDescription(this IBinaryReadStream stream0, out PointOfInterestDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
