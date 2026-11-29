using Game.Battle.Inventory;
using Models.Models.PlotVehicleTrunk;
using Models.Models.VehicleTrunkInventories;

namespace Game.Battle.EntityModel.PlotVehicleTrunk.Models;

public class PlotVehicleTrunkEntityModel : EntityModel
{
	public PlotVehicleTrunkModel ServerModel { get; }

	public BusySlotsModel BusySlotsModel { get; }

	public ChangedSlotsInventoryModel ChangedSlotsInventoryModel { get; }

	public VehicleTrunkInventoriesModel InventoriesModel { get; }

	public PlotVehicleTrunkEntityModel(int id, PlotVehicleTrunkModel model)
		: base(0)
	{
	}
}
