using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoWorkbenches;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Inventory;

namespace Models.Utils.Extensions
{
	public static class CargoWorkbenchExtensions
	{
		public static bool IsSlotEmpty(PlotBuildingCargoWorkbenchSlotDescription slotDescription, CargoWorkbenchesModel<CargoOpenWorkbenchModel> openWorkbenches, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> exchangeWorkbenches)
		{
			return false;
		}

		public static CargoWorkbenchDescription BuildDescriptionBySlotValue(PlotBuildingCargoWorkbenchSlotDescription slotDescription, CargoWorkbenchesModel<CargoOpenWorkbenchModel> openWorkbenches, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> exchangeWorkbenches)
		{
			return null;
		}

		public static CargoWorkbenchDescription BuildDescriptionByItem(InventoryItemDescription item)
		{
			return null;
		}

		public static bool IsCompatible(CargoWorkbenchDescription description, CargoWorkbenchTypeDescription slotType)
		{
			return false;
		}
	}
}
