using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Location;

namespace Models.References.ClanBattle
{
	public static class ClanBattleConfigBinarySerializer
	{
		public static void WriteClanBattleConfig(this IBinaryWriteStream stream0, ClanBattleConfig value)
		{
		}

		public static bool TryReadClanBattleConfig(this IBinaryReadStream stream0, ReadOnlyEnum<ClanBattleTierDescription> ClanBattleTierDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, out ClanBattleConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
