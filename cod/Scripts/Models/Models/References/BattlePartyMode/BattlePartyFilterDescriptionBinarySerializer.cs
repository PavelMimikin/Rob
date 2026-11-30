using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.BattlePartyMode
{
	public static class BattlePartyFilterDescriptionBinarySerializer
	{
		public static void WriteBattlePartyFilterDescription(this IBinaryWriteStream stream0, BattlePartyFilterDescription value)
		{
		}

		public static bool TryReadBattlePartyFilterDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BattlePartyModeDescription> BattlePartyModeDescriptionEnum, out BattlePartyFilterDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
