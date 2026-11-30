using Models.Models.ContextMenuUseItem;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventoryUseItem;
using Models.Models.ProlongedInteraction;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.ReloadParams;
using Models.Models.SelectedQuickSlot;
using Models.Models.WeaponReload;
using Models.Models.WorldEntities;
using Models.References.Inventory;
using Models.References.Safe;

namespace Models.Inventory.ItemActionModel
{
	public class InventoryItemActionModel : IItemActionModel
	{
		private IInventoryModel _inventoryModel;

		private IInventorySlotModel _slotModel;

		private WeaponReloadModel _reloadModel;

		private SelectedQuickSlotModel _selectedQuickSlot;

		private ContextMenuUseItemModel _contextMenuUseItemModel;

		private QuickSlotSelectProgressModel _quickSlotSelectProgress;

		private InventoryUseItemModel _inventoryUseItemModel;

		private ReloadParamsModel _reloadParamsModel;

		private WorldEntitiesModel _worldEntitiesModel;

		private ProlongedInteractionModel _prolongedInteractionModel;

		private readonly UnlockSafeDoorConfig _unlockSafeDoorConfig;

		private readonly InventoryItemDescription _evictPriceItem;

		public IInventorySlotModel SlotModel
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

		private bool IsUsed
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

		public bool TrySet(IInventoryModel inventoryModel, InventorySlotDescription slot, WeaponReloadModel reloadModel, SelectedQuickSlotModel selectedQuickSlot, ContextMenuUseItemModel contextMenuUseItemModel, QuickSlotSelectProgressModel quickSlotSelectProgress, InventoryUseItemModel inventoryUseItemModel, ReloadParamsModel reloadParamsModel, WorldEntitiesModel worldEntitiesModel, ProlongedInteractionModel prolongedInteractionModel)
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

		private void StopReload()
		{
		}

		private bool IsSelectedSlot()
		{
			return false;
		}

		private bool IsLockedByUnlockModel()
		{
			return false;
		}

		private bool IsLockedBySetDrillModel()
		{
			return false;
		}

		private bool IsLockedByRaidDefenseModel()
		{
			return false;
		}

		private bool IsDrillInProgress()
		{
			return false;
		}

		private bool IsMiniDrillInProgress()
		{
			return false;
		}

		private bool IsLockedByEvictModel()
		{
			return false;
		}

		public bool CheckUnloadAmmo(long now)
		{
			return false;
		}
	}
}
