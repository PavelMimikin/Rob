using Models.Models.DurabilityModel;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Models.Models.EquipSlotModel
{
	public interface IEquipSlotModel
	{
		EquipSlotDescription Description { get; }

		IInventoryItemModel ItemModel { get; }

		IDurabilityModel DurabilityModel { get; }

		bool IsBroken { get; }
	}
}
