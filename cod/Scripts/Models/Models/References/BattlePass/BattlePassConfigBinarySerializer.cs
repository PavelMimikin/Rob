using Framework.Core.BinaryStream;

namespace Models.References.BattlePass
{
	public static class BattlePassConfigBinarySerializer
	{
		public static void WriteBattlePassConfig(this IBinaryWriteStream stream0, BattlePassConfig value)
		{
		}

		public static bool TryReadBattlePassConfig(this IBinaryReadStream stream0, out BattlePassConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
