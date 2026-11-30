using Models.Models.CarUpgradesSlots;
using Models.Models.PrimitiveModel;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Utils.Adapters.CarUpgradeAdapter
{
	public class EngineCoolingCarUpgradeReadAdapter : ICarUpgradeReadAdapter<EngineCoolingCarUpgradeDescription>
	{
		public bool TryFromItem(InventoryItemDescription item, out EngineCoolingCarUpgradeDescription value)
		{
			value = null;
			return false;
		}

		public bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<EngineCoolingCarUpgradeDescription> slotModel)
		{
			slotModel = null;
			return false;
		}

		public bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<EngineCoolingCarUpgradeDescription> slotModel)
		{
			return false;
		}

		public bool CheckSwap(int entityId, IPrimitiveModel<EngineCoolingCarUpgradeDescription> slotModel, EngineCoolingCarUpgradeDescription upgradeDescription)
		{
			return false;
		}
	}
}
