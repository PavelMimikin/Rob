using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Battle;

namespace Models.References.WantedPoints
{
	public static class WantedPointsConfigBinarySerializer
	{
		public static void WriteWantedPointsConfig(this IBinaryWriteStream stream0, WantedPointsConfig value)
		{
		}

		public static bool TryReadWantedPointsConfig(this IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out WantedPointsConfig value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out Lazy<IReadOnlyDictionary<PlayerRoleDescription, int>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
