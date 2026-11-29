using Game.Battle.Entities.Plot.VehicleBench;
using Models.Models.PlotCarGarage;

namespace Game.Battle.EntityModel.VehicleBench;

public class CarBenchSlotsModel
{
	private int EntityId { get; }

	public IVehicleBenchSlotModel[] Slots { get; }

	public CarBenchSlotsModel(int id, PlotCarGarageModel carGarage)
	{
	}
}
