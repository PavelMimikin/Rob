using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory;

public class ItemActionTypeDescription : EnumItem
{
	private static readonly Enum<ItemActionTypeDescription> _enum;

	public static ReadOnlyEnum<ItemActionTypeDescription> Enum => null;

	public bool IsUseAction => false;

	public bool IsThrowAction => false;

	public static ItemActionTypeDescription Use { get; }

	public static ItemActionTypeDescription UseAutoRepeat { get; }

	public static ItemActionTypeDescription ThrowHold { get; }

	public static ItemActionTypeDescription Throw { get; }

	public static ItemActionTypeDescription ResetThrow { get; }

	private ItemActionTypeDescription(string id)
		: base(null, 0)
	{
	}
}
