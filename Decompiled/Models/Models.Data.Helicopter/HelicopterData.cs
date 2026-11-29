using System.Numerics;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Vehicle;
using Models.References.Battle;
using Models.References.ClanBattle;
using Models.References.Helicopter;
using Models.References.Radio;
using Models.References.Vehicle.Seat;
using Models.References.Vehicle.Water;

namespace Models.Data.Helicopter;

public class HelicopterData : CompositeData
{
	public HelicopterDescription Description { get; }

	public IPrimitiveData<Vector3> Position { get; }

	public IPrimitiveData<Vector4> Orientation { get; }

	public IPrimitiveData<Vector3> LinearVelocity { get; }

	public IPrimitiveData<Vector3> AngularVelocity { get; }

	public HelicopterWheelData FlWheel { get; }

	public HelicopterWheelData FrWheel { get; }

	public HelicopterWheelData BlWheel { get; }

	public HelicopterWheelData BrWheel { get; }

	public ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> Seats { get; }

	public IPrimitiveData<int> ThrustInput { get; }

	public IPrimitiveData<int> TiltAroundXInput { get; }

	public IPrimitiveData<int> TiltAroundZInput { get; }

	public IPrimitiveData<int> RotationInput { get; }

	public IPrimitiveData<bool> IsWarped { get; }

	public IPrimitiveData<bool> IsUnowned { get; }

	public IPrimitiveData<long> OwnerPublicId { get; }

	public IPrimitiveData<PlayerRoleDescription> OwnerRole { get; }

	public IPrimitiveData<long> EngineStateChangeOverTs { get; }

	public IPrimitiveData<bool> EngineActive { get; }

	public IPrimitiveData<bool> HasFreeCargoSlot { get; }

	public IPrimitiveData<bool> HasCargo { get; }

	public IPrimitiveData<bool> IsTrunkOpened { get; }

	public IPrimitiveData<bool> IsDrowned { get; }

	public IPrimitiveData<VehicleWaterStateDescription> WaterState { get; }

	public IPrimitiveData<RadioStationDescription> RadioStation { get; }

	public IPrimitiveData<int> DirtLevel { get; }

	public IPrimitiveData<ClanBattleTeamDescription> ClanBattleTeamOwner { get; }

	public IPrimitiveData<int> SleepCounter { get; }

	public BreachEntityData TrunkBreachData { get; }

	public IPrimitiveData<bool> IsRented { get; }

	public HelicopterData(HelicopterDescription description)
	{
	}
}
