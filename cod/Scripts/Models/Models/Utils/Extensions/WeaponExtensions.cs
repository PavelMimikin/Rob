using Models.Models.AmmoModel;
using Models.Models.BattleCharacter;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.LastQuickSlot;
using Models.Models.ReloadParams;
using Models.Models.WeaponReload;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Models.Utils.Extensions
{
	public static class WeaponExtensions
	{
		public static bool IsWeaponEquipSlot(EquipSlotDescription equipSlotDescription)
		{
			return false;
		}

		public static void TryTakeWeaponInHands(BattleCharacterModel model, EquipSlotDescription equipSlotDescription)
		{
		}

		public static void SetWeaponQuickSlotToEquip(EquipSlotDescription equipSlot, LastQuickSlotModel lastQuickSlotModel)
		{
		}

		private static QuickSlotDescription GetQuickSlotByWeaponEquipSlot(EquipSlotDescription equipSlotDescription)
		{
			return null;
		}

		public static void InterruptReload(long now, WeaponReloadModel weaponReloadModel, ReloadParamsModel reloadParamsModel)
		{
		}

		public static void FillWeaponAmmo(ReloadParamsModel reloadParamsModel, WeaponDescription weapon)
		{
		}

		private static int FillFromSpecifiedSlot(IInventorySlotModel ammoSlot, WeaponDescription weapon, IAmmoModel weaponAmmoModel)
		{
			return 0;
		}

		private static int FillFromInventory(WeaponDescription weapon, IAmmoModel weaponAmmoModel, IInventoryModel inventory)
		{
			return 0;
		}
	}
}
