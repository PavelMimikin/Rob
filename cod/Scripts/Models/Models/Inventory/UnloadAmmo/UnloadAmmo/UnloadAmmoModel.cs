using Models.Models.AmmoItems;
using Models.Models.InventoryModel;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Models.Inventory.UnloadAmmo.UnloadAmmo
{
	public class UnloadAmmoModel
	{
		private readonly AmmoItemsModel _ammoItemsModel;

		private readonly int[] _refilledSlots;

		private readonly int[] _freeSlots;

		private readonly bool[] _occupiedSlots;

		public UnloadAmmoModel(AmmoItemsModel ammoItemsModel)
		{
		}

		public bool TryFindSlotsForAmmo(IInventoryModel inventoryModel, InventoryItemDescription ammoItem, int ammo, out int refilledSlotsCount, out int[] refilledSlots, out int freeSlotsCount, out int[] freeSlots)
		{
			refilledSlotsCount = default(int);
			refilledSlots = null;
			freeSlotsCount = default(int);
			freeSlots = null;
			return false;
		}

		private bool IsSlotOccupied(int index)
		{
			return false;
		}

		private void SetSlotIsBusy(InventoryCellsSizeDescription inventoryCellsSizeDescription, InventoryItemDescription item, int itemIndex)
		{
		}

		private void ClearBusySlots(bool[] busySlots)
		{
		}

		public InventoryItemDescription GetWeaponAmmoItem(WeaponDescription weapon)
		{
			return null;
		}
	}
}
