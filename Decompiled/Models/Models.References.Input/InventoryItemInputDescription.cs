using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Input;

public class InventoryItemInputDescription : EnumItem
{
	private static readonly Enum<InventoryItemInputDescription> _enum;

	public static ReadOnlyEnum<InventoryItemInputDescription> Enum => null;

	public static InventoryItemInputDescription StartUse { get; }

	public static InventoryItemInputDescription StopUse { get; }

	private InventoryItemInputDescription(string id)
		: base(null, 0)
	{
	}
}
