using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Clan;

public class ClanEnterTypeDescription : EnumItem
{
	private static readonly Enum<ClanEnterTypeDescription> _enum;

	public static ReadOnlyEnum<ClanEnterTypeDescription> Enum => null;

	public static ClanEnterTypeDescription Open { get; }

	public static ClanEnterTypeDescription Close { get; }

	public static ClanEnterTypeDescription Request { get; }

	private ClanEnterTypeDescription(string id)
		: base(null, 0)
	{
	}
}
