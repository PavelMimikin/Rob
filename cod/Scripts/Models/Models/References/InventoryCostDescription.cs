using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryModel;
using Models.Models.PocketsModel;
using Models.References.Inventory;

namespace Models.References
{
	public static class InventoryCostDescription
	{
		public static int CharacterInventoryCost(IInventoryModel inventoryModel, IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, IPocketsModel pocketsModel)
		{
			return 0;
		}

		public static int EquipCost(IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, IPocketsModel pocketsModel)
		{
			return 0;
		}

		public static int InventoryCost(IInventoryModel inventoryModel)
		{
			return 0;
		}

		public static int InventoryCashCost(IInventoryModel inventoryModel)
		{
			return 0;
		}

		public static int InventoryItemsCost(IInventoryModel inventoryModel)
		{
			return 0;
		}

		private static int InventoryCost(IInventoryModel inventoryModel, bool isCash)
		{
			return 0;
		}

		private static int ItemCost(InventoryItemDescription item, int count, int ammo, int durability)
		{
			return 0;
		}
	}
}
