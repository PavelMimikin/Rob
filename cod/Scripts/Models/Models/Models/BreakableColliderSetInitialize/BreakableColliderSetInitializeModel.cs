using System.Collections.Generic;
using Models.Data;
using Models.Models.BreakableCollider;
using Models.Models.BreakableColliderSet;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.BreakableCollider;

namespace Models.Models.BreakableColliderSetInitialize
{
	public class BreakableColliderSetInitializeModel
	{
		private readonly BreakableColliderSetData _data;

		private readonly BreakableColliderSetModel _model;

		private readonly List<BreakableColliderModel> _breakableColliders;

		private readonly Dictionary<LocationBreakableColliderDescription, int> _breakableColliderToIndex;

		public BreakableColliderSetInitializeModel(BreakableColliderSetData data, BreakableColliderSetModel model, List<BreakableColliderModel> breakableColliders, Dictionary<LocationBreakableColliderDescription, int> breakableColliderToIndex)
		{
		}

		public void InitializeServer(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		public void InitializeClient(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private PhysicsBodyId InitializeCollider(PhysicsSceneModel physicsSceneModel, LocationBreakableColliderDescription locationBreakableCollider)
		{
			return default(PhysicsBodyId);
		}
	}
}
