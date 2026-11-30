using Models.Inventory.PickupLootObject;
using Models.Models.EquipSlotsModel;
using Models.References.Inventory;

namespace Models.Utils.Extensions
{
	public static class EquipExtensions
	{
		public static bool ValidateItem(this EquipSlotDescription equipSlot, InventoryItemDescription item)
		{
			return false;
		}

		public static bool TryFindEquipSlot(this IEquipSlotsModel equipSlotsModel, InventoryItemDescription item, PickupLootResult pickupLootResult)
		{
			return false;
		}
	}
}
