using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.BreakableCollider;

namespace Models.Data;

public class BreakableColliderHitData : CompositeData
{
	public IPrimitiveData<int> LocalPositionX { get; }

	public IPrimitiveData<int> LocalPositionY { get; }

	public IPrimitiveData<int> LocalPositionZ { get; }

	public IPrimitiveData<int> LocalDirectionX { get; }

	public IPrimitiveData<int> LocalDirectionY { get; }

	public IPrimitiveData<int> LocalDirectionZ { get; }

	public IPrimitiveData<BreakableColliderHitTypeDescription> Type { get; }
}
