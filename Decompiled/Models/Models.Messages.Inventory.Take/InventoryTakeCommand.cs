using Models.References;
using Models.References.Inventory;

namespace Models.Messages.Inventory.Take;

public class InventoryTakeCommand
{
	public int EntityIdIndex { get; }

	public InventoryTakeCommandTypeDescription Type { get; }

	public InventorySlotDescription FromSlot { get; }

	public int ToSlotIndex { get; }

	public int Count { get; }

	public InventoryTakeCommand(int entityIdIndex, InventoryTakeCommandTypeDescription type, InventorySlotDescription fromSlot, int toSlotIndex, int count)
	{
	}
}
