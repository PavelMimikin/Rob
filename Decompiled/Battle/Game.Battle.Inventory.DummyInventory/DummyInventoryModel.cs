using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.DummyInventory;

public class DummyInventoryModel : IInventoryModel
{
	public InventoryCellsSizeDescription Description { get; private set; }

	public int LinesCount { get; set; }

	public int TakeOnlyLinesCount => 0;

	public IInventorySlotsModel Slots { get; }

	public GroupsInventoryItemsModel Groups { get; }

	public bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel)
	{
		slotModel = null;
		return false;
	}

	public void Set(IInventoryModel inventory)
	{
	}
}
