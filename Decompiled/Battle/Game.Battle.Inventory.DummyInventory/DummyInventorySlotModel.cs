using Models.Models.AmmoModel;
using Models.Models.CumulativePointsModel;
using Models.Models.DurabilityModel;
using Models.Models.InventoryItemModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventoryStackModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.DummyInventory;

public class DummyInventorySlotModel : IInventorySlotModel
{
	public InventorySlotDescription Description { get; }

	public IInventoryItemModel ItemModel { get; }

	public IInventoryStackModel StackModel { get; }

	public IAmmoModel AmmoModel { get; }

	public IDurabilityModel DurabilityModel { get; }

	public ICumulativePointsModel CumulativePointsModel { get; }

	public DummyInventorySlotModel(InventorySlotDescription description)
	{
	}

	public void Set(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints)
	{
	}

	public void Unset()
	{
	}
}
