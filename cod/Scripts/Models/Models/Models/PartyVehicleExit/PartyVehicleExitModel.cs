using Framework.Replication.Data;
using Models.Data;
using Models.References.Vehicle.Seat;

namespace Models.Models.PartyVehicleExit
{
	public class PartyVehicleExitModel
	{
		private readonly PartyVehicleExitData _data;

		public IData ReplicationData
		{
			get
			{
				return null;
			}
		}

		public bool UsePartyVehicleEnter
		{
			get
			{
				return false;
			}
		}

		public long VehicleCharacterPublicId
		{
			get
			{
				return 0L;
			}
		}

		public VehicleSeatSlotDescription VehicleSeatSlot
		{
			get
			{
				return null;
			}
		}

		public void Set(long vehicleCharacterPublicId, VehicleSeatSlotDescription vehicleSeatSlot)
		{
		}

		public void Unset()
		{
		}

		private void Set(bool usePartyVehicleEnter, long vehicleCharacterPublicId, VehicleSeatSlotDescription vehicleSeatSlot)
		{
		}
	}
}
