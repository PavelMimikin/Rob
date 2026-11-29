using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Data;

public class CargoData : CompositeData
{
	public IPrimitiveData<CargoDescription> Description { get; }

	public IPrimitiveData<int> CumulativePoints { get; }
}
