using Framework.Replication.Data.Primitive;
using Models.Physics.PhysicsBodies;
using Models.References.Door;

namespace Models.Models.DoorBreakableCollider;

public class DoorBreakableColliderModel
{
	private readonly IPrimitiveData<bool> _isBroken;

	public DoorBreakableColliderDescription Description { get; }

	public PhysicsBodyId BodyId { get; }

	public bool IsBroken
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public DoorBreakableColliderModel(DoorBreakableColliderDescription description, IPrimitiveData<bool> isBroken, PhysicsBodyId bodyId)
	{
	}
}
