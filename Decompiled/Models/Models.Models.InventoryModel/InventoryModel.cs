using Models.Data;
using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.References.Inventory;

namespace Models.Models.InventoryModel;

public abstract class InventoryModel : IInventoryModel
{
	public InventoryCellsSizeDescription Description { get; }

	public IInventorySlotsModel Slots { get; }

	public abstract int LinesCount { get; }

	public virtual int TakeOnlyLinesCount => 0;

	protected InventoryModel(InventoryData data, InventoryCellsSizeDescription inventoryCellsSizeDescription)
	{
	}

	public bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel)
	{
		slotModel = null;
		return false;
	}
}
