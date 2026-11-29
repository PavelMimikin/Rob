using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Data.Settlement.CargoOpenWorkbench;

public class CargoOpenWorkbenchSlotDatabaseData : CompositeData
{
	public IPrimitiveData<CargoDescription> Cargo { get; }

	public IPrimitiveData<long> EndTs { get; }

	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public IPrimitiveData<int> CumulativePoints { get; }

	public IPrimitiveData<int> DynamicLineCount { get; }
}
