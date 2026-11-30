using Framework.Core.BinaryStream;

namespace Models.References
{
	public static class BattleDistancesConfigBinarySerializer
	{
		public static void WriteBattleDistancesConfig(this IBinaryWriteStream stream0, BattleDistancesConfig value)
		{
		}

		public static bool TryReadBattleDistancesConfig(this IBinaryReadStream stream0, out BattleDistancesConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
