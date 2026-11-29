using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Data;

public class LocationEventCargoData : CompositeData
{
	public LocationEventCargoSpawnPointDescription Description { get; }

	public IPrimitiveData<bool> IsActive { get; }

	public IPrimitiveData<bool> IsOpened { get; }

	public LocationEventCargoData(LocationEventCargoSpawnPointDescription description)
	{
	}
}
