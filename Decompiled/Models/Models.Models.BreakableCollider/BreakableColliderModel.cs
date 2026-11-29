using Framework.Replication.Data.Primitive;
using Models.Physics.PhysicsBodies;
using Models.References.BreakableCollider;

namespace Models.Models.BreakableCollider;

public class BreakableColliderModel
{
	private readonly IPrimitiveData<bool> _isBroken;

	public LocationBreakableColliderDescription Description { get; }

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

	public BreakableColliderModel(LocationBreakableColliderDescription description, IPrimitiveData<bool> isBroken, PhysicsBodyId bodyId)
	{
	}
}
