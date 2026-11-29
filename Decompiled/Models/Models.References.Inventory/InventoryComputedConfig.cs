using Framework.Replication.Enum;
using Models.Models;

namespace Models.References.Inventory;

public class InventoryComputedConfig
{
	public ReadOnlyEnum<InventorySlotDescription> ServerLargestInventorySlots { get; }

	public int MaxInventoryLineCount { get; }

	public InventoryComputedConfig(global::Models.Models.References references)
	{
	}
}
