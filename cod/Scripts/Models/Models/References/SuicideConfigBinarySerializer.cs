using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References
{
	public static class SuicideConfigBinarySerializer
	{
		public static void WriteSuicideConfig(this IBinaryWriteStream stream0, SuicideConfig value)
		{
		}

		public static bool TryReadSuicideConfig(this IBinaryReadStream stream0, ReadOnlyEnum<UserTargetBattleDescription> UserTargetBattleDescriptionEnum, out SuicideConfig value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<UserTargetBattleDescription> UserTargetBattleDescriptionEnum, out Lazy<IReadOnlyList<UserTargetBattleDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
