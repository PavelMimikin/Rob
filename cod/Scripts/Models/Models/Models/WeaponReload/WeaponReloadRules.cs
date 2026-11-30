using Models.Models.AmmoModel;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotModel;
using Models.Models.EquipSlotsDelays;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventoryStackModel;
using Models.Models.ReloadParams;
using Models.Models.SelectedQuickSlot;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Models.Models.WeaponReload
{
	public static class WeaponReloadRules
	{
		public static bool IsBackground(SelectedQuickSlotModel selectedQuickSlotModel, EquipSlotDescription weaponEquipSlot)
		{
			return false;
		}

		public static bool ValidateInput(IInventoryModel inventory, InventorySlotDescription ammoInventorySlot, InventorySlotDescription weaponInventorySlot, EquipSlotDescription weaponEquipSlot)
		{
			return false;
		}

		private static bool ValidateAmmoInput(IInventoryModel inventory, InventorySlotDescription ammoInventorySlot)
		{
			return false;
		}

		private static bool ValidateWeaponInput(IInventoryModel inventory, InventorySlotDescription weaponInventorySlot, EquipSlotDescription weaponEquipSlot)
		{
			return false;
		}

		public static bool CheckReloadParams(long now, IInventoryModel inventoryModel, IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, EquipSlotsDelaysModel equipSlotsDelays, InventorySlotDescription ammoInventorySlot, InventorySlotDescription weaponInventorySlot, EquipSlotDescription weaponEquipSlot)
		{
			return false;
		}

		public static void GetAmmoForReload(long now, IInventoryModel inventoryModel, IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, EquipSlotsDelaysModel equipSlotsDelays, InventorySlotDescription weaponInventorySlot, EquipSlotDescription weaponEquipSlot, out InventorySlotDescription slot)
		{
			slot = null;
		}

		public static bool HasAmmo(AmmoDescription weaponAmmo, IInventoryModel ammoInventory, IInventoryModel inventoryModel, InventorySlotDescription ammoInventorySlot)
		{
			return false;
		}

		private static bool TryGetWeapon(long now, IInventoryModel inventoryModel, IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, EquipSlotsDelaysModel equipSlotsDelays, InventorySlotDescription inventorySlot, EquipSlotDescription equipSlot, out WeaponDescription weapon, out IAmmoModel ammoModel, out IInventoryModel ammoInventory)
		{
			weapon = null;
			ammoModel = null;
			ammoInventory = null;
			return false;
		}

		private static bool TryGetSpecifiedAmmo(IInventoryModel inventoryModel, InventorySlotDescription inventorySlot, out AmmoDescription ammoDescription, out IInventoryStackModel stackModel)
		{
			ammoDescription = null;
			stackModel = null;
			return false;
		}

		public static bool HasAmmoInInventory(IInventoryModel inventoryModel, AmmoDescription ammo)
		{
			return false;
		}

		private static InventorySlotDescription GetAmmoInInventory(IInventoryModel inventoryModel, AmmoDescription ammo)
		{
			return null;
		}

		private static bool IsSingleAmmoSlotInInventory(IInventoryModel inventoryModel, IInventorySlotModel slotModel, AmmoDescription ammo)
		{
			return false;
		}

		public static bool IsInventorySlotUsedInReload(ReloadParamsModel reloadParamsModel, IInventoryModel inventoryModel, IInventorySlotModel slotModel)
		{
			return false;
		}

		public static bool IsEquipSlotUsedInReload(ReloadParamsModel reloadParamsModel, IEquipSlotModel slotModel)
		{
			return false;
		}

		private static bool IsSlotUsedInReload(ReloadParamsModel reloadParamsModel, IInventoryModel inventoryModel, IInventorySlotModel slotModel)
		{
			return false;
		}
	}
}
