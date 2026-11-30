using System.Runtime.CompilerServices;
using Models.Models.BattleDataCollections;
using Models.Models.BattlePartiesUnreleasedSlots;
using Models.Models.ChangeSubscribeEntity;
using Models.Models.ClanBattleCharacterTeamModel;
using Models.Models.Content;
using Models.Models.InteractRaycast;
using Models.Models.LocationBounds;
using Models.Models.OccupiedCharacterSlots;
using Models.Models.Parties;
using Models.Models.PartiesVehicles;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;
using Models.Models.RegularGrids;
using Models.Models.SphereCast;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.Models.WorldModel.EventWorld;
using Models.Models.WorldModel.SafeZoneWorld;
using Models.Models.WorldModel.TeleportWorld;
using Models.Models.WorldModel.VehiclesWorld;
using Models.Models.WorldTickData;
using Models.Models.WorldWaterZonesModel;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.NarrowPhase.NarrowPhaseCallbacks;
using Models.References;
using Models.References.Location;

namespace Models.Models.WorldModel
{
	public class WorldModel : IWorldModel
	{
		[CompilerGenerated]
		private readonly LocationDescription _003CLocation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IRegularGrids _003CGrids_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ContentCacheModel _003CContentCache_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsSceneModel _003CPhysicsScene_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBattleDataCollections _003CBattleDataCollections_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WorldEntitiesModel _003CWorldEntitiesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsBodiesModel _003CPhysicsBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TeleportWorldModel _003CTeleport_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EventWorldModel _003CEvent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SafeZoneWorldModel _003CSafeZone_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehiclesWorldModel _003CVehicles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IWorldWaterZonesModel _003CWaterZones_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IWorldInterruptModel _003CWorldInterruptModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RaycastModel _003CRaycastModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SphereCastModel _003CSphereCastModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChangeSubscribeEntityModel _003CChangeSubscribeEntityModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractRaycastModel _003CInteractRaycastModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IBroadPhaseCallback _003CPhysicsBroadPhaseCallback_003Ek__BackingField;

		[CompilerGenerated]
		private readonly INarrowPhaseCallback _003CPhysicsNarrowPhaseCallback_003Ek__BackingField;

		public LocationDescription Location
		{
			[CompilerGenerated]
			get
			{
				return _003CLocation_003Ek__BackingField;
			}
		}

		public IRegularGrids Grids
		{
			[CompilerGenerated]
			get
			{
				return _003CGrids_003Ek__BackingField;
			}
		}

		public ContentCacheModel ContentCache
		{
			[CompilerGenerated]
			get
			{
				return _003CContentCache_003Ek__BackingField;
			}
		}

		public PhysicsSceneModel PhysicsScene
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsScene_003Ek__BackingField;
			}
		}

		public IBattleDataCollections BattleDataCollections
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleDataCollections_003Ek__BackingField;
			}
		}

		public WorldEntitiesModel WorldEntitiesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWorldEntitiesModel_003Ek__BackingField;
			}
		}

		public PhysicsBodiesModel PhysicsBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsBodies_003Ek__BackingField;
			}
		}

		public TeleportWorldModel Teleport
		{
			[CompilerGenerated]
			get
			{
				return _003CTeleport_003Ek__BackingField;
			}
		}

		public EventWorldModel Event
		{
			[CompilerGenerated]
			get
			{
				return _003CEvent_003Ek__BackingField;
			}
		}

		public SafeZoneWorldModel SafeZone
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeZone_003Ek__BackingField;
			}
		}

		public VehiclesWorldModel Vehicles
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicles_003Ek__BackingField;
			}
		}

		public IWorldWaterZonesModel WaterZones
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterZones_003Ek__BackingField;
			}
		}

		public IWorldInterruptModel WorldInterruptModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWorldInterruptModel_003Ek__BackingField;
			}
		}

		public RaycastModel RaycastModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRaycastModel_003Ek__BackingField;
			}
		}

		public SphereCastModel SphereCastModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSphereCastModel_003Ek__BackingField;
			}
		}

		public ChangeSubscribeEntityModel ChangeSubscribeEntityModel
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeSubscribeEntityModel_003Ek__BackingField;
			}
		}

		public InteractRaycastModel InteractRaycastModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractRaycastModel_003Ek__BackingField;
			}
		}

		public IBroadPhaseCallback PhysicsBroadPhaseCallback
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsBroadPhaseCallback_003Ek__BackingField;
			}
		}

		public INarrowPhaseCallback PhysicsNarrowPhaseCallback
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsNarrowPhaseCallback_003Ek__BackingField;
			}
		}

		public WorldModel(PhysicsSceneModel physicsScene, LocationDescription location, IRegularGrids grids, global::Models.Models.WorldTickData.WorldTickData worldTickData, IParties parties, BattleModeDescription battleMode, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel, PartiesVehiclesModel partiesVehiclesModel, LocationBoundsModel locationBoundsModel, BattlePartiesUnreleasedSlotsModel partiesUnreleasedSlotsModel, ContentCacheModel contentCache)
		{
		}
	}
}
