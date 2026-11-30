using Models.Models.CarUpgradesSlots;
using Models.Models.PrimitiveModel;
using Models.References.Car;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.Utils.Adapters.CarUpgradeAdapter
{
	public class TurbochargerCarUpgradeReadAdapter : ICarUpgradeReadAdapter<TurbochargerCarUpgradeDescription>
	{
		public bool TryFromItem(InventoryItemDescription item, out TurbochargerCarUpgradeDescription value)
		{
			value = null;
			return false;
		}

		public bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<TurbochargerCarUpgradeDescription> slotModel)
		{
			slotModel = null;
			return false;
		}

		public bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<TurbochargerCarUpgradeDescription> slotModel)
		{
			return false;
		}

		public bool CheckSwap(int entityId, IPrimitiveModel<TurbochargerCarUpgradeDescription> slotModel, TurbochargerCarUpgradeDescription upgradeDescription)
		{
			return false;
		}
	}
}
