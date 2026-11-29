using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Car;
using Models.References.Car;
using Models.References.Helicopter;
using Models.References.Radio;

namespace Models.Data.Vehicle;

public class GlobalMapVehicleData : CompositeData
{
	public IPrimitiveData<CarDescription> Car { get; }

	public IPrimitiveData<HelicopterDescription> Helicopter { get; }

	public IPrimitiveData<bool> IsRented { get; }

	public IPrimitiveData<string> OwnerPrivateId { get; }

	public IPrimitiveData<long> OwnerPublicId { get; }

	public IPrimitiveData<string> OwnerNickname { get; }

	public IPrimitiveData<string> OwnerClanTag { get; }

	public VehicleTrunkData VehicleTrunk { get; }

	public IPrimitiveData<RadioStationDescription> RadioStation { get; }

	public IPrimitiveData<int> DirtLevel { get; }

	public BreachEntityData TrunkBreachData { get; }

	public CarUpgradesSlotsData CarUpgradesSlots { get; }
}
