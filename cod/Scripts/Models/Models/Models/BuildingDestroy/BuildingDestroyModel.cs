using System.Collections.Generic;
using Models.Models.AccessEntity;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;
using Models.Utils.Data.Colliders;
using Models.Utils.Pool;

namespace Models.Models.BuildingDestroy
{
	public class BuildingDestroyModel
	{
		private readonly List<PhysicsBodyId> _cameraBodies;

		private readonly List<PhysicsBodyId> _vigilantNpcsBodies;

		private readonly List<PhysicsBodyId> _triggerZoneBodies;

		private readonly List<CollidersIdData> _staticLootCollidersIdData;

		private readonly List<CollidersIdData> _randomLootCollidersIdData;

		private readonly Pool<CollidersIdData> _collidersIdDataPool;

		private readonly List<AccessEntityModel> _accessEntities;

		public BuildingDestroyModel(List<PhysicsBodyId> cameraBodies, List<PhysicsBodyId> vigilantNpcsBodies, List<PhysicsBodyId> triggerZoneBodies, List<CollidersIdData> staticLootCollidersIdData, List<CollidersIdData> randomLootCollidersIdData, Pool<CollidersIdData> collidersIdDataPool, List<AccessEntityModel> accessEntities)
		{
		}

		public void Destroy(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void DestroyCameras(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void DestroyVigilantNpcs(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void DestroyStaticLootObjects(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void DestroyRandomLootObjects(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void DestroyAccessEntities(PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
