using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.VehicleLoot;

public class VehicleLootData : CompositeData
{
	public IPrimitiveData<int> SpawnTickIndex { get; }

	public IPrimitiveData<float> X { get; }

	public IPrimitiveData<float> Y { get; }

	public IPrimitiveData<float> Z { get; }

	public IPrimitiveData<bool> HasCargo { get; }
}
