using System.Collections.Generic;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.StorageBox;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Location;
using Models.References.Storage;
using Models.Utils.Data.Colliders;

namespace Models.Models.StorageBoxInitialize
{
	public class StorageBoxInitializeModel
	{
		private readonly StorageBoxModel _model;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		private readonly CollidersIdData _collidersIdData;

		public StorageBoxInitializeModel(StorageBoxModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, StorageDescription description, OrientedPoint orientedPoint, StorageEntityIds entityIds)
		{
		}

		private void InitializeModel(WorldEntitiesModel worldEntitiesModel)
		{
		}

		private void InitializePhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
