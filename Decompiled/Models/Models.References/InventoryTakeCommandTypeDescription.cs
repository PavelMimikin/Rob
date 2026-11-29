using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References;

public class InventoryTakeCommandTypeDescription : EnumItem
{
	private static readonly Enum<InventoryTakeCommandTypeDescription> _enum;

	public static ReadOnlyEnum<InventoryTakeCommandTypeDescription> Enum => null;

	public static InventoryTakeCommandTypeDescription Inventory { get; }

	public static InventoryTakeCommandTypeDescription Equip { get; }

	public static InventoryTakeCommandTypeDescription Pocket { get; }

	private InventoryTakeCommandTypeDescription(string id)
		: base(null, 0)
	{
	}
}
