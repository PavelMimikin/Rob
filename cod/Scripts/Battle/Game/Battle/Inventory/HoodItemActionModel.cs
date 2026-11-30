using Game.Battle.CarUpgrades;
using Models.Inventory.ItemActionModel;
using Models.Models.CargoInventory;
using Models.Models.InventoryItemModel;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class HoodItemActionModel : IItemActionModel
	{
		private IInventoryItemModel _itemModel;

		private CarUpgradeType _slotUpgradeType;

		private CarUpgradesSlotModel _carUpgradesSlotModel;

		public bool IsSlotBusy
		{
			get
			{
				return false;
			}
		}

		public void Initialize(IInventoryItemModel itemModel, CarUpgradeType slotUpgradeType, CarUpgradesSlotModel carUpgradesSlotModel)
		{
		}

		public bool CheckSet(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet)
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

		private bool CheckHoodModelBackpack(InventoryItemDescription takeItem, InventoryItemDescription putItem)
		{
			return false;
		}

		private bool CheckReduceInventory(CargoInventoryModel cargoInventoryModel, int startSlotIndex)
		{
			return false;
		}

		public bool CheckMoveTo(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IItemActionModel fromModel, out bool isSet)
		{
			isSet = default(bool);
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

		private static bool IsSameType(CarUpgradeType upgradeType, InventoryItemDescription putItem)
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
	}
}
