using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Data;

public class CargoDroppedData : CompositeData
{
	public CargoDescription Description { get; }

	public IPrimitiveData<int> CumulativePoints { get; }

	public IPrimitiveData<int> SpawnTickIndex { get; }

	public IPrimitiveData<float> X { get; }

	public IPrimitiveData<float> Y { get; }

	public IPrimitiveData<float> Z { get; }

	public IPrimitiveData<int> RySector { get; }

	public CargoDroppedData(CargoDescription description)
	{
	}
}
