using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Settlement.Doors;
using Models.References.Door;

namespace Models.Data;

public class BuilderDoorData : CompositeData
{
	public IPrimitiveData<DoorStateDescription> State { get; }

	public IPrimitiveData<long> LastStateChangeTs { get; }

	public BuilderDoorData(DatabaseDoorData data)
	{
	}
}
