using Models.Models.InventoryItemModel;
using Models.Models.InventoryStackModel;
using Models.Models.PocketSlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.DummyInventory;

public class DummyPocketSlotModel : IPocketSlotModel
{
	public PocketSlotDescription Description { get; }

	public IInventoryItemModel ItemModel { get; }

	public IInventoryStackModel StackModel { get; }

	public DummyPocketSlotModel(PocketSlotDescription description)
	{
	}

	public void Set(InventoryItemDescription item, int count)
	{
	}

	public void Unset()
	{
	}
}
