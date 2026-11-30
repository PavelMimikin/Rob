using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Vehicle.Trunk;

namespace Models.Data.Vehicle
{
	public class VehicleSlotTrunkInventoriesItemsCountData : CompositeData
	{
		private readonly IPrimitiveData<int> _inventoryItemsCount;

		private readonly IPrimitiveData<int> _cargoInventoryItemsCount;

		public int InventoryItemsCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int CargoInventoryItemsCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public VehicleSlotTrunkInventoriesItemsCountData(VehicleTrunkDescription vehicleTrunkDescription)
		{
		}
	}
}
