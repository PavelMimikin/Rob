using System.Runtime.CompilerServices;
using Game.Battle.Inventory.DummyInventory;
using Game.Global.Inventory.Reveal.Models;
using JetBrains.Annotations;
using Models.Models.CarUpgradesSlots;
using Models.Models.InventoryItemModel;
using Models.References.Car.Upgrades;

namespace Game.Battle.Inventory
{
	public class CarUpgradeMoveContext : IItemMoveContext
	{
		private readonly CarUpgradesSlotsModel _carUpgradesSlotsModel;

		private readonly DummyInventoryItemModel _dummyInventoryModel;

		[CompilerGenerated]
		private readonly int _003CSlotIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarUpgradeType _003CUpgradeType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCarEntityId_003Ek__BackingField;

		public int SlotIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotIndex_003Ek__BackingField;
			}
		}

		public CarUpgradeType UpgradeType
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradeType_003Ek__BackingField;
			}
		}

		public int CarEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CCarEntityId_003Ek__BackingField;
			}
		}

		[CanBeNull]
		public IInventoryItemModel ItemModel
		{
			get
			{
				return null;
			}
		}

		public IRevealContainerModel RevealContainerModel
		{
			get
			{
				return null;
			}
		}

		public bool Revealed
		{
			get
			{
				return false;
			}
		}

		[CanBeNull]
		public CarUpgradeDescription CarUpgradeDescription
		{
			get
			{
				return null;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public int Ammo
		{
			get
			{
				return 0;
			}
		}

		public int Durability
		{
			get
			{
				return 0;
			}
		}

		public int CumulativePoints
		{
			get
			{
				return 0;
			}
		}

		public CarUpgradeMoveContext(CarUpgradesSlotsModel carUpgradesSlotsModel, CarUpgradeType upgradeType, int slotIndex, int carEntityId)
		{
		}
	}
}
