using Game.Battle.Entities.Plot.VehicleBench;
using Game.Battle.Inventory;
using Models.Models.InventoryItemModel;
using Models.Models.PlotCarModel;
using Models.Models.PlotVehicleModel;
using Models.References.Inventory;

namespace Game.Battle.EntityModel.VehicleBench;

public class CarBenchSlotModel : IVehicleBenchSlotModel, IItemSlotModel
{
	public int EntityId { get; }

	public IPlotCarModel PlotCarModel { get; }

	public IPlotVehicleModel PlotVehicleModel => null;

	public InventoryItemDescription InventoryItemDescription => null;

	public IInventoryItemModel InventoryItemModel { get; }

	public bool IsEmpty => false;

	public CarBenchSlotModel(int entityId, IPlotCarModel plotCarModel)
	{
	}

	public IItemMoveContext CreateMoveContext()
	{
		return null;
	}
}
