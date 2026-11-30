using Framework.Replication.Data.Primitive;
using Models.References.Vehicle.Trunk;

namespace Models.Data.Vehicle
{
	public class PlotCarTrunkEntityData : PlotVehicleTrunkEntityData
	{
		public PlotCarTrunkEntityData(CarTrunkDescription description)
			: base(null)
		{
		}

		public PlotCarTrunkEntityData(CarTrunkDescription description, InventoryData inventory, InventoryRevealIdData inventoryRevealId, CargoInventoryData cargoInventory, IPrimitiveData<int> inventoryAdditionalLines, IPrimitiveData<int> cargoInventoryAdditionalSlots)
			: base(null)
		{
		}
	}
}
