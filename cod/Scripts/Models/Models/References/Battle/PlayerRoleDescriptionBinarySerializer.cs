using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Battle
{
	public static class PlayerRoleDescriptionBinarySerializer
	{
		public static void WritePlayerRoleDescription(this IBinaryWriteStream stream0, PlayerRoleDescription value)
		{
		}

		public static bool TryReadPlayerRoleDescription(this IBinaryReadStream stream0, ReadOnlyEnum<UserTargetBattleDescription> UserTargetBattleDescriptionEnum, out PlayerRoleDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
