using Game.Battle.Car;
using Game.Battle.CarUpgrades;
using Game.Battle.EntityModel.Helicopter;
using Game.Global.Inventory;
using Game.Global.UI.Tooltip;
using Models.References.Inventory;

namespace Game.Battle.UiUpdater
{
	public static class InventoryTooltipContextAdapterUtils
	{
		public static bool TryGetCarUpgradeStatsModel(InventoryItemDescription itemDescription, CarUpgradeItemsViewDescription carUpgradeItemsViewDescription, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions, out CarUpgradeViewStatsModel model)
		{
			model = null;
			return false;
		}

		public static FurnitureTooltipData GetFurnitureStats(InventoryItemDescription item)
		{
			return null;
		}

		public static VehicleCharacteristicTooltipData GetUpgradeStats(InventoryItemDescription item)
		{
			return null;
		}

		public static TooltipContextVehicle GetVehicleStats(InventoryItemDescription item, CarViewDescriptions carViewDescriptions, HelicopterViewDescriptions helicopterViewDescriptions)
		{
			return default(TooltipContextVehicle);
		}
	}
}
