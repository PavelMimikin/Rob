using Models.Data.Vehicle;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.Models.PrimitiveModel;

namespace Models.Models.PlotVehicleTrunk;

public class PlotVehicleTrunkModel
{
	public int Id { get; }

	public IPrimitiveModel<int> InventoryAdditionalLines { get; }

	public IInventoryModel Inventory { get; }

	public InventoryRevealIdModel InventoryRevealIdModel { get; }

	public IPrimitiveModel<int> CargoInventoryAdditionalSlots { get; }

	public CargoInventoryModel CargoInventoryModel { get; }

	public PlotVehicleTrunkModel(int id, PlotVehicleTrunkEntityData data)
	{
	}
}
