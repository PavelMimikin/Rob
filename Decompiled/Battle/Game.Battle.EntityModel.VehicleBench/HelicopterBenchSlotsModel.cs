using Game.Battle.Entities.Plot.VehicleBench;
using Models.Models.PlotHelicopterGarage;

namespace Game.Battle.EntityModel.VehicleBench;

public class HelicopterBenchSlotsModel
{
	private int EntityId { get; }

	public IVehicleBenchSlotModel[] Slots { get; }

	public HelicopterBenchSlotsModel(int id, PlotHelicopterGarageModel helicopterGarage)
	{
	}
}
