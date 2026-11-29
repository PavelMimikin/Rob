using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Clan;

public class ClanJoinTypeDescription : EnumItem
{
	private static readonly Enum<ClanJoinTypeDescription> _enum;

	public static ReadOnlyEnum<ClanJoinTypeDescription> Enum => null;

	public static ClanJoinTypeDescription Free { get; }

	public static ClanJoinTypeDescription Request { get; }

	public static ClanJoinTypeDescription Invite { get; }

	private ClanJoinTypeDescription(string id)
		: base(null, 0)
	{
	}
}
