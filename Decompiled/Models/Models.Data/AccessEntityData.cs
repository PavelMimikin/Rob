using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Access;

namespace Models.Data;

public class AccessEntityData : CompositeData
{
	public LocationAccessEntityDescription Description { get; }

	public IPrimitiveData<long> AccessGrantEndTs { get; }

	public IPrimitiveData<bool> IsAccessGranted { get; }

	public AccessEntityData(LocationAccessEntityDescription description)
	{
	}
}
