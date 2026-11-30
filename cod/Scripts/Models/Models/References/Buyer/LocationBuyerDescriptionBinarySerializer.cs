using Framework.Core.BinaryStream;

namespace Models.References.Buyer
{
	public static class LocationBuyerDescriptionBinarySerializer
	{
		public static void WriteLocationBuyerDescription(this IBinaryWriteStream stream0, LocationBuyerDescription value)
		{
		}

		public static bool TryReadLocationBuyerDescription(this IBinaryReadStream stream0, out LocationBuyerDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
