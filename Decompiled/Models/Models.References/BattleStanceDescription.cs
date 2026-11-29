using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class BattleStanceDescription : EnumItem
{
	private static readonly Enum<BattleStanceDescription> _enum;

	public static ReadOnlyEnum<BattleStanceDescription> Enum => null;

	public static BattleStanceDescription Disabled { get; }

	public static BattleStanceDescription Weapon { get; }

	public static BattleStanceDescription Boxing { get; }

	private BattleStanceDescription(string id)
		: base(null, 0)
	{
	}
}
