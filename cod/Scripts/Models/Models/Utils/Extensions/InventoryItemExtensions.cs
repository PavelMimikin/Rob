using Models.Models.DurabilityModel;
using Models.Models.EquipSlotModel;
using Models.Models.EquipSlotsModel;
using Models.Models.SelectedQuickSlot;
using Models.References.Cash.Models.References;
using Models.References.Inventory;

namespace Models.Utils.Extensions
{
	public static class InventoryItemExtensions
	{
		public static bool IsItemBroken(InventoryItemDescription item, IDurabilityModel durabilityModel)
		{
			return false;
		}

		public static bool IsSelectedWeaponBroken(SelectedQuickSlotModel selectedQuickSlot, IEquipSlotsModel equipSlots)
		{
			return false;
		}

		public static bool IsItemBroken(IEquipSlotModel equipSlotModel)
		{
			return false;
		}

		public static bool IsCash(this InventoryItemDescription item)
		{
			return false;
		}

		public static bool IsCash(this InventoryItemDescription item, CashConfig cashConfig)
		{
			return false;
		}

		public static int GetAmmoOrArmor(this InventoryItemDescription item)
		{
			return 0;
		}
	}
}
