using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class BattleUserTypeDescription : EnumItem
{
	private static readonly Enum<BattleUserTypeDescription> _enum;

	public static ReadOnlyEnum<BattleUserTypeDescription> Enum => null;

	public static BattleUserTypeDescription Player { get; }

	public static BattleUserTypeDescription Observer { get; }

	private BattleUserTypeDescription(string id)
		: base(null, 0)
	{
	}
}
