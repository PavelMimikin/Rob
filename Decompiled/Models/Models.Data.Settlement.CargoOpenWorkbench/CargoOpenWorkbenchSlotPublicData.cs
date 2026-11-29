using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Data.Settlement.CargoOpenWorkbench;

public class CargoOpenWorkbenchSlotPublicData : CompositeData
{
	public IPrimitiveData<CargoDescription> Cargo { get; }

	public IPrimitiveData<int> CumulativePoints { get; }

	public IPrimitiveData<long> EndTs { get; }

	public CargoOpenWorkbenchSlotPublicData()
	{
	}

	public CargoOpenWorkbenchSlotPublicData(CargoOpenWorkbenchSlotDatabaseData slotDatabaseData)
	{
	}
}
