using Models.Models.AmmoModel;
using Models.Models.Armor;
using Models.Models.DurabilityModel;
using Models.Models.Health;
using Models.Models.InventoryModel;
using Models.Models.PocketsModel;
using Models.Models.UsableItemCooldown;
using Models.References.Battle;
using Models.References.Inventory;

namespace Models.Models.UsableItem
{
	public static class UsableItemRules
	{
		public static bool CheckUseItemInHands(PlayerRoleDescription role, UsableItemModel usableItemModel, UsableItemCooldownModel cooldownModel, long now, HealthModel health, ArmorModel armorModel)
		{
			return false;
		}

		public static bool CheckUseItemByContextMenu(PlayerRoleDescription role, QuickSlotDescription targetQuickSlot, InventorySlotDescription inventorySlotTarget, IPocketsModel pocketsModel, IInventoryModel inventoryModel, UsableItemCooldownModel cooldownModel, long now, HealthModel health, ArmorModel armorModel)
		{
			return false;
		}

		public static bool TryGetItemForUse(QuickSlotDescription quickSlotTarget, InventorySlotDescription inventorySlotTarget, IPocketsModel pocketsModel, IInventoryModel inventoryModel, out InventoryItemDescription item)
		{
			item = null;
			return false;
		}

		public static bool CheckUseItem(long now, PlayerRoleDescription role, UsableItemDescription usableItem, HealthModel healthModel, ArmorModel armorModel)
		{
			return false;
		}

		public static bool IsHealItem(UsableItemDescription usableItem)
		{
			return false;
		}

		public static bool IsArmorPlateItem(UsableItemDescription usableItem)
		{
			return false;
		}

		public static bool CheckUseHealItem(PlayerRoleDescription role, UsableItemDescription usableItem, HealthModel healthModel)
		{
			return false;
		}

		public static bool CheckRestoreVestArmor(long now, ArmorModel armorModel)
		{
			return false;
		}

		public static bool CheckRestoreVestArmor(InventoryItemDescription vestItem, IDurabilityModel vestDurabilityModel, IAmmoModel vestAmmoModel)
		{
			return false;
		}

		private static bool IsVestArmorMax(int amount, ArmorDescription armorDescription)
		{
			return false;
		}
	}
}
