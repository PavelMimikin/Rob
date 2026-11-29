using System.Numerics;
using Models.Data.Helicopter;
using Models.Models.BreachStateEntity;
using Models.Models.ClanBattleVehicleTeamOwner;
using Models.Models.EventModel;
using Models.Models.Events;
using Models.Models.HelicopterChassisSettings;
using Models.Models.HelicopterControlOwner;
using Models.Models.HelicopterDestroy;
using Models.Models.HelicopterHandlingSettings;
using Models.Models.HelicopterInitialize;
using Models.Models.HelicopterRotationInput;
using Models.Models.HelicopterSettingsOverride;
using Models.Models.HelicopterThrustInput;
using Models.Models.HelicopterTiltInput;
using Models.Models.HelicopterWheels;
using Models.Models.HitBoxAccessModel;
using Models.Models.HitBoxId;
using Models.Models.InteractableObjectOpened;
using Models.Models.PartyVehicleOwner;
using Models.Models.PhysicsAwakeObserver;
using Models.Models.PhysicsEntitySubStepSnapshots;
using Models.Models.PrimitiveModel;
using Models.Models.RadioStation;
using Models.Models.Request;
using Models.Models.TickDataModels.Helicopter;
using Models.Models.TimelineDataModel;
using Models.Models.VehicleDirtLevel;
using Models.Models.VehicleEngine;
using Models.Models.VehicleEngineRules;
using Models.Models.VehicleEngineSettings;
using Models.Models.VehicleExit;
using Models.Models.VehicleOwner;
using Models.Models.VehicleSeats;
using Models.Models.VehicleSleep;
using Models.Models.VehicleSuspensionSettings;
using Models.Models.VehicleTransform;
using Models.Models.VehicleTrunkPosition;
using Models.Models.VehicleWater;
using Models.Models.Velocity;
using Models.Physics.PhysicsBodies;
using Models.References.Battle;
using Models.References.Helicopter;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Models.Models.Helicopter;

public class HelicopterModel
{
	public int Id { get; }

	public PhysicsBodyId BodyId { get; set; }

	public HelicopterInitializeModel Initialize { get; }

	public HelicopterDestroyModel Destroy { get; }

	public HelicopterThrustInputModel ThrustInput { get; }

	public HelicopterTiltInputModel TiltInput { get; }

	public HelicopterRotationInputModel RotationInput { get; }

	public HelicopterDescription Description { get; }

	public HelicopterHandlingSettingsModel HandlingSettings { get; }

	public VehicleSuspensionSettingsModel SuspensionSettings { get; }

	public HelicopterChassisSettingsModel ChassisSettings { get; }

	public VehicleEngineSettingsModel EngineSettings { get; }

	public VehicleTransformModel Transform { get; }

	public VelocityModel LinearVelocity { get; }

	public VelocityModel AngularVelocity { get; }

	public HelicopterWheelsModel Wheels { get; }

	public VehicleSeatsModel Seats { get; }

	public VehicleEngineModel Engine { get; }

	public VehicleEngineRulesModel EngineRules { get; }

	public VehicleSleepModel Sleep { get; }

	public PhysicsAwakeObserverModel PhysicsAwakeObserver { get; }

	public IHitBoxAccessModel HitBoxAccess { get; }

	public HitBoxIdModel HitBoxId { get; }

	public RequestModel<(Vector3 Position, Quaternion Orientation, Vector3 LinearVelocity, Vector3 AngularVelocity)> TeleportRequest { get; }

	public HelicopterControlOwnerModel ControlOwner { get; }

	public VehicleOwnerModel CharacterOwner { get; }

	public PartyVehicleOwnerModel PartyOwner { get; }

	public IPrimitiveModel<PlayerRoleDescription> OwnerRole { get; }

	public VehicleExitModel Exit { get; }

	public ITimelineDataModel<HelicopterTimelineData> TimelineData { get; }

	public TimelineSnapshotsData<HelicopterTimelineData> Snapshots { get; }

	public TimelineExtrapolationsData<HelicopterTimelineData> Extrapolation { get; }

	public PhysicsEntitySubStepSnapshotsModel SubStepSnapshots { get; }

	public EventsModel Events { get; }

	public IEventModel WarpedEvent { get; }

	public IPrimitiveModel<bool> IsWarped { get; }

	public IPrimitiveModel<bool> IsUnowned { get; }

	public VehicleWaterModel Water { get; }

	public IPrimitiveModel<bool> HasFreeCargoSlot { get; }

	public IPrimitiveModel<bool> HasCargo { get; }

	public VehicleTrunkPositionModel TrunkPosition { get; }

	public InteractableObjectOpenedModel TrunkOpenedModel { get; }

	public HelicopterTickDataModel TickData { get; }

	public RadioStationModel RadioStation { get; }

	public ClanBattleVehicleTeamOwnerModel ClanBattleVehicleTeamOwnerModel { get; }

	public VehicleDirtLevelModel DirtLevel { get; }

	public BreachStateEntityModel TrunkBreachModel { get; }

	public IPrimitiveModel<bool> IsRented { get; set; }

	public HelicopterModel(int id, HelicopterData data, HelicopterSettingsOverrideModel settingsOverride, bool buildTimelineModels)
	{
	}
}
