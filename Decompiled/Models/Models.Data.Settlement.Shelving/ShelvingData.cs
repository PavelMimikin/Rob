using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.Shelving;

public class ShelvingData : CompositeData
{
	public IPrimitiveData<bool> IsOpened { get; }

	public CargoInventoryData CargoInventory { get; }

	public BreachEntityData BreachData { get; }

	public ShelvingData(DatabaseShelvingData data)
	{
	}
}
