using System.Collections.Generic;
using System.Numerics;
using Models.Models.Door;
using Models.Models.DoorBreakableCollider;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.Physics.PhysicsBodies;
using Models.References.Door;

namespace Models.Models.DoorDestroy
{
	public class DoorDestroyModel
	{
		private readonly DoorModel _model;

		private readonly List<PhysicsBodyId> _colliderBodies;

		private readonly Dictionary<DoorColliderDescription, PhysicsBodyId> _colliderToBody;

		private readonly Dictionary<PhysicsBodyId, int> _breakableColliderBodyToIndex;

		private readonly Dictionary<int, PhysicsBodyId> _breakableColliderIndexToBody;

		private readonly Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> _breakableColliderToBody;

		private readonly Dictionary<DoorBreakableColliderDescription, int> _breakableColliderToIndex;

		private readonly HashSet<PhysicsBodyId> _interactIgnoreRigidBodies;

		private readonly Dictionary<int, Vector3> _breakableColliderIndexToPosition;

		private readonly List<DoorBreakableColliderModel> _breakableColliders;

		public DoorDestroyModel(DoorModel model, List<PhysicsBodyId> colliderBodies, Dictionary<DoorColliderDescription, PhysicsBodyId> colliderToBody, Dictionary<PhysicsBodyId, int> breakableColliderBodyToIndex, Dictionary<int, PhysicsBodyId> breakableColliderIndexToBody, Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> breakableColliderToBody, Dictionary<DoorBreakableColliderDescription, int> breakableColliderToIndex, HashSet<PhysicsBodyId> interactIgnoreRigidBodies, Dictionary<int, Vector3> breakableColliderIndexToPosition, List<DoorBreakableColliderModel> breakableColliders)
		{
		}

		public void Destroy(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}

		private void DestroyPhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
		{
		}
	}
}
