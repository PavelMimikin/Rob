using System.Collections.Generic;
using System.Numerics;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Models.Door;
using Models.Models.DoorBreakableCollider;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;
using Models.References.Door;

namespace Models.Models.DoorInitialize;

public class DoorInitializeModel
{
	private readonly DoorModel _model;

	private readonly ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData<bool>> _breakableCollidersBrokenData;

	private readonly List<PhysicsBodyId> _colliderBodies;

	private readonly Dictionary<DoorColliderDescription, PhysicsBodyId> _colliderToBody;

	private readonly Dictionary<PhysicsBodyId, int> _breakableColliderBodyToIndex;

	private readonly Dictionary<int, PhysicsBodyId> _breakableColliderIndexToBody;

	private readonly Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> _breakableColliderToBody;

	private readonly Dictionary<DoorBreakableColliderDescription, int> _breakableColliderToIndex;

	private readonly HashSet<PhysicsBodyId> _interactIgnoreRigidBodies;

	private readonly Dictionary<int, Vector3> _breakableColliderIndexToPosition;

	private readonly List<DoorBreakableColliderModel> _breakableColliders;

	public DoorInitializeModel(DoorModel model, ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData<bool>> breakableCollidersBrokenData, List<PhysicsBodyId> colliderBodies, Dictionary<DoorColliderDescription, PhysicsBodyId> colliderToBody, Dictionary<PhysicsBodyId, int> breakableColliderBodyToIndex, Dictionary<int, PhysicsBodyId> breakableColliderIndexToBody, Dictionary<DoorBreakableColliderDescription, PhysicsBodyId> breakableColliderToBody, Dictionary<DoorBreakableColliderDescription, int> breakableColliderToIndex, HashSet<PhysicsBodyId> interactIgnoreRigidBodies, Dictionary<int, Vector3> breakableColliderIndexToPosition, List<DoorBreakableColliderModel> breakableColliders)
	{
	}

	public void Initialize(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, DoorStateDescription state, LocationDoorBaseDescription description)
	{
	}

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel)
	{
	}

	private PhysicsBodyId InitializeDoorCollider(PhysicsSceneModel physicsSceneModel, DoorColliderDescription collider, in Vector3 worldPosition, in Quaternion worldOrientation)
	{
		return default;
	}

	private PhysicsBodyId InitializeDoorBreakableCollider(PhysicsSceneModel physicsSceneModel, DoorBreakableColliderDescription collider, in Vector3 worldPosition, in Quaternion worldOrientation, out Vector3 colliderPosition)
	{
		colliderPosition = default;
		return default;
	}

	private PhysicsBodyId InitializeCollider(PhysicsSceneModel physicsSceneModel, int userType, in Vector3 worldPosition, in Quaternion worldOrientation, float width, float height, float length, byte surfaceType, int hitType, Vector3 localPosition, in Quaternion localRotation, out Vector3 colliderPosition)
	{
		colliderPosition = default;
		return default;
	}

	private void InitializeModels()
	{
	}
}
