using Models.Models.BattleDataCollections;
using Models.Models.ChangeSubscribeEntity;
using Models.Models.Content;
using Models.Models.InteractRaycast;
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
using Models.Models.WorldWaterZonesModel;
using Models.Physics.BroadPhase.BroadPhaseCallbacks;
using Models.Physics.NarrowPhase.NarrowPhaseCallbacks;
using Models.References.Location;

namespace Models.Models.WorldModel
{
	public interface IWorldModel
	{
		LocationDescription Location { get; }

		ContentCacheModel ContentCache { get; }

		PhysicsSceneModel PhysicsScene { get; }

		IRegularGrids Grids { get; }

		IBattleDataCollections BattleDataCollections { get; }

		WorldEntitiesModel WorldEntitiesModel { get; }

		PhysicsBodiesModel PhysicsBodies { get; }

		TeleportWorldModel Teleport { get; }

		EventWorldModel Event { get; }

		SafeZoneWorldModel SafeZone { get; }

		VehiclesWorldModel Vehicles { get; }

		IWorldWaterZonesModel WaterZones { get; }

		IWorldInterruptModel WorldInterruptModel { get; }

		RaycastModel RaycastModel { get; }

		SphereCastModel SphereCastModel { get; }

		ChangeSubscribeEntityModel ChangeSubscribeEntityModel { get; }

		InteractRaycastModel InteractRaycastModel { get; }

		IBroadPhaseCallback PhysicsBroadPhaseCallback { get; }

		INarrowPhaseCallback PhysicsNarrowPhaseCallback { get; }
	}
}
