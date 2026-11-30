using Framework.Core.BinaryStream;

namespace Models.References.PointOfInterest
{
	public static class PointOfInterestConfigBinarySerializer
	{
		public static void WritePointOfInterestConfig(this IBinaryWriteStream stream0, PointOfInterestConfig value)
		{
		}

		public static bool TryReadPointOfInterestConfig(this IBinaryReadStream stream0, out PointOfInterestConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
