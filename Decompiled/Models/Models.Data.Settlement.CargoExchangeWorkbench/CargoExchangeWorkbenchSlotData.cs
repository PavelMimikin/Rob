using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Data.Settlement.CargoExchangeWorkbench;

public class CargoExchangeWorkbenchSlotData : CompositeData
{
	public IPrimitiveData<CargoDescription> Cargo { get; }

	public IPrimitiveData<long> EndTs { get; }

	public IPrimitiveData<int> CumulativePoints { get; }
}
