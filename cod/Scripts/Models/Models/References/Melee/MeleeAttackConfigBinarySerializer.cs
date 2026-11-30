using Framework.Core.BinaryStream;

namespace Models.References.Melee
{
	public static class MeleeAttackConfigBinarySerializer
	{
		public static void WriteMeleeAttackConfig(this IBinaryWriteStream stream0, MeleeAttackConfig value)
		{
		}

		public static bool TryReadMeleeAttackConfig(this IBinaryReadStream stream0, out MeleeAttackConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
