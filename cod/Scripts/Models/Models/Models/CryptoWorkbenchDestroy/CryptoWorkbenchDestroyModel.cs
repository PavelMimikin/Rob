using System.Collections.Generic;
using Models.Models.CryptoWorkbenchModel;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.Utils.Data.Colliders;

namespace Models.Models.CryptoWorkbenchDestroy
{
	public class CryptoWorkbenchDestroyModel
	{
		private readonly CryptoWorkbenchPublicModel _model;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		private readonly CollidersIdData _collidersIdData;

		public CryptoWorkbenchDestroyModel(CryptoWorkbenchPublicModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
		{
		}

		public void Destroy(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel)
		{
		}

		private void DestroyPhysics(PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
