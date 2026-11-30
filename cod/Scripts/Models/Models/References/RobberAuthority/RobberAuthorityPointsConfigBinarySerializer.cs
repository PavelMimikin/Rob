using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Battle;

namespace Models.References.RobberAuthority
{
	public static class RobberAuthorityPointsConfigBinarySerializer
	{
		public static void WriteRobberAuthorityPointsConfig(this IBinaryWriteStream stream0, RobberAuthorityPointsConfig value)
		{
		}

		public static bool TryReadRobberAuthorityPointsConfig(this IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, ReadOnlyEnum<RobberAuthorityLevelDescription> RobberAuthorityLevelDescriptionEnum, out RobberAuthorityPointsConfig value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<RobberAuthorityLevelDescription> RobberAuthorityLevelDescriptionEnum, out Lazy<IReadOnlyDictionary<int, RobberAuthorityLevelDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
