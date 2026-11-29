using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class ContainerEntityInventoryData : CompositeData
{
	public InventoryData Inventory { get; }

	public InventoryRevealIdData InventoryRevealId { get; }

	public IPrimitiveData<int> DynamicLineCount { get; }
}
