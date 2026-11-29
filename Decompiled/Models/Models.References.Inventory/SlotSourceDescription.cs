using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory;

public class SlotSourceDescription : EnumItem
{
	private static readonly Enum<SlotSourceDescription> _enum;

	public static ReadOnlyEnum<SlotSourceDescription> Enum => null;

	public static SlotSourceDescription Inventory { get; }

	public static SlotSourceDescription Equip { get; }

	public static SlotSourceDescription Pocket { get; }

	public static SlotSourceDescription ExternalInventory { get; }

	private SlotSourceDescription(string id)
		: base(null, 0)
	{
	}
}
