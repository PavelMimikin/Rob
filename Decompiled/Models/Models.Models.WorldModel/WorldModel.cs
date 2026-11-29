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

namespace Models.Models.WorldModel;

public class WorldModel : IWorldModel
{
	public LocationDescription Location { get; }

	public IRegularGrids Grids { get; }

	public ContentCacheModel ContentCache { get; }

	public PhysicsSceneModel PhysicsScene { get; }

	public IBattleDataCollections BattleDataCollections { get; }

	public WorldEntitiesModel WorldEntitiesModel { get; }

	public PhysicsBodiesModel PhysicsBodies { get; }

	public TeleportWorldModel Teleport { get; }

	public EventWorldModel Event { get; }

	public SafeZoneWorldModel SafeZone { get; }

	public VehiclesWorldModel Vehicles { get; }

	public IWorldWaterZonesModel WaterZones { get; }

	public IWorldInterruptModel WorldInterruptModel { get; }

	public RaycastModel RaycastModel { get; }

	public SphereCastModel SphereCastModel { get; }

	public ChangeSubscribeEntityModel ChangeSubscribeEntityModel { get; }

	public InteractRaycastModel InteractRaycastModel { get; }

	public IBroadPhaseCallback PhysicsBroadPhaseCallback { get; }

	public INarrowPhaseCallback PhysicsNarrowPhaseCallback { get; }

	public WorldModel(PhysicsSceneModel physicsScene, LocationDescription location, IRegularGrids grids, global::Models.Models.WorldTickData.WorldTickData worldTickData, IParties parties, BattleModeDescription battleMode, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel, PartiesVehiclesModel partiesVehiclesModel, LocationBoundsModel locationBoundsModel, BattlePartiesUnreleasedSlotsModel partiesUnreleasedSlotsModel, ContentCacheModel contentCache)
	{
	}
}
