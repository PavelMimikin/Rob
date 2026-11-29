using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Clan;

public class ClanLeavingReasonDescription : EnumItem
{
	private static readonly Enum<ClanLeavingReasonDescription> _enum;

	public static ReadOnlyEnum<ClanLeavingReasonDescription> Enum => null;

	public static ClanLeavingReasonDescription Request { get; }

	public static ClanLeavingReasonDescription Kicked { get; }

	private ClanLeavingReasonDescription(string id)
		: base(null, 0)
	{
	}
}
