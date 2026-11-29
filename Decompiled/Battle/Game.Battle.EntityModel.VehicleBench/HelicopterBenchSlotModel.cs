using Game.Battle.Entities.Plot.VehicleBench;
using Game.Battle.Inventory;
using Models.Models.InventoryItemModel;
using Models.Models.PlotHelicopter;
using Models.Models.PlotVehicleModel;
using Models.References.Inventory;

namespace Game.Battle.EntityModel.VehicleBench;

public class HelicopterBenchSlotModel : IVehicleBenchSlotModel, IItemSlotModel
{
	public int EntityId { get; }

	public PlotHelicopterModel PlotHelicopterModel { get; }

	public IPlotVehicleModel PlotVehicleModel => null;

	public InventoryItemDescription InventoryItemDescription => null;

	public IInventoryItemModel InventoryItemModel { get; }

	public bool IsEmpty => false;

	public HelicopterBenchSlotModel(int entityId, PlotHelicopterModel plotHelicopterModel)
	{
	}

	public IItemMoveContext CreateMoveContext()
	{
		return null;
	}
}
