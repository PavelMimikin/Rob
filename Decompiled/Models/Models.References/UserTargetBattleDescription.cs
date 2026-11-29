using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class UserTargetBattleDescription : EnumItem
{
	private static readonly Enum<UserTargetBattleDescription> _enum;

	public static ReadOnlyEnum<UserTargetBattleDescription> Enum => null;

	public bool IsHub => false;

	public bool IsSelfSettlement => false;

	public static UserTargetBattleDescription Hub { get; }

	public static UserTargetBattleDescription SelfSettlement { get; }

	private UserTargetBattleDescription(string id)
		: base(null, 0)
	{
	}
}
