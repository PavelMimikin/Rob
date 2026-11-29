using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Door;

namespace Models.Data.Settlement.Doors;

public class DatabaseDoorData : CompositeData
{
	public IPrimitiveData<DoorStateDescription> State { get; }
}
