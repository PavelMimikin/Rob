using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Container;

public class UnlockStateDescription : EnumItem
{
	private static readonly Enum<UnlockStateDescription> _enum;

	public static ReadOnlyEnum<UnlockStateDescription> Enum => null;

	public static UnlockStateDescription Locked { get; }

	public static UnlockStateDescription Unlocked { get; }

	private UnlockStateDescription(string id)
		: base(null, 0)
	{
	}
}
