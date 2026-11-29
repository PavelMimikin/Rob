using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.CashLootNode;

namespace Models.Data;

public class CashLootNodeData : CompositeData
{
	public LocationCashLootNodeDescription Description { get; }

	public IPrimitiveData<int> CashAmount { get; }

	public CashLootNodeData(LocationCashLootNodeDescription description)
	{
	}
}
