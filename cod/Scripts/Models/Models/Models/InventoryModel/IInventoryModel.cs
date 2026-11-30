using Models.Models.InventorySlotModel;
using Models.Models.InventorySlotsModel;
using Models.References.Inventory;

namespace Models.Models.InventoryModel
{
	public interface IInventoryModel
	{
		InventoryCellsSizeDescription Description { get; }

		int LinesCount { get; }

		int TakeOnlyLinesCount { get; }

		IInventorySlotsModel Slots { get; }

		bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel);
	}
}
