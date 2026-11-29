using System.Numerics;
using Models.Models.BreachStateEntity;
using Models.Models.ClanBattleVehicleTeamOwner;
using Models.Models.EventModel;
using Models.Models.HitBoxAccessModel;
using Models.Models.InteractableObjectOpened;
using Models.Models.PartyVehicleOwner;
using Models.Models.PhysicsAwakeObserver;
using Models.Models.PhysicsEntitySubStepSnapshots;
using Models.Models.PrimitiveModel;
using Models.Models.RadioStation;
using Models.Models.Request;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.VehicleDirtLevel;
using Models.Models.VehicleEngine;
using Models.Models.VehicleExit;
using Models.Models.VehicleOwner;
using Models.Models.VehicleSeats;
using Models.Models.VehicleSleep;
using Models.Models.VehicleTransform;
using Models.Models.VehicleTrunkPosition;
using Models.Models.VehicleWater;
using Models.Models.Velocity;
using Models.Physics.PhysicsBodies;
using Models.Physics.Shapes.Compound;
using Models.References.Battle;
using Models.References.Vehicle;

namespace Models.Models.Vehicle;

public class VehicleModel
{
	public int Id { get; }

	public PhysicsBodyId BodyId { get; }

	public bool HasTrunk { get; }

	public VehicleGroupType GroupType { get; }

	public VehicleInteractDescription Interact { get; }

	public VehicleTransformModel Transform { get; }

	public VehicleSeatsModel Seats { get; }

	public VehicleEngineModel Engine { get; }

	public VehicleOwnerModel CharacterOwner { get; }

	public PartyVehicleOwnerModel PartyOwner { get; }

	public IPrimitiveModel<PlayerRoleDescription> OwnerRole { get; }

	public VehicleExitModel Exit { get; }

	public VelocityModel LinearVelocity { get; }

	public VelocityModel AngularVelocity { get; }

	public VehicleSleepModel Sleep { get; }

	public PhysicsAwakeObserverModel PhysicsAwakeObserver { get; }

	public PhysicsEntitySubStepSnapshotsModel SubStepSnapshots { get; }

	public IPrimitiveModel<bool> IsWarped { get; }

	public IPrimitiveModel<bool> IsUnowned { get; }

	public VehicleWaterModel Water { get; }

	public CompoundShape ColliderShapeRelativeToCenterOfMass { get; }

	public Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass { get; }

	public Vector3 BoundingBoxSize { get; }

	public Vector3 InertiaBoxShapeSize { get; }

	public RequestModel<(Vector3 Position, Quaternion Orientation, Vector3 LinearVelocity, Vector3 AngularVelocity)> TeleportRequest { get; }

	public IEventModel WarpedEvent { get; }

	public IPrimitiveModel<bool> HasFreeCargoSlot { get; }

	public IPrimitiveModel<bool> HasCargo { get; }

	public bool CanRefillCopAmmo { get; }

	public VehicleTrunkPositionModel TrunkPosition { get; }

	public Vector3 TrunkLocalPosition { get; }

	public InteractableObjectOpenedModel TrunkOpenedModel { get; }

	public VehicleTypeDescription VehicleType { get; }

	public IPrimitiveModel<bool> IsRented { get; }

	public int LeaveSafeZoneFlags { get; }

	public RadioStationModel RadioStation { get; }

	public VehicleDirtLevelModel DirtLevel { get; }

	public ClanBattleVehicleTeamOwnerModel ClanBattleTeamOwner { get; }

	public float VerticalDistanceFromPivotToGroundInRest { get; }

	public float VerticalLocalCenterFromGroundInRestRelativeToPivot { get; }

	public BreachStateEntityModel TrunkBreachModel { get; }

	public IHitBoxAccessModel HitBoxAccess { get; }

	public VehicleTickDataModel TickData { get; }

	public VehicleModel(int id, PhysicsBodyId bodyId, bool hasTrunk, VehicleGroupType groupType, VehicleInteractDescription interact, VehicleTransformModel transform, VehicleSeatsModel seats, VehicleOwnerModel characterOwner, PartyVehicleOwnerModel partyOwner, IPrimitiveModel<PlayerRoleDescription> ownerRole, PhysicsEntitySubStepSnapshotsModel subStepSnapshots, IPrimitiveModel<bool> isUnowned, Vector3 boundingBoxLocalPositionRelativeToCenterOfMass, Vector3 boundingBoxSize, RequestModel<(Vector3 Position, Quaternion Orientation, Vector3 LinearVelocity, Vector3 AngularVelocity)> teleportRequest, IEventModel warpedEvent, IPrimitiveModel<bool> isWarped, CompoundShape colliderShapeRelativeToCenterOfMass, Vector3 inertiaBoxShapeSize, VelocityModel linearVelocity, VelocityModel angularVelocity, VehicleExitModel exit, IPrimitiveModel<bool> hasFreeCargoSlot, IPrimitiveModel<bool> hasCargo, VehicleTrunkPositionModel trunkPosition, bool canRefillCopAmmo, Vector3 trunkLocalPosition, InteractableObjectOpenedModel trunkOpenedModel, VehicleTypeDescription vehicleType, IPrimitiveModel<bool> isRented, int leaveSafeZoneFlags, RadioStationModel radioStation, VehicleDirtLevelModel dirtLevelModel, ClanBattleVehicleTeamOwnerModel clanBattleTeamOwner, VehicleSleepModel sleep, PhysicsAwakeObserverModel physicsAwakeObserver, float verticalDistanceFromPivotToGroundInRest, float verticalLocalCenterFromGroundInRestRelativeToPivot, BreachStateEntityModel trunkBreachModel, VehicleWaterModel water, VehicleEngineModel engine, VehicleTickDataModel tickData, IHitBoxAccessModel hitBoxAccess)
	{
	}
}
