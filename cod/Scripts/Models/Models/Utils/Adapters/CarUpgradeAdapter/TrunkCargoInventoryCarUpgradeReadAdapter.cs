using Models.Models.CarUpgradesSlots;
using Models.Models.CargoInventory;
using Models.Models.PrimitiveModel;
using Models.Models.WorldEntities;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Utils.Adapters.CarUpgradeAdapter
{
	public class TrunkCargoInventoryCarUpgradeReadAdapter : ICarUpgradeReadAdapter<TrunkCargoInventoryCarUpgradeDescription>
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		public TrunkCargoInventoryCarUpgradeReadAdapter(WorldEntitiesModel worldEntitiesModel)
		{
		}

		public bool TryFromItem(InventoryItemDescription item, out TrunkCargoInventoryCarUpgradeDescription value)
		{
			value = null;
			return false;
		}

		public bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<TrunkCargoInventoryCarUpgradeDescription> slotModel)
		{
			slotModel = null;
			return false;
		}

		public bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<TrunkCargoInventoryCarUpgradeDescription> slotModel)
		{
			return false;
		}

		public bool CheckSwap(int entityId, IPrimitiveModel<TrunkCargoInventoryCarUpgradeDescription> slotModel, TrunkCargoInventoryCarUpgradeDescription upgradeDescription)
		{
			return false;
		}

		private void GetInventory(int entityId, out CargoInventoryModel cargoInventoryModel)
		{
			cargoInventoryModel = null;
		}

		private bool CheckReduceInventory(CargoInventoryModel cargoInventoryModel, int slotsCount)
		{
			return false;
		}
	}
}
