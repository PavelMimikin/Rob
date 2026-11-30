using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Game.Battle.Entities.Plot.VehicleBench
{
	public class VehicleInventoryItemModel : IInventoryItemModel
	{
		private readonly IVehicleBenchSlotModel _slotModel;

		public InventoryItemDescription Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public VehicleInventoryItemModel(IVehicleBenchSlotModel slotModel)
		{
		}
	}
}
