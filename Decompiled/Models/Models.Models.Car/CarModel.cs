using System.Numerics;
using Models.Data.Car;
using Models.Models.BreachStateEntity;
using Models.Models.CarBurnoutInput;
using Models.Models.CarBurnoutSettings;
using Models.Models.CarControlOwner;
using Models.Models.CarDestroy;
using Models.Models.CarDriveInput;
using Models.Models.CarHandBrakeInput;
using Models.Models.CarInitialize;
using Models.Models.CarParking;
using Models.Models.CarPhysicsDragSettings;
using Models.Models.CarSettingsOverride;
using Models.Models.CarSiren;
using Models.Models.CarSteering;
using Models.Models.CarSteeringInput;
using Models.Models.CarSteeringSettings;
using Models.Models.CarTireFrictionSettings;
using Models.Models.CarTransmission;
using Models.Models.CarTransmissionSettings;
using Models.Models.CarUpgradesSettings;
using Models.Models.CarUpgradesSlots;
using Models.Models.CarWheelsModel;
using Models.Models.ClanBattleVehicleTeamOwner;
using Models.Models.EventModel;
using Models.Models.Events;
using Models.Models.HitBoxAccessModel;
using Models.Models.HitBoxId;
using Models.Models.InteractPosition;
using Models.Models.InteractableObjectOpened;
using Models.Models.PartyVehicleOwner;
using Models.Models.PhysicsAwakeObserver;
using Models.Models.PhysicsEntitySubStepSnapshots;
using Models.Models.PrimitiveModel;
using Models.Models.RadioStation;
using Models.Models.Request;
using Models.Models.TickDataModels.Car;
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
using Models.References.Car;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Models.Models.Car;

public class CarModel
{
	public int Id { get; }

	public PhysicsBodyId BodyId { get; set; }

	public CarInitializeModel Initialize { get; }

	public CarDestroyModel Destroy { get; }

	public VehicleOwnerModel CharacterOwner { get; }

	public PartyVehicleOwnerModel PartyOwner { get; }

	public ClanBattleVehicleTeamOwnerModel ClanBattleVehicleTeamOwnerModel { get; }

	public IPrimitiveModel<PlayerRoleDescription> OwnerRole { get; }

	public CarControlOwnerModel ControlOwner { get; }

	public CarDriveInputModel DriveInput { get; }

	public CarSteeringInputModel SteeringInput { get; }

	public CarHandBrakeInputModel HandBrakeInput { get; }

	public CarBurnoutInputModel BurnoutInput { get; }

	public CarDescription Description { get; }

	public VehicleSuspensionSettingsModel SuspensionSettings { get; }

	public CarTireFrictionSettingsModel TireFrictionSettings { get; }

	public CarSteeringSettingsModel SteeringSettings { get; }

	public CarTransmissionSettingsModel TransmissionSettings { get; }

	public CarPhysicsDragSettingsModel PhysicsDragSettings { get; }

	public CarBurnoutSettingsModel BurnoutSettings { get; }

	public VehicleEngineSettingsModel EngineSettings { get; }

	public CarUpgradesSettingsModel UpgradesSettings { get; }

	public VehicleTransformModel Transform { get; }

	public VelocityModel LinearVelocity { get; }

	public VelocityModel AngularVelocity { get; }

	public ICarWheelsModel Wheels { get; }

	public VehicleSeatsModel Seats { get; }

	public CarSteeringModel Steering { get; }

	public CarTransmissionModel Transmission { get; }

	public VehicleEngineModel Engine { get; }

	public VehicleEngineRulesModel EngineRules { get; }

	public VehicleSleepModel Sleep { get; }

	public PhysicsAwakeObserverModel PhysicsAwakeObserver { get; }

	public CarParkingModel Parking { get; }

	public IEventModel ParkingEvent { get; }

	public IPrimitiveModel<bool> HandBrake { get; }

	public IPrimitiveModel<bool> Burnout { get; }

	public IHitBoxAccessModel HitBoxAccess { get; }

	public HitBoxIdModel HitBoxId { get; }

	public EventsModel Events { get; }

	public ITimelineDataModel<CarTimelineTickData> TimelineTickData { get; }

	public TimelineSnapshotsData<CarTimelineTickData> TickSnapshots { get; }

	public TimelineExtrapolationsData<CarTimelineTickData> TickExtrapolations { get; }

	public ITimelineDataModel<CarTimelineSubTickData> TimelineSubTickData { get; }

	public TimelineSnapshotsData<CarTimelineSubTickData> SubTickSnapshots { get; }

	public TimelineExtrapolationsData<CarTimelineSubTickData> SubTickExtrapolations { get; }

	public PhysicsEntitySubStepSnapshotsModel SubStepSnapshots { get; }

	public IEventModel WarpedEvent { get; }

	public IPrimitiveModel<CarMoveInputDescription> MoveInput { get; }

	public RequestModel<(Vector3 Position, Quaternion Orientation, Vector3 LinearVelocity, Vector3 AngularVelocity)> TeleportRequest { get; }

	public VehicleTrunkPositionModel TrunkPosition { get; }

	public InteractableObjectOpenedModel TrunkOpenedModel { get; }

	public InteractPositionModel HoodPosition { get; }

	public InteractPositionModel UndercarriagePosition { get; }

	public VehicleExitModel Exit { get; }

	public IPrimitiveModel<bool> IsWarped { get; }

	public CarSirenModel SirenModel { get; }

	public IPrimitiveModel<bool> IsStuckInSurface { get; }

	public IPrimitiveModel<bool> IsHornEnabled { get; }

	public IPrimitiveModel<bool> IsAvailableToFlip { get; }

	public VehicleWaterModel Water { get; }

	public IPrimitiveModel<bool> HasFreeCargoSlot { get; }

	public IPrimitiveModel<bool> HasCargo { get; }

	public IPrimitiveModel<bool> IsUnowned { get; }

	public CarTickDataModel TickData { get; }

	public RadioStationModel RadioStation { get; }

	public VehicleDirtLevelModel DirtLevel { get; }

	public BreachStateEntityModel TrunkBreachModel { get; }

	public IPrimitiveModel<bool> IsHoodOpened { get; }

	public CarUpgradesSlotsModel UpgradesSlots { get; }

	public IPrimitiveModel<bool> IsRented { get; }

	public CarModel(int id, CarData data, CarSettingsOverrideModel settingsOverride, bool buildTimelineModels)
	{
	}
}
