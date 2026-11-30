using Models.Models.CarUpgradesSlots;
using Models.Models.PrimitiveModel;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Utils.Adapters.CarUpgradeAdapter
{
	public class NitroCarUpgradeReadAdapter : ICarUpgradeReadAdapter<NitroCarUpgradeDescription>
	{
		public bool TryFromItem(InventoryItemDescription item, out NitroCarUpgradeDescription value)
		{
			value = null;
			return false;
		}

		public bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<NitroCarUpgradeDescription> slotModel)
		{
			slotModel = null;
			return false;
		}

		public bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<NitroCarUpgradeDescription> slotModel)
		{
			return false;
		}

		public bool CheckSwap(int entityId, IPrimitiveModel<NitroCarUpgradeDescription> slotModel, NitroCarUpgradeDescription upgradeDescription)
		{
			return false;
		}
	}
}
