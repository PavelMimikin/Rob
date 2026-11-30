using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.VigilantNpc
{
	public static class LocationVigilantNpcDescriptionBinarySerializer
	{
		public static void WriteLocationVigilantNpcDescription(this IBinaryWriteStream stream0, LocationVigilantNpcDescription value)
		{
		}

		public static bool TryReadLocationVigilantNpcDescription(this IBinaryReadStream stream0, ReadOnlyEnum<VigilantNpcDescription> VigilantNpcDescriptionEnum, out LocationVigilantNpcDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
