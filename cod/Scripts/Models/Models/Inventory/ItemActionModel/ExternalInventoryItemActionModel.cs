using System;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Models.Inventory.ItemActionModel
{
	public class ExternalInventoryItemActionModel : IItemActionModel
	{
		private IInventoryModel _inventoryModel;

		private IInventorySlotModel _slotModel;

		private bool _isTakeOnly;

		private Func<InventoryItemDescription, bool> _isItemAllowedFunc;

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

		public bool IsTakeOnly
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

		public bool TrySet(IInventoryModel inventoryModel, InventorySlotDescription slot, bool isTakeOnly, Func<InventoryItemDescription, bool> isItemAllowedFunc)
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

		public bool CheckUnloadAmmo(long now)
		{
			return false;
		}

		public bool IsItemAllowed(InventoryItemDescription item)
		{
			return false;
		}
	}
}
