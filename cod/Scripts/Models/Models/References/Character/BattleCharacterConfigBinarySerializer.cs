using Framework.Core.BinaryStream;

namespace Models.References.Character
{
	public static class BattleCharacterConfigBinarySerializer
	{
		public static void WriteBattleCharacterConfig(this IBinaryWriteStream stream0, BattleCharacterConfig value)
		{
		}

		public static bool TryReadBattleCharacterConfig(this IBinaryReadStream stream0, out BattleCharacterConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
