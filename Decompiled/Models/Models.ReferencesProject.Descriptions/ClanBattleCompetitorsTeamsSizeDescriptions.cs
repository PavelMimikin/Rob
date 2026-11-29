using Framework.Replication.Enum;
using Models.References.ClanBattle;

namespace Models.ReferencesProject.Descriptions;

public static class ClanBattleCompetitorsTeamsSizeDescriptions
{
	private static readonly Enum<ClanBattleCompetitorsTeamsSizeDescription> _enum;

	public static ReadOnlyEnum<ClanBattleCompetitorsTeamsSizeDescription> Enum => null;

	public static ClanBattleCompetitorsTeamsSizeDescription Team_3v3 { get; }

	public static ClanBattleCompetitorsTeamsSizeDescription Team_6v6 { get; }

	public static ClanBattleCompetitorsTeamsSizeDescription Team_12v12 { get; }

	private static ClanBattleCompetitorsTeamsSizeDescription New(string id, int attackersTeamCapacity, int defendersTeamCapacity)
	{
		return null;
	}
}
