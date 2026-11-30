using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Battle;
using Models.References.Location;

namespace Models.References
{
	public static class BattleSettingsDescriptionBinarySerializer
	{
		public static void WriteBattleSettingsDescription(this IBinaryWriteStream stream0, BattleSettingsDescription value)
		{
		}

		public static bool TryReadBattleSettingsDescription(this IBinaryReadStream stream0, ReadOnlyEnum<LocationCharacterSlotsDescription> LocationCharacterSlotsDescriptionEnum, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out BattleSettingsDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
