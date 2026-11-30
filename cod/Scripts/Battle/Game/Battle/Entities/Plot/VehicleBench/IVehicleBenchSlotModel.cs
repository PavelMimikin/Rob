using Game.Battle.Inventory;
using Models.Models.PlotVehicleModel;

namespace Game.Battle.Entities.Plot.VehicleBench
{
	public interface IVehicleBenchSlotModel : IItemSlotModel
	{
		IPlotVehicleModel PlotVehicleModel { get; }

		bool IsEmpty { get; }

		IItemMoveContext CreateMoveContext();
	}
}
