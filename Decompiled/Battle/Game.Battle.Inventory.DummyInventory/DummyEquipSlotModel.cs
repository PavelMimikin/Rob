using Models.Models.DurabilityModel;
using Models.Models.EquipSlotModel;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory.DummyInventory;

public class DummyEquipSlotModel : IEquipSlotModel
{
	public EquipSlotDescription Description { get; }

	public IInventoryItemModel ItemModel { get; }

	public IDurabilityModel DurabilityModel { get; }

	public bool IsBroken => false;

	public DummyEquipSlotModel(EquipSlotDescription description)
	{
	}
}
