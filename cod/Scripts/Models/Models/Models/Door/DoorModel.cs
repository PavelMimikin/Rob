using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.Models.BreakableColliderBreakEvents;
using Models.Models.BreakableColliderHits;
using Models.Models.CooldownModel;
using Models.Models.DescriptionModel;
using Models.Models.DoorBreakableCollider;
using Models.Models.DoorBreakableColliderPositions;
using Models.Models.DoorDestroy;
using Models.Models.DoorInitialize;
using Models.Models.DoorPhysics;
using Models.Models.DoorPhysicsBodies;
using Models.Models.DoorState;
using Models.Models.EventModel;
using Models.Models.Events;
using Models.Models.InteractPosition;
using Models.Models.OpenCloseRequest;
using Models.Models.ShotEvents;
using Models.Physics.PhysicsBodies;
using Models.References.Door;

namespace Models.Models.Door
{
	public class DoorModel
	{
		[CompilerGenerated]
		private readonly DescriptionModel<LocationDoorBaseDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DoorInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DoorDestroyModel _003CDestroy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DoorPhysicsBodiesModel _003CBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DoorStateModel _003CState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractPositionModel _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DoorPhysicsModel _003CDoorPhysicsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OpenCloseRequestModel _003COpenCloseRequestModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventModel _003CStateChanged_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DoorStateChangeCooldownModel _003CStateChangeCooldown_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotEventsModel _003CShotEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreakableColliderBreakEventsModel _003CBreakEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.List<DoorBreakableColliderModel> _003CBreakableColliderModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreakableColliderHitsModel<DoorBreakableColliderDescription> _003CBreakableColliderHits_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DoorBreakableColliderPositionsModel _003CBreakableColliderPositionsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EventsModel _003CEvents_003Ek__BackingField;

		public int Id
		{
			get
			{
				return 0;
			}
		}

		public DescriptionModel<LocationDoorBaseDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public DoorInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public DoorDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}

		public DoorPhysicsBodiesModel Bodies
		{
			[CompilerGenerated]
			get
			{
				return _003CBodies_003Ek__BackingField;
			}
		}

		public DoorStateModel State
		{
			[CompilerGenerated]
			get
			{
				return _003CState_003Ek__BackingField;
			}
		}

		public InteractPositionModel Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public DoorPhysicsModel DoorPhysicsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorPhysicsModel_003Ek__BackingField;
			}
		}

		public OpenCloseRequestModel OpenCloseRequestModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenCloseRequestModel_003Ek__BackingField;
			}
		}

		public IEventModel StateChanged
		{
			[CompilerGenerated]
			get
			{
				return _003CStateChanged_003Ek__BackingField;
			}
		}

		public DoorStateChangeCooldownModel StateChangeCooldown
		{
			[CompilerGenerated]
			get
			{
				return _003CStateChangeCooldown_003Ek__BackingField;
			}
		}

		public ShotEventsModel ShotEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CShotEvents_003Ek__BackingField;
			}
		}

		public BreakableColliderBreakEventsModel BreakEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakEvents_003Ek__BackingField;
			}
		}

		public ReadOnly.List<DoorBreakableColliderModel> BreakableColliderModels
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableColliderModels_003Ek__BackingField;
			}
		}

		public BreakableColliderHitsModel<DoorBreakableColliderDescription> BreakableColliderHits
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableColliderHits_003Ek__BackingField;
			}
		}

		public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreRigidBodies_003Ek__BackingField;
			}
		}

		public DoorBreakableColliderPositionsModel BreakableColliderPositionsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableColliderPositionsModel_003Ek__BackingField;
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

		public DoorModel(IPrimitiveData<DoorStateDescription> state, IPrimitiveData<long> lastStateChangeTs, ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData<bool>> breakableCollidersBroken, DictionaryData<int, BreakableColliderHitData> breakableCollidersHits)
		{
		}
	}
}
