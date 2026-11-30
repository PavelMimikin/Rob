using System;
using System.Numerics;
using System.Runtime.CompilerServices;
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

namespace Models.Models.Helicopter
{
	public class HelicopterModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterDestroyModel _003CDestroy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterThrustInputModel _003CThrustInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterTiltInputModel _003CTiltInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterRotationInputModel _003CRotationInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterHandlingSettingsModel _003CHandlingSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSuspensionSettingsModel _003CSuspensionSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterChassisSettingsModel _003CChassisSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleEngineSettingsModel _003CEngineSettings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTransformModel _003CTransform_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VelocityModel _003CLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VelocityModel _003CAngularVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterWheelsModel _003CWheels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSeatsModel _003CSeats_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleEngineModel _003CEngine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleEngineRulesModel _003CEngineRules_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSleepModel _003CSleep_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsAwakeObserverModel _003CPhysicsAwakeObserver_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IHitBoxAccessModel _003CHitBoxAccess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HitBoxIdModel _003CHitBoxId_003Ek__BackingField;

		[TupleElementNames(new string[] { "Position", "Orientation", "LinearVelocity", "AngularVelocity" })]
		[CompilerGenerated]
		private readonly RequestModel<ValueTuple<Vector3, Quaternion, Vector3, Vector3>> _003CTeleportRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterControlOwnerModel _003CControlOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleOwnerModel _003CCharacterOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyVehicleOwnerModel _003CPartyOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<PlayerRoleDescription> _003COwnerRole_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleExitModel _003CExit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITimelineDataModel<HelicopterTimelineData> _003CTimelineData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineSnapshotsData<HelicopterTimelineData> _003CSnapshots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineExtrapolationsData<HelicopterTimelineData> _003CExtrapolation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsEntitySubStepSnapshotsModel _003CSubStepSnapshots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EventsModel _003CEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CWarpedEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsWarped_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsUnowned_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleWaterModel _003CWater_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasFreeCargoSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTrunkPositionModel _003CTrunkPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractableObjectOpenedModel _003CTrunkOpenedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HelicopterTickDataModel _003CTickData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RadioStationModel _003CRadioStation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleVehicleTeamOwnerModel _003CClanBattleVehicleTeamOwnerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleDirtLevelModel _003CDirtLevel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachStateEntityModel _003CTrunkBreachModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public PhysicsBodyId BodyId { get; set; }

		public HelicopterInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public HelicopterDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}

		public HelicopterThrustInputModel ThrustInput
		{
			[CompilerGenerated]
			get
			{
				return _003CThrustInput_003Ek__BackingField;
			}
		}

		public HelicopterTiltInputModel TiltInput
		{
			[CompilerGenerated]
			get
			{
				return _003CTiltInput_003Ek__BackingField;
			}
		}

		public HelicopterRotationInputModel RotationInput
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationInput_003Ek__BackingField;
			}
		}

		public HelicopterDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public HelicopterHandlingSettingsModel HandlingSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlingSettings_003Ek__BackingField;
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

		public HelicopterChassisSettingsModel ChassisSettings
		{
			[CompilerGenerated]
			get
			{
				return _003CChassisSettings_003Ek__BackingField;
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

		public HelicopterWheelsModel Wheels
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

		[TupleElementNames(new string[] { "Position", "Orientation", "LinearVelocity", "AngularVelocity" })]
		public RequestModel<ValueTuple<Vector3, Quaternion, Vector3, Vector3>> TeleportRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CTeleportRequest_003Ek__BackingField;
			}
		}

		public HelicopterControlOwnerModel ControlOwner
		{
			[CompilerGenerated]
			get
			{
				return _003CControlOwner_003Ek__BackingField;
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

		public IPrimitiveModel<PlayerRoleDescription> OwnerRole
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerRole_003Ek__BackingField;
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

		public ITimelineDataModel<HelicopterTimelineData> TimelineData
		{
			[CompilerGenerated]
			get
			{
				return _003CTimelineData_003Ek__BackingField;
			}
		}

		public TimelineSnapshotsData<HelicopterTimelineData> Snapshots
		{
			[CompilerGenerated]
			get
			{
				return _003CSnapshots_003Ek__BackingField;
			}
		}

		public TimelineExtrapolationsData<HelicopterTimelineData> Extrapolation
		{
			[CompilerGenerated]
			get
			{
				return _003CExtrapolation_003Ek__BackingField;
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

		public EventsModel Events
		{
			[CompilerGenerated]
			get
			{
				return _003CEvents_003Ek__BackingField;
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

		public IPrimitiveModel<bool> IsWarped
		{
			[CompilerGenerated]
			get
			{
				return _003CIsWarped_003Ek__BackingField;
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

		public HelicopterTickDataModel TickData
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

		public ClanBattleVehicleTeamOwnerModel ClanBattleVehicleTeamOwnerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleVehicleTeamOwnerModel_003Ek__BackingField;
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

		public IPrimitiveModel<bool> IsRented { get; set; }

		public HelicopterModel(int id, HelicopterData data, HelicopterSettingsOverrideModel settingsOverride, bool buildTimelineModels)
		{
		}
	}
}
