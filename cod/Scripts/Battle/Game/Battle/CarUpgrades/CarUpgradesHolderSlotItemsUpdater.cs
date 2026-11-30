using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Battle.VehicleModules;
using Game.Global.TooltipMini;
using Game.Global.UI.Tooltip;
using Models.Models.CarUpgradesHolderModel;
using Models.References.Car.Upgrades;

namespace Game.Battle.CarUpgrades
{
	public class CarUpgradesHolderSlotItemsUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly Dictionary<CarUpgradeDialogSlotView, CarUpgradeMoveContext> _contexts;

		private readonly Dictionary<CarUpgradeDialogSlotView, CarUpgradeDescription> _descriptions;

		private InventoryModels _inventoryModels;

		private TooltipMiniModel _tooltipMiniModel;

		private TooltipModel _tooltipModel;

		public CarUpgradesHolderSlotItemsUpdater Init(VehicleUpgradesDialogView uiView, Dictionary<CarUpgradeDialogSlotView, CarUpgradeMoveContext> itemMoveContexts, InventoryModels inventoryModels, TooltipMiniModel tooltipMiniModel, TooltipModel tooltipModel, CarUpgradesHolderTypeDescription holderType)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void UpdateState(CarUpgradeDialogSlotView slotView)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
