using System.Numerics;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Grenade;

namespace Models.Data;

public class GrenadeData : CompositeData
{
	public GrenadeDescription Description { get; }

	public IPrimitiveData<Vector3> SourcePosition { get; }

	public IPrimitiveData<Vector3> SourceVelocity { get; }

	public IPrimitiveData<long> SourceTs { get; }

	public IPrimitiveData<bool> IsSleeping { get; }

	public IPrimitiveData<bool> IsTriggered { get; }

	public PublicIdData OwnerPublicId { get; }

	public GrenadeData(GrenadeDescription description)
	{
	}
}
