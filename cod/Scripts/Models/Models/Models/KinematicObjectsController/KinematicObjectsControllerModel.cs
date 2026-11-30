using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Unit;
using Models.Data;
using Models.Models.DamageZone;
using Models.Models.InteractEntity;
using Models.Models.KinematicObject;
using Models.Models.KinematicObjectsControllerDestroy;
using Models.Models.KinematicObjectsControllerInitialize;
using Models.Models.KinematicObjectsControllerStateChangeCooldownModel;
using Models.Models.KinematicObjectsControllerStateChangeRequest;
using Models.Models.KinematicObjectsControllerStateModel;
using Models.Models.PositionModel;
using Models.Models.Request;
using Models.Models.TimelineDataModel;
using Models.Physics.PhysicsBodies;
using Models.References.KinematicObject;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Models.Models.KinematicObjectsController
{
	public class KinematicObjectsControllerModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KinematicObjectsControllerDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<KinematicObjectModel> _003CKinematicObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<PhysicsBodyId, KinematicObjectModel> _003CBodyIdToKinematicObject_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<int, DamageZoneModel> _003CKinematicObjectIndexToDamageZone_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KinematicObjectsControllerInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KinematicObjectsControllerDestroyModel _003CDestroy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KinematicObjectsControllerStateChangeRequestModel _003CStateChangeRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IKinematicObjectsControllerStateChangeCooldownModel _003CStateChangeCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RequestModel<Unit> _003CStateChangeByObstacleRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IKinematicObjectsControllerStateModel _003CState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITimelineDataModel<KinematicObjectsControllerTimelineData> _003CTimelineData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineSnapshotsData<KinematicObjectsControllerTimelineData> _003CSnapshots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineExtrapolationsData<KinematicObjectsControllerTimelineData> _003CExtrapolation_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return _003CIndex_003Ek__BackingField;
			}
		}

		public KinematicObjectsControllerDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IReadOnlyList<KinematicObjectModel> KinematicObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjects_003Ek__BackingField;
			}
		}

		public HashSet<PhysicsBodyId> InteractIgnoreBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreBodies_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<PhysicsBodyId, KinematicObjectModel> BodyIdToKinematicObject
		{
			[CompilerGenerated]
			get
			{
				return _003CBodyIdToKinematicObject_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<int, DamageZoneModel> KinematicObjectIndexToDamageZone
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjectIndexToDamageZone_003Ek__BackingField;
			}
		}

		public KinematicObjectsControllerInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public KinematicObjectsControllerDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}

		public IPositionModel Position
		{
			get
			{
				return null;
			}
		}

		public KinematicObjectsControllerStateChangeRequestModel StateChangeRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CStateChangeRequest_003Ek__BackingField;
			}
		}

		public IKinematicObjectsControllerStateChangeCooldownModel StateChangeCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CStateChangeCooldown_003Ek__BackingField;
			}
		}

		public RequestModel<Unit> StateChangeByObstacleRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CStateChangeByObstacleRequest_003Ek__BackingField;
			}
		}

		public IKinematicObjectsControllerStateModel State
		{
			[CompilerGenerated]
			get
			{
				return _003CState_003Ek__BackingField;
			}
		}

		public ITimelineDataModel<KinematicObjectsControllerTimelineData> TimelineData
		{
			[CompilerGenerated]
			get
			{
				return _003CTimelineData_003Ek__BackingField;
			}
		}

		public TimelineSnapshotsData<KinematicObjectsControllerTimelineData> Snapshots
		{
			[CompilerGenerated]
			get
			{
				return _003CSnapshots_003Ek__BackingField;
			}
		}

		public TimelineExtrapolationsData<KinematicObjectsControllerTimelineData> Extrapolation
		{
			[CompilerGenerated]
			get
			{
				return _003CExtrapolation_003Ek__BackingField;
			}
		}

		public IInteractEntityModel VehicleInteractEntityModel { get; internal set; }

		public IInteractEntityModel CharacterInteractEntityModel { get; internal set; }

		public KinematicObjectsControllerModel(int id, int index, KinematicObjectsControllerDescription description, KinematicObjectsControllerData data, bool buildTimelineModels, HashSet<PhysicsBodyId> interactIgnoreBodies)
		{
		}
	}
}
