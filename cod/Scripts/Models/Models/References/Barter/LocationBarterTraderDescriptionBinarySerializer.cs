using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Barter
{
	public static class LocationBarterTraderDescriptionBinarySerializer
	{
		public static void WriteLocationBarterTraderDescription(this IBinaryWriteStream stream0, LocationBarterTraderDescription value)
		{
		}

		public static bool TryReadLocationBarterTraderDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BarterTraderDescription> BarterTraderDescriptionEnum, out LocationBarterTraderDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
