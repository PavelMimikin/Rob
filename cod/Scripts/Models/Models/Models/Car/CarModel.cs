using System;
using System.Numerics;
using System.Runtime.CompilerServices;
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

namespace Models.Models.Car
{
	public class CarModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarDestroyModel _003CDestroy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleOwnerModel _003CCharacterOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyVehicleOwnerModel _003CPartyOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleVehicleTeamOwnerModel _003CClanBattleVehicleTeamOwnerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<PlayerRoleDescription> _003COwnerRole_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarControlOwnerModel _003CControlOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarDriveInputModel _003CDriveInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarSteeringInputModel _003CSteeringInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarHandBrakeInputModel _003CHandBrakeInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarBurnoutInputModel _003CBurnoutInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSuspensionSettingsModel _003CSuspensionSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarTireFrictionSettingsModel _003CTireFrictionSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarSteeringSettingsModel _003CSteeringSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarTransmissionSettingsModel _003CTransmissionSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarPhysicsDragSettingsModel _003CPhysicsDragSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarBurnoutSettingsModel _003CBurnoutSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleEngineSettingsModel _003CEngineSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarUpgradesSettingsModel _003CUpgradesSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTransformModel _003CTransform_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VelocityModel _003CLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VelocityModel _003CAngularVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICarWheelsModel _003CWheels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSeatsModel _003CSeats_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarSteeringModel _003CSteering_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarTransmissionModel _003CTransmission_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleEngineModel _003CEngine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleEngineRulesModel _003CEngineRules_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSleepModel _003CSleep_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsAwakeObserverModel _003CPhysicsAwakeObserver_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarParkingModel _003CParking_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CParkingEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHandBrake_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CBurnout_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IHitBoxAccessModel _003CHitBoxAccess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HitBoxIdModel _003CHitBoxId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EventsModel _003CEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITimelineDataModel<CarTimelineTickData> _003CTimelineTickData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineSnapshotsData<CarTimelineTickData> _003CTickSnapshots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineExtrapolationsData<CarTimelineTickData> _003CTickExtrapolations_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITimelineDataModel<CarTimelineSubTickData> _003CTimelineSubTickData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineSnapshotsData<CarTimelineSubTickData> _003CSubTickSnapshots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineExtrapolationsData<CarTimelineSubTickData> _003CSubTickExtrapolations_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsEntitySubStepSnapshotsModel _003CSubStepSnapshots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CWarpedEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<CarMoveInputDescription> _003CMoveInput_003Ek__BackingField;

		[TupleElementNames(new string[] { "Position", "Orientation", "LinearVelocity", "AngularVelocity" })]
		[CompilerGenerated]
		private readonly RequestModel<ValueTuple<Vector3, Quaternion, Vector3, Vector3>> _003CTeleportRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTrunkPositionModel _003CTrunkPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractableObjectOpenedModel _003CTrunkOpenedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractPositionModel _003CHoodPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractPositionModel _003CUndercarriagePosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleExitModel _003CExit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsWarped_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarSirenModel _003CSirenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsStuckInSurface_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsHornEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsAvailableToFlip_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleWaterModel _003CWater_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasFreeCargoSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsUnowned_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarTickDataModel _003CTickData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RadioStationModel _003CRadioStation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleDirtLevelModel _003CDirtLevel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachStateEntityModel _003CTrunkBreachModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsHoodOpened_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarUpgradesSlotsModel _003CUpgradesSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsRented_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public PhysicsBodyId BodyId { get; set; }

		public CarInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public CarDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}

		public VehicleOwnerModel CharacterOwner
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterOwner_003Ek__BackingField;
			}
		}

		public PartyVehicleOwnerModel PartyOwner
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyOwner_003Ek__BackingField;
			}
		}

		public ClanBattleVehicleTeamOwnerModel ClanBattleVehicleTeamOwnerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleVehicleTeamOwnerModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<PlayerRoleDescription> OwnerRole
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerRole_003Ek__BackingField;
			}
		}

		public CarControlOwnerModel ControlOwner
		{
			[CompilerGenerated]
			get
			{
				return _003CControlOwner_003Ek__BackingField;
			}
		}

		public CarDriveInputModel DriveInput
		{
			[CompilerGenerated]
			get
			{
				return _003CDriveInput_003Ek__BackingField;
			}
		}

		public CarSteeringInputModel SteeringInput
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringInput_003Ek__BackingField;
			}
		}

		public CarHandBrakeInputModel HandBrakeInput
		{
			[CompilerGenerated]
			get
			{
				return _003CHandBrakeInput_003Ek__BackingField;
			}
		}

		public CarBurnoutInputModel BurnoutInput
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutInput_003Ek__BackingField;
			}
		}

		public CarDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public VehicleSuspensionSettingsModel SuspensionSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionSettings_003Ek__BackingField;
			}
		}

		public CarTireFrictionSettingsModel TireFrictionSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CTireFrictionSettings_003Ek__BackingField;
			}
		}

		public CarSteeringSettingsModel SteeringSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringSettings_003Ek__BackingField;
			}
		}

		public CarTransmissionSettingsModel TransmissionSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CTransmissionSettings_003Ek__BackingField;
			}
		}

		public CarPhysicsDragSettingsModel PhysicsDragSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsDragSettings_003Ek__BackingField;
			}
		}

		public CarBurnoutSettingsModel BurnoutSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutSettings_003Ek__BackingField;
			}
		}

		public VehicleEngineSettingsModel EngineSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineSettings_003Ek__BackingField;
			}
		}

		public CarUpgradesSettingsModel UpgradesSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesSettings_003Ek__BackingField;
			}
		}

		public VehicleTransformModel Transform
		{
			[CompilerGenerated]
			get
			{
				return _003CTransform_003Ek__BackingField;
			}
		}

		public VelocityModel LinearVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CLinearVelocity_003Ek__BackingField;
			}
		}

		public VelocityModel AngularVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CAngularVelocity_003Ek__BackingField;
			}
		}

		public ICarWheelsModel Wheels
		{
			[CompilerGenerated]
			get
			{
				return _003CWheels_003Ek__BackingField;
			}
		}

		public VehicleSeatsModel Seats
		{
			[CompilerGenerated]
			get
			{
				return _003CSeats_003Ek__BackingField;
			}
		}

		public CarSteeringModel Steering
		{
			[CompilerGenerated]
			get
			{
				return _003CSteering_003Ek__BackingField;
			}
		}

		public CarTransmissionModel Transmission
		{
			[CompilerGenerated]
			get
			{
				return _003CTransmission_003Ek__BackingField;
			}
		}

		public VehicleEngineModel Engine
		{
			[CompilerGenerated]
			get
			{
				return _003CEngine_003Ek__BackingField;
			}
		}

		public VehicleEngineRulesModel EngineRules
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineRules_003Ek__BackingField;
			}
		}

		public VehicleSleepModel Sleep
		{
			[CompilerGenerated]
			get
			{
				return _003CSleep_003Ek__BackingField;
			}
		}

		public PhysicsAwakeObserverModel PhysicsAwakeObserver
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsAwakeObserver_003Ek__BackingField;
			}
		}

		public CarParkingModel Parking
		{
			[CompilerGenerated]
			get
			{
				return _003CParking_003Ek__BackingField;
			}
		}

		public IEventModel ParkingEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CParkingEvent_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HandBrake
		{
			[CompilerGenerated]
			get
			{
				return _003CHandBrake_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> Burnout
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnout_003Ek__BackingField;
			}
		}

		public IHitBoxAccessModel HitBoxAccess
		{
			[CompilerGenerated]
			get
			{
				return _003CHitBoxAccess_003Ek__BackingField;
			}
		}

		public HitBoxIdModel HitBoxId
		{
			[CompilerGenerated]
			get
			{
				return _003CHitBoxId_003Ek__BackingField;
			}
		}

		public EventsModel Events
		{
			[CompilerGenerated]
			get
			{
				return _003CEvents_003Ek__BackingField;
			}
		}

		public ITimelineDataModel<CarTimelineTickData> TimelineTickData
		{
			[CompilerGenerated]
			get
			{
				return _003CTimelineTickData_003Ek__BackingField;
			}
		}

		public TimelineSnapshotsData<CarTimelineTickData> TickSnapshots
		{
			[CompilerGenerated]
			get
			{
				return _003CTickSnapshots_003Ek__BackingField;
			}
		}

		public TimelineExtrapolationsData<CarTimelineTickData> TickExtrapolations
		{
			[CompilerGenerated]
			get
			{
				return _003CTickExtrapolations_003Ek__BackingField;
			}
		}

		public ITimelineDataModel<CarTimelineSubTickData> TimelineSubTickData
		{
			[CompilerGenerated]
			get
			{
				return _003CTimelineSubTickData_003Ek__BackingField;
			}
		}

		public TimelineSnapshotsData<CarTimelineSubTickData> SubTickSnapshots
		{
			[CompilerGenerated]
			get
			{
				return _003CSubTickSnapshots_003Ek__BackingField;
			}
		}

		public TimelineExtrapolationsData<CarTimelineSubTickData> SubTickExtrapolations
		{
			[CompilerGenerated]
			get
			{
				return _003CSubTickExtrapolations_003Ek__BackingField;
			}
		}

		public PhysicsEntitySubStepSnapshotsModel SubStepSnapshots
		{
			[CompilerGenerated]
			get
			{
				return _003CSubStepSnapshots_003Ek__BackingField;
			}
		}

		public IEventModel WarpedEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CWarpedEvent_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<CarMoveInputDescription> MoveInput
		{
			[CompilerGenerated]
			get
			{
				return _003CMoveInput_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "Position", "Orientation", "LinearVelocity", "AngularVelocity" })]
		public RequestModel<ValueTuple<Vector3, Quaternion, Vector3, Vector3>> TeleportRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CTeleportRequest_003Ek__BackingField;
			}
		}

		public VehicleTrunkPositionModel TrunkPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkPosition_003Ek__BackingField;
			}
		}

		public InteractableObjectOpenedModel TrunkOpenedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkOpenedModel_003Ek__BackingField;
			}
		}

		public InteractPositionModel HoodPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CHoodPosition_003Ek__BackingField;
			}
		}

		public InteractPositionModel UndercarriagePosition
		{
			[CompilerGenerated]
			get
			{
				return _003CUndercarriagePosition_003Ek__BackingField;
			}
		}

		public VehicleExitModel Exit
		{
			[CompilerGenerated]
			get
			{
				return _003CExit_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsWarped
		{
			[CompilerGenerated]
			get
			{
				return _003CIsWarped_003Ek__BackingField;
			}
		}

		public CarSirenModel SirenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSirenModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsStuckInSurface
		{
			[CompilerGenerated]
			get
			{
				return _003CIsStuckInSurface_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsHornEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHornEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsAvailableToFlip
		{
			[CompilerGenerated]
			get
			{
				return _003CIsAvailableToFlip_003Ek__BackingField;
			}
		}

		public VehicleWaterModel Water
		{
			[CompilerGenerated]
			get
			{
				return _003CWater_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HasFreeCargoSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CHasFreeCargoSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HasCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasCargo_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsUnowned
		{
			[CompilerGenerated]
			get
			{
				return _003CIsUnowned_003Ek__BackingField;
			}
		}

		public CarTickDataModel TickData
		{
			[CompilerGenerated]
			get
			{
				return _003CTickData_003Ek__BackingField;
			}
		}

		public RadioStationModel RadioStation
		{
			[CompilerGenerated]
			get
			{
				return _003CRadioStation_003Ek__BackingField;
			}
		}

		public VehicleDirtLevelModel DirtLevel
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtLevel_003Ek__BackingField;
			}
		}

		public BreachStateEntityModel TrunkBreachModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkBreachModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsHoodOpened
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHoodOpened_003Ek__BackingField;
			}
		}

		public CarUpgradesSlotsModel UpgradesSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesSlots_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsRented
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRented_003Ek__BackingField;
			}
		}

		public CarModel(int id, CarData data, CarSettingsOverrideModel settingsOverride, bool buildTimelineModels)
		{
		}
	}
}
