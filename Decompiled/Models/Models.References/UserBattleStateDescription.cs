using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class UserBattleStateDescription : EnumItem
{
	private static readonly Enum<UserBattleStateDescription> _enum;

	public static ReadOnlyEnum<UserBattleStateDescription> Enum => null;

	public static UserBattleStateDescription Joining { get; }

	public static UserBattleStateDescription In { get; }

	private UserBattleStateDescription(string id)
		: base(null, 0)
	{
	}
}
