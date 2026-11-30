using System;
using System.Numerics;
using System.Runtime.CompilerServices;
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

namespace Models.Models.Vehicle
{
	public class VehicleModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsBodyId _003CBodyId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasTrunk_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleGroupType _003CGroupType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleInteractDescription _003CInteract_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTransformModel _003CTransform_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSeatsModel _003CSeats_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleEngineModel _003CEngine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleOwnerModel _003CCharacterOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyVehicleOwnerModel _003CPartyOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<PlayerRoleDescription> _003COwnerRole_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleExitModel _003CExit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VelocityModel _003CLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VelocityModel _003CAngularVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSleepModel _003CSleep_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsAwakeObserverModel _003CPhysicsAwakeObserver_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsEntitySubStepSnapshotsModel _003CSubStepSnapshots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsWarped_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsUnowned_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleWaterModel _003CWater_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CompoundShape _003CColliderShapeRelativeToCenterOfMass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CBoundingBoxLocalPositionRelativeToCenterOfMass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CBoundingBoxSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInertiaBoxShapeSize_003Ek__BackingField;

		[TupleElementNames(new string[] { "Position", "Orientation", "LinearVelocity", "AngularVelocity" })]
		[CompilerGenerated]
		private readonly RequestModel<ValueTuple<Vector3, Quaternion, Vector3, Vector3>> _003CTeleportRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CWarpedEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasFreeCargoSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanRefillCopAmmo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTrunkPositionModel _003CTrunkPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CTrunkLocalPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractableObjectOpenedModel _003CTrunkOpenedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTypeDescription _003CVehicleType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsRented_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CLeaveSafeZoneFlags_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RadioStationModel _003CRadioStation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleDirtLevelModel _003CDirtLevel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleVehicleTeamOwnerModel _003CClanBattleTeamOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CVerticalDistanceFromPivotToGroundInRest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CVerticalLocalCenterFromGroundInRestRelativeToPivot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachStateEntityModel _003CTrunkBreachModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IHitBoxAccessModel _003CHitBoxAccess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTickDataModel _003CTickData_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public PhysicsBodyId BodyId
		{
			[CompilerGenerated]
			get
			{
				return _003CBodyId_003Ek__BackingField;
			}
		}

		public bool HasTrunk
		{
			[CompilerGenerated]
			get
			{
				return _003CHasTrunk_003Ek__BackingField;
			}
		}

		public VehicleGroupType GroupType
		{
			[CompilerGenerated]
			get
			{
				return _003CGroupType_003Ek__BackingField;
			}
		}

		public VehicleInteractDescription Interact
		{
			[CompilerGenerated]
			get
			{
				return _003CInteract_003Ek__BackingField;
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

		public PhysicsEntitySubStepSnapshotsModel SubStepSnapshots
		{
			[CompilerGenerated]
			get
			{
				return _003CSubStepSnapshots_003Ek__BackingField;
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

		public CompoundShape ColliderShapeRelativeToCenterOfMass
		{
			[CompilerGenerated]
			get
			{
				return _003CColliderShapeRelativeToCenterOfMass_003Ek__BackingField;
			}
		}

		public Vector3 BoundingBoxLocalPositionRelativeToCenterOfMass
		{
			[CompilerGenerated]
			get
			{
				return _003CBoundingBoxLocalPositionRelativeToCenterOfMass_003Ek__BackingField;
			}
		}

		public Vector3 BoundingBoxSize
		{
			[CompilerGenerated]
			get
			{
				return _003CBoundingBoxSize_003Ek__BackingField;
			}
		}

		public Vector3 InertiaBoxShapeSize
		{
			[CompilerGenerated]
			get
			{
				return _003CInertiaBoxShapeSize_003Ek__BackingField;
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

		public IEventModel WarpedEvent
		{
			[CompilerGenerated]
			get
			{
				return _003CWarpedEvent_003Ek__BackingField;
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

		public bool CanRefillCopAmmo
		{
			[CompilerGenerated]
			get
			{
				return _003CCanRefillCopAmmo_003Ek__BackingField;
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

		public Vector3 TrunkLocalPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkLocalPosition_003Ek__BackingField;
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

		public VehicleTypeDescription VehicleType
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleType_003Ek__BackingField;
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

		public int LeaveSafeZoneFlags
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaveSafeZoneFlags_003Ek__BackingField;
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

		public ClanBattleVehicleTeamOwnerModel ClanBattleTeamOwner
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleTeamOwner_003Ek__BackingField;
			}
		}

		public float VerticalDistanceFromPivotToGroundInRest
		{
			[CompilerGenerated]
			get
			{
				return _003CVerticalDistanceFromPivotToGroundInRest_003Ek__BackingField;
			}
		}

		public float VerticalLocalCenterFromGroundInRestRelativeToPivot
		{
			[CompilerGenerated]
			get
			{
				return _003CVerticalLocalCenterFromGroundInRestRelativeToPivot_003Ek__BackingField;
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

		public IHitBoxAccessModel HitBoxAccess
		{
			[CompilerGenerated]
			get
			{
				return _003CHitBoxAccess_003Ek__BackingField;
			}
		}

		public VehicleTickDataModel TickData
		{
			[CompilerGenerated]
			get
			{
				return _003CTickData_003Ek__BackingField;
			}
		}

		public VehicleModel(int id, PhysicsBodyId bodyId, bool hasTrunk, VehicleGroupType groupType, VehicleInteractDescription interact, VehicleTransformModel transform, VehicleSeatsModel seats, VehicleOwnerModel characterOwner, PartyVehicleOwnerModel partyOwner, IPrimitiveModel<PlayerRoleDescription> ownerRole, PhysicsEntitySubStepSnapshotsModel subStepSnapshots, IPrimitiveModel<bool> isUnowned, Vector3 boundingBoxLocalPositionRelativeToCenterOfMass, Vector3 boundingBoxSize, [TupleElementNames(new string[] { "Position", "Orientation", "LinearVelocity", "AngularVelocity" })] RequestModel<ValueTuple<Vector3, Quaternion, Vector3, Vector3>> teleportRequest, IEventModel warpedEvent, IPrimitiveModel<bool> isWarped, CompoundShape colliderShapeRelativeToCenterOfMass, Vector3 inertiaBoxShapeSize, VelocityModel linearVelocity, VelocityModel angularVelocity, VehicleExitModel exit, IPrimitiveModel<bool> hasFreeCargoSlot, IPrimitiveModel<bool> hasCargo, VehicleTrunkPositionModel trunkPosition, bool canRefillCopAmmo, Vector3 trunkLocalPosition, InteractableObjectOpenedModel trunkOpenedModel, VehicleTypeDescription vehicleType, IPrimitiveModel<bool> isRented, int leaveSafeZoneFlags, RadioStationModel radioStation, VehicleDirtLevelModel dirtLevelModel, ClanBattleVehicleTeamOwnerModel clanBattleTeamOwner, VehicleSleepModel sleep, PhysicsAwakeObserverModel physicsAwakeObserver, float verticalDistanceFromPivotToGroundInRest, float verticalLocalCenterFromGroundInRestRelativeToPivot, BreachStateEntityModel trunkBreachModel, VehicleWaterModel water, VehicleEngineModel engine, VehicleTickDataModel tickData, IHitBoxAccessModel hitBoxAccess)
		{
		}
	}
}
