using Models.Models.Car;
using Models.Models.CarUpgradesSlots;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;
using Models.Models.PlotCarModel;
using Models.References.Vehicle.Trunk;

namespace Game.Battle.CarUpgrades
{
	public class CarUpgradesSlotModel
	{
		public bool IsPlotCar { get; set; }

		public CarModel CarModel { get; set; }

		public IPlotCarModel PlotCarModel { get; set; }

		public IInventoryModel InventoryModel { get; set; }

		public CargoInventoryModel CargoInventoryModel { get; set; }

		public CarUpgradesSlotsModel UpgradeSlotsModel { get; set; }

		public int VehicleEntityId { get; set; }

		public VehicleTrunkInventorySettingsDescription InventorySettingsDescription
		{
			get
			{
				return null;
			}
		}
	}
}
