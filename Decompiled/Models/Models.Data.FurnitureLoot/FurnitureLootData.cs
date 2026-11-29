using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.FurnitureLoot;

public class FurnitureLootData : CompositeData
{
	public IPrimitiveData<float> X { get; }

	public IPrimitiveData<float> Y { get; }

	public IPrimitiveData<float> Z { get; }

	public IPrimitiveData<int> SpawnTickIndex { get; }

	public IPrimitiveData<bool> HasCargo { get; }

	public IPrimitiveData<long> OwnerPublicId { get; }
}
