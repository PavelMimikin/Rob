using Models.Models.CarUpgradesSlots;
using Models.Models.PrimitiveModel;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Utils.Adapters.CarUpgradeAdapter
{
	public class SuspensionCarUpgradeReadAdapter : ICarUpgradeReadAdapter<SuspensionCarUpgradeDescription>
	{
		public bool TryFromItem(InventoryItemDescription item, out SuspensionCarUpgradeDescription value)
		{
			value = null;
			return false;
		}

		public bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<SuspensionCarUpgradeDescription> slotModel)
		{
			slotModel = null;
			return false;
		}

		public bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<SuspensionCarUpgradeDescription> slotModel)
		{
			return false;
		}

		public bool CheckSwap(int entityId, IPrimitiveModel<SuspensionCarUpgradeDescription> slotModel, SuspensionCarUpgradeDescription upgradeDescription)
		{
			return false;
		}
	}
}
