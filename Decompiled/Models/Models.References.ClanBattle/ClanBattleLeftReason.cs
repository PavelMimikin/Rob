using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.ClanBattle;

public class ClanBattleLeftReason : EnumItem
{
	private static readonly Enum<ClanBattleLeftReason> _enum;

	public static ReadOnlyEnum<ClanBattleLeftReason> Enum => null;

	public static ClanBattleLeftReason Dead { get; }

	public static ClanBattleLeftReason Flee { get; }

	private ClanBattleLeftReason(string id)
		: base(null, 0)
	{
	}
}
