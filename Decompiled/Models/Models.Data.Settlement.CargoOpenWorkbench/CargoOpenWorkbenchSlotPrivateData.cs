using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.CargoOpenWorkbench;

public class CargoOpenWorkbenchSlotPrivateData : CompositeData
{
	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public IPrimitiveData<int> DynamicLineCount { get; }

	public CargoOpenWorkbenchSlotPrivateData()
	{
	}

	public CargoOpenWorkbenchSlotPrivateData(CargoOpenWorkbenchSlotDatabaseData slotDatabaseData)
	{
	}
}
