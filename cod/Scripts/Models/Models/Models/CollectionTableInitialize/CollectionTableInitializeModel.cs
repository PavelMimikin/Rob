using System.Collections.Generic;
using Models.Models.CollectionTableModel;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Collection;
using Models.References.Location;
using Models.Utils.Data.Colliders;

namespace Models.Models.CollectionTableInitialize
{
	public class CollectionTableInitializeModel
	{
		private readonly ICollectionTableModel _model;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds;

		private readonly CollidersIdData _collidersIdData;

		public CollectionTableInitializeModel(ICollectionTableModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData)
		{
		}

		public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, CollectionTableDescription description, OrientedPoint orientedPoint, CollectionTableEntityIds entityIds, OutbuildingSlotDescription outbuildingSlot)
		{
		}

		private void InitializeModel(WorldEntitiesModel worldEntitiesModel, OutbuildingSlotDescription outbuildingSlot)
		{
		}

		private void InitializePhysics(PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
