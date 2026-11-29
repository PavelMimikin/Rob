using Models.Data;
using Models.Models.DurabilityModel;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Models.Models.EquipSlotModel;

public class EquipSlotModel : IEquipSlotModel
{
	public EquipSlotDescription Description { get; }

	public IInventoryItemModel ItemModel { get; }

	public IDurabilityModel DurabilityModel { get; }

	public bool IsBroken => false;

	public EquipSlotModel(EquipSlotData data, EquipSlotDescription description)
	{
	}
}
