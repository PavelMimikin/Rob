using System.Collections.Generic;
using Models.Models.PhysicsScene;
using Models.Models.Shelving;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.Utils.Data.Colliders;

namespace Models.Models.ShelvingDestroy
{
	public class ShelvingDestroyModel
	{
		private readonly ShelvingModel _model;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		private readonly CollidersIdData _collidersIdData;

		public ShelvingDestroyModel(ShelvingModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
		{
		}

		public void Destroy(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		private void DestroyModel(WorldEntitiesModel worldEntitiesModel)
		{
		}

		private void DestroyPhysics(PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
