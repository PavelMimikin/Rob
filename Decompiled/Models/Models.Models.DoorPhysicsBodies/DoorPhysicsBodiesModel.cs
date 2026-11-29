using System.Collections.Generic;
using Models.Physics.PhysicsBodies;

namespace Models.Models.DoorPhysicsBodies;

public class DoorPhysicsBodiesModel
{
	private readonly List<PhysicsBodyId> _colliderBodies;

	private readonly Dictionary<PhysicsBodyId, int> _breakableColliderBodyToIndex;

	private readonly Dictionary<int, PhysicsBodyId> _breakableColliderIndexToBody;

	public int CollidersCount => 0;

	public IEnumerable<PhysicsBodyId> CollidersBodies => null;

	public int BreakableCollidersCount => 0;

	public IEnumerable<PhysicsBodyId> BreakableCollidersBodies => null;

	public DoorPhysicsBodiesModel(List<PhysicsBodyId> colliderBodies, Dictionary<PhysicsBodyId, int> breakableColliderBodyToIndex, Dictionary<int, PhysicsBodyId> breakableColliderIndexToBody)
	{
	}

	public bool TryGetBreakableColliderBodyByIndex(int index, out PhysicsBodyId bodyId)
	{
		bodyId = default;
		return false;
	}

	public bool TryGetBreakableColliderIndexByBody(PhysicsBodyId bodyId, out int index)
	{
		index = default;
		return false;
	}
}
