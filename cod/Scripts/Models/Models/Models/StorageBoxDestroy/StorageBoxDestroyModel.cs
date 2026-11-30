using System.Collections.Generic;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.StorageBox;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.Utils.Data.Colliders;

namespace Models.Models.StorageBoxDestroy
{
	public class StorageBoxDestroyModel
	{
		private readonly StorageBoxModel _model;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		private readonly CollidersIdData _collidersIdData;

		public StorageBoxDestroyModel(StorageBoxModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
		{
		}

		public void Destroy(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void DestroyModel(WorldEntitiesModel worldEntitiesModel)
		{
		}

		private void DestroyPhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
