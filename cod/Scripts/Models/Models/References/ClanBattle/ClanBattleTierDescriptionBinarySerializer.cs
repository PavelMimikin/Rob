using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.ClanBattle
{
	public static class ClanBattleTierDescriptionBinarySerializer
	{
		public static void WriteClanBattleTierDescription(this IBinaryWriteStream stream0, ClanBattleTierDescription value)
		{
		}

		public static bool TryReadClanBattleTierDescription(this IBinaryReadStream stream0, ReadOnlyEnum<ClanBattleCompetitorsTeamsSizeDescription> ClanBattleCompetitorsTeamsSizeDescriptionEnum, out ClanBattleTierDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
