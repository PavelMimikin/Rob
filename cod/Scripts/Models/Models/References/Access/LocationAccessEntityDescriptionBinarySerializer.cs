using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Access
{
	public static class LocationAccessEntityDescriptionBinarySerializer
	{
		public static void WriteLocationAccessEntityDescription(this IBinaryWriteStream stream0, LocationAccessEntityDescription value)
		{
		}

		public static bool TryReadLocationAccessEntityDescription(this IBinaryReadStream stream0, ReadOnlyEnum<AccessEntityDescription> AccessEntityDescriptionEnum, out LocationAccessEntityDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
