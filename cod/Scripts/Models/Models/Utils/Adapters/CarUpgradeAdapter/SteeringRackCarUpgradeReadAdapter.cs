using Models.Models.CarUpgradesSlots;
using Models.Models.PrimitiveModel;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Utils.Adapters.CarUpgradeAdapter
{
	public class SteeringRackCarUpgradeReadAdapter : ICarUpgradeReadAdapter<SteeringRackCarUpgradeDescription>
	{
		public bool TryFromItem(InventoryItemDescription item, out SteeringRackCarUpgradeDescription value)
		{
			value = null;
			return false;
		}

		public bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<SteeringRackCarUpgradeDescription> slotModel)
		{
			slotModel = null;
			return false;
		}

		public bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<SteeringRackCarUpgradeDescription> slotModel)
		{
			return false;
		}

		public bool CheckSwap(int entityId, IPrimitiveModel<SteeringRackCarUpgradeDescription> slotModel, SteeringRackCarUpgradeDescription upgradeDescription)
		{
			return false;
		}
	}
}
