using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Vehicle.Seat;

namespace Models.Data;

public class PartyVehicleExitData : CompositeData
{
	public IPrimitiveData<bool> UsePartyVehicleEnter { get; }

	public IPrimitiveData<long> VehicleCharacterPublicId { get; }

	public IPrimitiveData<VehicleSeatSlotDescription> VehicleSeatSlot { get; }
}
