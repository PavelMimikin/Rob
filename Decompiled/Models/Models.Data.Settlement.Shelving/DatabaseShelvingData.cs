using Framework.Replication.Data;

namespace Models.Data.Settlement.Shelving;

public class DatabaseShelvingData : CompositeData
{
	public CargoInventoryData CargoInventory { get; }

	public BreachEntityData BreachData { get; }
}
