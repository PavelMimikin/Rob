using System.Numerics;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Vehicle;
using Models.References.Battle;
using Models.References.Car;
using Models.References.ClanBattle;
using Models.References.Radio;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Water;

namespace Models.Data.Car;

public class CarData : CompositeData
{
	public CarDescription Description { get; }

	public IPrimitiveData<long> ParkingOverTs { get; }

	public IPrimitiveData<Vector3> Position { get; }

	public IPrimitiveData<Vector4> Orientation { get; }

	public IPrimitiveData<Vector3> LinearVelocity { get; }

	public IPrimitiveData<Vector3> AngularVelocity { get; }

	public CarWheelData FlWheel { get; }

	public CarWheelData FrWheel { get; }

	public CarWheelData BlWheel { get; }

	public CarWheelData BrWheel { get; }

	public ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> Seats { get; }

	public CarSteeringData Steering { get; }

	public IPrimitiveData<bool> HandBrake { get; }

	public IPrimitiveData<bool> Burnout { get; }

	public IPrimitiveData<CarMoveInputDescription> MoveInput { get; }

	public CarTransmissionData Transmission { get; }

	public IPrimitiveData<bool> IsTrunkOpened { get; }

	public IPrimitiveData<bool> IsHoodOpened { get; }

	public IPrimitiveData<bool> IsWarped { get; }

	public IPrimitiveData<bool> IsSirenEnabled { get; }

	public IPrimitiveData<bool> IsStuckInSurface { get; }

	public IPrimitiveData<bool> HasFreeCargoSlot { get; }

	public IPrimitiveData<bool> IsHornEnabled { get; }

	public IPrimitiveData<bool> HasCargo { get; }

	public IPrimitiveData<bool> IsAvailableToFlip { get; }

	public IPrimitiveData<long> EngineStateChangeOverTs { get; }

	public IPrimitiveData<bool> EngineActive { get; }

	public IPrimitiveData<bool> IsDrowned { get; }

	public IPrimitiveData<VehicleWaterStateDescription> WaterState { get; }

	public IPrimitiveData<bool> IsUnowned { get; }

	public IPrimitiveData<long> OwnerPublicId { get; }

	public IPrimitiveData<PlayerRoleDescription> OwnerRole { get; }

	public IPrimitiveData<RadioStationDescription> RadioStation { get; }

	public IPrimitiveData<int> DirtLevel { get; }

	public IPrimitiveData<ClanBattleTeamDescription> ClanBattleTeamOwner { get; }

	public IPrimitiveData<int> SleepCounter { get; }

	public BreachEntityData TrunkBreachData { get; }

	public CarUpgradesSlotsData UpgradesSlots { get; }

	public IPrimitiveData<bool> IsRented { get; }

	public CarData(CarDescription description)
	{
	}
}
