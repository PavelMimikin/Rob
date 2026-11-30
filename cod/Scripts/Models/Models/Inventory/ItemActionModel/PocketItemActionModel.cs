using Models.Models.ContextMenuUseItem;
using Models.Models.InventoryUseItem;
using Models.Models.ItemActionProcess;
using Models.Models.PocketSlotModel;
using Models.Models.PocketsModel;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.SelectedQuickSlot;
using Models.References.Inventory;

namespace Models.Inventory.ItemActionModel
{
	public class PocketItemActionModel : IItemActionModel
	{
		private IPocketSlotModel _slotModel;

		private SelectedQuickSlotModel _selectedQuickSlot;

		private QuickSlotSelectProgressModel _quickSlotSelectProgress;

		private ContextMenuUseItemModel _contextMenuUseItemModel;

		private ItemActionProcessModel _itemActionProcessModel;

		private InventoryUseItemModel _inventoryUseItemModel;

		public IPocketSlotModel SlotModel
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

		public bool TrySet(IPocketsModel pocketsModel, PocketSlotDescription slot, SelectedQuickSlotModel selectedQuickSlot, QuickSlotSelectProgressModel quickSlotSelectProgress, ContextMenuUseItemModel contextMenuUseItemModel, ItemActionProcessModel itemActionProcessModel, InventoryUseItemModel inventoryUseItemModel)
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

		private bool IsRememberedSlot()
		{
			return false;
		}

		private bool IsSelectedSlot()
		{
			return false;
		}

		public bool CheckUnloadAmmo(long now)
		{
			return false;
		}
	}
}
