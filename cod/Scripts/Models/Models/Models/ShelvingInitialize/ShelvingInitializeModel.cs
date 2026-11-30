using System.Collections.Generic;
using Models.Models.PhysicsScene;
using Models.Models.Shelving;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Location;
using Models.References.Shelving;
using Models.Utils.Data.Colliders;

namespace Models.Models.ShelvingInitialize
{
	public class ShelvingInitializeModel
	{
		private readonly ShelvingModel _model;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		private readonly CollidersIdData _collidersIdData;

		public ShelvingInitializeModel(ShelvingModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, ShelvingDescription description, OrientedPoint orientedPoint, ShelvingEntityIds entityIds)
		{
		}

		private void InitializeModel(WorldEntitiesModel worldEntitiesModel)
		{
		}

		private void InitializePhysics(PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
