using Core.Pool;
using Core.Updater;
using Game.Battle.VehicleModules;
using Game.Global.Inventory;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.Models.CarUpgradesHolderModel;
using Models.Models.CarUpgradesSlots;
using Models.References.Car;

namespace Game.Battle.CarUpgrades
{
	public class CarUpgradesHolderViewUpdater : UpdaterPoolItem, IUpdater
	{
		private CarUpgradesSlotsModel _upgradeSlots;

		private InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private CarUpgradeDialogSlotView[] _uiSlots;

		public CarUpgradesHolderViewUpdater Init(IBattleEntitiesModel battleEntitiesModel, VehicleUpgradesDialogView uiView, int vehicleId, CarSkinViewDescriptions carSkinViewDescriptions, CarUpgradesSlotsModel upgradeSlots, InventoryItemViewDescriptions inventoryItemViewDescriptions, CarUpgradesHolderTypeDescription holderType)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private static CarDescription GetCarDescription(IBattleEntitiesModel battleEntitiesModel, int vehicleId)
		{
			return null;
		}

		void IUpdater.Update()
		{
		}
	}
}
