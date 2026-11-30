using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.BattlePartyMode;

namespace Models.References
{
	public static class BattleSettingsConfigBinarySerializer
	{
		public static void WriteBattleSettingsConfig(this IBinaryWriteStream stream0, BattleSettingsConfig value)
		{
		}

		public static bool TryReadBattleSettingsConfig(this IBinaryReadStream stream0, ReadOnlyEnum<BattlePartyFilterDescription> BattlePartyFilterDescriptionEnum, ReadOnlyEnum<BattleSettingsDescription> BattleSettingsDescriptionEnum, out BattleSettingsConfig value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<BattlePartyFilterDescription> BattlePartyFilterDescriptionEnum, ReadOnlyEnum<BattleSettingsDescription> BattleSettingsDescriptionEnum, out Lazy<IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
