using Models.Models.CarUpgradesSlots;
using Models.Models.PrimitiveModel;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Utils.Adapters.CarUpgradeAdapter
{
	public class PoliceRadioCarUpgradeReadAdapter : ICarUpgradeReadAdapter<PoliceRadioCarUpgradeDescription>
	{
		public bool TryFromItem(InventoryItemDescription item, out PoliceRadioCarUpgradeDescription value)
		{
			value = null;
			return false;
		}

		public bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<PoliceRadioCarUpgradeDescription> slotModel)
		{
			slotModel = null;
			return false;
		}

		public bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<PoliceRadioCarUpgradeDescription> slotModel)
		{
			return false;
		}

		public bool CheckSwap(int entityId, IPrimitiveModel<PoliceRadioCarUpgradeDescription> slotModel, PoliceRadioCarUpgradeDescription upgradeDescription)
		{
			return false;
		}
	}
}
