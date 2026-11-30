using Framework.Core.BinaryStream;

namespace Models.References.Character
{
	public static class BattleCharacterAnimatorConfigBinarySerializer
	{
		public static void WriteBattleCharacterAnimatorConfig(this IBinaryWriteStream stream0, BattleCharacterAnimatorConfig value)
		{
		}

		public static bool TryReadBattleCharacterAnimatorConfig(this IBinaryReadStream stream0, out BattleCharacterAnimatorConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
