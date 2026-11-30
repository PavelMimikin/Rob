using Models.Models.CarUpgradesSlots;
using Models.Models.PrimitiveModel;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Utils.Adapters.CarUpgradeAdapter
{
	public class AlarmCarUpgradeReadAdapter : ICarUpgradeReadAdapter<AlarmCarUpgradeDescription>
	{
		public bool TryFromItem(InventoryItemDescription item, out AlarmCarUpgradeDescription value)
		{
			value = null;
			return false;
		}

		public bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<AlarmCarUpgradeDescription> slotModel)
		{
			slotModel = null;
			return false;
		}

		public bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<AlarmCarUpgradeDescription> slotModel)
		{
			return false;
		}

		public bool CheckSwap(int entityId, IPrimitiveModel<AlarmCarUpgradeDescription> slotModel, AlarmCarUpgradeDescription upgradeDescription)
		{
			return false;
		}
	}
}
