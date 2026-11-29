using Models.Data;
using Models.Models.InventoryItemModel;
using Models.Models.InventoryStackModel;
using Models.References.Inventory;

namespace Models.Models.PocketSlotModel;

public class PocketSlotModel : IPocketSlotModel
{
	public PocketSlotDescription Description { get; }

	public IInventoryItemModel ItemModel { get; }

	public IInventoryStackModel StackModel { get; }

	public PocketSlotModel(PocketSlotData data, PocketSlotDescription description)
	{
	}

	public void Set(InventoryItemDescription item, int count)
	{
	}

	public void Unset()
	{
	}
}
