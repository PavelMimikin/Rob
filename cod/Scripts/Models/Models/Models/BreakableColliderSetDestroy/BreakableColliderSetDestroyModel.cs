using System.Collections.Generic;
using Models.Data;
using Models.Models.BreakableCollider;
using Models.Models.BreakableColliderSet;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.References.BreakableCollider;

namespace Models.Models.BreakableColliderSetDestroy
{
	public class BreakableColliderSetDestroyModel
	{
		private readonly BreakableColliderSetData _data;

		private readonly BreakableColliderSetModel _model;

		private readonly List<BreakableColliderModel> _breakableColliders;

		private readonly Dictionary<LocationBreakableColliderDescription, int> _breakableColliderToIndex;

		public BreakableColliderSetDestroyModel(BreakableColliderSetData data, BreakableColliderSetModel model, List<BreakableColliderModel> breakableColliders, Dictionary<LocationBreakableColliderDescription, int> breakableColliderToIndex)
		{
		}

		public void DestroyServer(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void DestroyClient(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
