using Framework.Replication.Data.Primitive;
using Models.References.Vehicle;
using Models.References.Vehicle.Seat;

namespace Models.Models.InVehicle
{
	public class InVehicleModel
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<VehicleSeatSlotDescription> _seatSlot;

		private readonly IPrimitiveData<VehicleTypeDescription> _vehicleType;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public VehicleSeatSlotDescription SeatSlot
		{
			get
			{
				return null;
			}
		}

		public bool IsInsideVehicle
		{
			get
			{
				return false;
			}
		}

		public InVehicleModel(IPrimitiveData<int> entityId, IPrimitiveData<VehicleSeatSlotDescription> seatSlot, IPrimitiveData<VehicleTypeDescription> vehicleType)
		{
		}

		public void Set(int entityId, VehicleSeatSlotDescription seatSlot, VehicleTypeDescription vehicleType)
		{
		}

		public void Clear()
		{
		}

		public void ChangeSeat(VehicleSeatSlotDescription newSeatSlot)
		{
		}
	}
}
