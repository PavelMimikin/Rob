using Models.Data;
using Models.Models.AmmoModel;
using Models.Models.CumulativePointsModel;
using Models.Models.DurabilityModel;
using Models.Models.InventoryItemModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventoryStackModel;
using Models.References.Inventory;

namespace Game.Battle.CollectionDialog;

public class CollectionInventorySlotModel : IInventorySlotModel
{
	public InventorySlotDescription Description { get; }

	public IInventoryItemModel ItemModel { get; }

	public IInventoryStackModel StackModel { get; }

	public IAmmoModel AmmoModel { get; }

	public IDurabilityModel DurabilityModel { get; }

	public ICumulativePointsModel CumulativePointsModel { get; }

	public CollectionInventoryStackModel CollectionStackModel { get; }

	public CollectionInventorySlotModel(InventorySlotData data, InventorySlotDescription description)
	{
	}

	public void Set(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints)
	{
	}

	public void Unset()
	{
	}
}
