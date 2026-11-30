using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.RobberAuthority
{
	public static class RobberAuthorityLevelDescriptionBinarySerializer
	{
		public static void WriteRobberAuthorityLevelDescription(this IBinaryWriteStream stream0, RobberAuthorityLevelDescription value)
		{
		}

		public static bool TryReadRobberAuthorityLevelDescription(this IBinaryReadStream stream0, ReadOnlyEnum<RobberAuthorityLevelDescription> RobberAuthorityLevelDescriptionEnum, out RobberAuthorityLevelDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
