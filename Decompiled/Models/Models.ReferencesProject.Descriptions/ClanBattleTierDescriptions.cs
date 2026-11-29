using Framework.Replication.Enum;
using Models.References.ClanBattle;
using Models.ReferencesProject.Descriptions.ClanBattle;

namespace Models.ReferencesProject.Descriptions;

public static class ClanBattleTierDescriptions
{
	private static readonly Enum<ClanBattleTierDescription> _enum;

	private static readonly ClanBattleTiersPhaseTimesPreset TiersPhaseTimesPreset;

	public static ReadOnlyEnum<ClanBattleTierDescription> Enum => null;

	public static ClanBattleTierDescription Tier1 { get; }

	public static ClanBattleTierDescription Tier2 { get; }

	public static ClanBattleTierDescription Tier3 { get; }

	private static ClanBattleTierDescription New(string id, ClanBattleCompetitorsTeamsSizeDescription teamsSize, ClanBattlePhaseTimesConfig phaseTimesConfig)
	{
		return null;
	}
}
