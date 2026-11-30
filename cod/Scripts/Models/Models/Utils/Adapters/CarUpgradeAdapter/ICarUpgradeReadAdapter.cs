using Models.Models.CarUpgradesSlots;
using Models.Models.PrimitiveModel;
using Models.References.Car;
using Models.References.Inventory;

namespace Models.Utils.Adapters.CarUpgradeAdapter
{
	public interface ICarUpgradeReadAdapter<T>
	{
		bool TryFromItem(InventoryItemDescription item, out T value);

		bool TryGetUpgradeSlot(CarUpgradesSlotsModel carUpgradesSlotsModel, int slotIndex, CarDescription carDescription, out IPrimitiveModel<T> slotModel);

		bool CheckUnsetUpgrade(int entityId, IPrimitiveModel<T> slotModel);

		bool CheckSwap(int entityId, IPrimitiveModel<T> slotModel, T upgradeDescription);
	}
}
