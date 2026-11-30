using Models.Models.AmmoModel;
using Models.Models.ContextMenuUseItem;
using Models.Models.EquipAmmoModel;
using Models.Models.EquipSlotModel;
using Models.Models.EquipSlotsDelays;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryModel;
using Models.Models.InventoryUseItem;
using Models.Models.ItemActionProcess;
using Models.Models.ItemInHands;
using Models.Models.PocketsModel;
using Models.Models.ProlongedInteraction;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.QuickSlots;
using Models.Models.ReloadParams;
using Models.Models.SelectedQuickSlot;
using Models.Models.WeaponReload;
using Models.References.Inventory;

namespace Models.Inventory.ItemActionModel
{
	public class EquipItemActionModel : IItemActionModel
	{
		private EquipSlotDescription _slot;

		private IAmmoModel _ammoModel;

		private IEquipSlotModel _slotModel;

		private EquipSlotsDelaysModel _equipSlotsDelays;

		private QuickSlotsModel _quickSlots;

		private SelectedQuickSlotModel _selectedQuickSlot;

		private QuickSlotSelectProgressModel _quickSlotSelectProgress;

		private ProlongedInteractionModel _prolongedInteractionModel;

		private IInventoryModel _inventory;

		private IPocketsModel _pockets;

		private ContextMenuUseItemModel _contextMenuUseItemModel;

		private InventoryUseItemModel _inventoryUseItemModel;

		private WeaponReloadModel _weaponReloadModel;

		private ReloadParamsModel _reloadParamsModel;

		private ItemInHandsModel _itemInHandsModel;

		private ItemActionProcessModel _itemActionProcessModel;

		public IEquipSlotModel SlotModel
		{
			get
			{
				return null;
			}
		}

		public IInventoryModel InventoryModel
		{
			get
			{
				return null;
			}
		}

		public IPocketsModel PocketsModel
		{
			get
			{
				return null;
			}
		}

		private bool IsInventoryItemUsing
		{
			get
			{
				return false;
			}
		}

		private bool IsRepairingVest
		{
			get
			{
				return false;
			}
		}

		public bool IsSlotBusy
		{
			get
			{
				return false;
			}
		}

		public bool TrySet(IEquipSlotsModel equipSlotsModel, IEquipAmmoModel equipAmmoModel, EquipSlotDescription slot, QuickSlotsModel quickSlots, SelectedQuickSlotModel selectedQuickSlot, QuickSlotSelectProgressModel quickSlotSelectProgress, ProlongedInteractionModel prolongedInteractionModel, IInventoryModel inventory, IPocketsModel pockets, ContextMenuUseItemModel contextMenuUseItemModel, InventoryUseItemModel inventoryUseItemModel, WeaponReloadModel weaponReloadModel, ReloadParamsModel reloadParamsModel, ItemInHandsModel itemInHandsModel, ItemActionProcessModel itemActionProcessModel, EquipSlotsDelaysModel equipSlotsDelays)
		{
			return false;
		}

		public bool CheckSet(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet)
		{
			isSet = default(bool);
			return false;
		}

		public bool CheckMoveTo(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IItemActionModel fromModel, out bool isSet)
		{
			isSet = default(bool);
			return false;
		}

		public bool CheckMoveFrom(int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isUnset)
		{
			item = null;
			ammo = default(int);
			durability = default(int);
			cumulativePoints = default(int);
			isUnset = default(bool);
			return false;
		}

		public bool CheckUnset()
		{
			return false;
		}

		private bool CheckUnequipBackpack()
		{
			return false;
		}

		private bool CheckUnequipBelt()
		{
			return false;
		}

		public bool CheckSwap(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints)
		{
			return false;
		}

		public bool TryGetContent(out InventoryItemDescription item, out int count, out int ammo, out int durability, out int cumulativePoints)
		{
			item = null;
			count = default(int);
			ammo = default(int);
			durability = default(int);
			cumulativePoints = default(int);
			return false;
		}

		public bool AreEqual(IItemActionModel other)
		{
			return false;
		}

		public void Set(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints)
		{
		}

		public void Unset()
		{
		}

		public void ChangeStack(int count)
		{
		}

		public void ChangeAmmo(int ammo)
		{
		}

		private void MarkSelectedQuickSlotItemChanged()
		{
		}

		private bool IsSelectedSlot()
		{
			return false;
		}

		private bool IsRememberedSlot()
		{
			return false;
		}

		private void StopReload()
		{
		}

		private bool TryGetUsedItem(out InventoryItemDescription item)
		{
			item = null;
			return false;
		}

		public bool CheckUnloadAmmo(long now)
		{
			return false;
		}
	}
}
