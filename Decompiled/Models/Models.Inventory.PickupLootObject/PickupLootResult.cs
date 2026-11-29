using Models.References.Inventory;
using Models.Utils.Collections.EventsSet;

namespace Models.Inventory.PickupLootObject;

public class PickupLootResult
{
	public int InventorySlot;

	public int PocketSlot;

	public EquipSlotDescription EquipSlotDescription;

	public IEventsSet<int> RefilledInventorySlots { get; }

	public IEventsSet<int> RefilledPockets { get; }

	public void Clear()
	{
	}
}
