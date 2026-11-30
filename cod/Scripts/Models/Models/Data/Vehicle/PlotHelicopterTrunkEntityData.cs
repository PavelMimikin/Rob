using Framework.Replication.Data.Primitive;
using Models.References.Vehicle.Trunk;

namespace Models.Data.Vehicle
{
	public class PlotHelicopterTrunkEntityData : PlotVehicleTrunkEntityData
	{
		public PlotHelicopterTrunkEntityData(HelicopterTrunkDescription description)
			: base(null)
		{
		}

		public PlotHelicopterTrunkEntityData(HelicopterTrunkDescription description, InventoryData inventory, InventoryRevealIdData inventoryRevealId, CargoInventoryData cargoInventory, IPrimitiveData<int> inventoryAdditionalLines, IPrimitiveData<int> cargoInventoryAdditionalSlots)
			: base(null)
		{
		}
	}
}
