using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Vehicle;

public class VehicleSeatData : CompositeData
{
	public IPrimitiveData<bool> Occupied { get; }

	public IPrimitiveData<int> EntityId { get; }
}
