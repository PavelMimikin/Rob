using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class TripodDescriptionBinarySerializer
	{
		public static void WriteTripodDescription(this IBinaryWriteStream stream0, TripodDescription value)
		{
		}

		public static bool TryReadTripodDescription(this IBinaryReadStream stream0, out TripodDescription value0)
		{
			value0 = default(TripodDescription);
			return false;
		}
	}
}
