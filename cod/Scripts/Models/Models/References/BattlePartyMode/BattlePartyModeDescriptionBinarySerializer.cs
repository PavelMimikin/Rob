using Framework.Core.BinaryStream;

namespace Models.References.BattlePartyMode
{
	public static class BattlePartyModeDescriptionBinarySerializer
	{
		public static void WriteBattlePartyModeDescription(this IBinaryWriteStream stream0, BattlePartyModeDescription value)
		{
		}

		public static bool TryReadBattlePartyModeDescription(this IBinaryReadStream stream0, out BattlePartyModeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
