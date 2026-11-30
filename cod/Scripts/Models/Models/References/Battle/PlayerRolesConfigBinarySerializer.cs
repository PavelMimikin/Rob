using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Battle
{
	public static class PlayerRolesConfigBinarySerializer
	{
		public static void WritePlayerRolesConfig(this IBinaryWriteStream stream0, PlayerRolesConfig value)
		{
		}

		public static bool TryReadPlayerRolesConfig(this IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out PlayerRolesConfig value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out Lazy<IReadOnlyDictionary<PlayerRoleDescription, HashSet<PlayerRoleDescription>>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out Lazy<IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
