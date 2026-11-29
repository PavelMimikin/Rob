using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Cargo;
using Models.References.Location;

namespace Models.Data;

public class LocationEventData : CompositeData
{
	public IPrimitiveData<LocationEventDescription> Description { get; }

	public IPrimitiveData<long> StartTs { get; }

	public IPrimitiveData<LocationEventCargoSpawnPointDescription> LocationEventCargo { get; }

	public IPrimitiveData<int> LocationEventContainerEntity { get; }

	public LocationEventData(LocationDescription location)
	{
	}
}
