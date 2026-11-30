using Models.Models.CarUpgradesSlots;
using Models.Models.InventoryModel;
using Models.Models.PrimitiveModel;
using Models.Models.WorldEntities;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Utils.Adapters.CarUpgradeAdapter
{
	public class TrunkInventoryCarUpgradeReadAdapter : ICarUpgradeReadAdapter<TrunkInventoryCarUpgradeDescription>
	{
		private readonly WorldEntitiesModel _worldEntitiesModel;

		public TrunkInventoryCarUpgradeReadAdapter(WorldEntitiesModel worldEntitiesModel)
		{
		}

		public bool TryFromItem(InventoryItemDescription item, out TrunkInventoryCarUpgradeDescription value)
		{
			value = null;
			return false;
		}

		public bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<TrunkInventoryCarUpgradeDescription> slotModel)
		{
			slotModel = null;
			return false;
		}

		public bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<TrunkInventoryCarUpgradeDescription> slotModel)
		{
			return false;
		}

		public bool CheckSwap(int entityId, IPrimitiveModel<TrunkInventoryCarUpgradeDescription> slotModel, TrunkInventoryCarUpgradeDescription upgradeDescription)
		{
			return false;
		}

		private void GetInventory(int entityId, out IInventoryModel inventoryModel)
		{
			inventoryModel = null;
		}
	}
}
