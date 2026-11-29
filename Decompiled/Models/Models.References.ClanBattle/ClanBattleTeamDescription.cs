using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.ClanBattle;

public class ClanBattleTeamDescription : EnumItem
{
	private static readonly Enum<ClanBattleTeamDescription> _enum;

	public static ReadOnlyEnum<ClanBattleTeamDescription> Enum => null;

	public static ClanBattleTeamDescription Attacker { get; }

	public static ClanBattleTeamDescription Defender { get; }

	private ClanBattleTeamDescription(string id)
		: base(null, 0)
	{
	}

	public static ClanBattleTeamDescription GetOtherTeam(ClanBattleTeamDescription team)
	{
		return null;
	}
}
