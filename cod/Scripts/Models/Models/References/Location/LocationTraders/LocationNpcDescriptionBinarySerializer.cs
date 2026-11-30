using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Trader;
using Models.References.VigilantNpc;

namespace Models.References.Location.LocationTraders
{
	public static class LocationNpcDescriptionBinarySerializer
	{
		public static void WriteLocationNpcDescription(this IBinaryWriteStream stream0, LocationNpcDescription value)
		{
		}

		public static bool TryReadLocationNpcDescription(this IBinaryReadStream stream0, ReadOnlyEnum<NPCDescription> NPCDescriptionEnum, ReadOnlyEnum<TraderInventoryDescription> TraderInventoryDescriptionEnum, ReadOnlyEnum<VigilantNpcDescription> VigilantNpcDescriptionEnum, out LocationNpcDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
