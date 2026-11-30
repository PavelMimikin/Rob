using System.Collections.Generic;
using Game.Battle.CarUpgrades;
using Game.Battle.Inventory;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Car.Upgrades;
using UnityEngine;

namespace Game.Battle.VehicleModules
{
	public class VehicleUpgradesDialogView : MonoBehaviour
	{
		private CarUpgradeDialogSlotView[] _lastSelectedSlots;

		private readonly Dictionary<CarUpgradeType, int> _counter;

		[SerializeField]
		private CarUpgradeDialogSlotView[] _hoodSlots;

		[SerializeField]
		private CarUpgradeDialogSlotView[] _undercarriageSlots;

		[SerializeField]
		private CarUpgradeDialogSlotView[] _trunkSlots;

		[SerializeField]
		private GameObject _hoodContainer;

		[SerializeField]
		private GameObject _undercarriageContainer;

		[SerializeField]
		private GameObject _trunkContainer;

		[SerializeField]
		private GameObject _trunkItemsContainer;

		[SerializeField]
		private GameObject _trunkCargoContainer;

		[field: SerializeField]
		public InventoryDialogHeaderView Header { get; private set; }

		public void SwitchHolders(CarUpgradesHolderTypeDescription holderType)
		{
		}

		public CarUpgradeDialogSlotView[] GetSlotsByHolder(CarUpgradesHolderTypeDescription holderType)
		{
			return null;
		}

		public void UpdateSlots(CarUpgradesHolderTypeDescription holderType, int inventoryUpgradeSlotsCount, int cargoInventoryUpgradesSlotsCount)
		{
		}

		private void UpdateSlotIndex(CarUpgradeDialogSlotView[] slots)
		{
		}
	}
}
