using Framework.Core.BinaryStream;

namespace Models.References.Battle
{
	public static class BattleWorldConfigBinarySerializer
	{
		public static void WriteBattleWorldConfig(this IBinaryWriteStream stream0, BattleWorldConfig value)
		{
		}

		public static bool TryReadBattleWorldConfig(this IBinaryReadStream stream0, out BattleWorldConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
