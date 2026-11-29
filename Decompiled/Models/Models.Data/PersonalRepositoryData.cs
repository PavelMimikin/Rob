using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class PersonalRepositoryData : CompositeData
{
	public InventoryData Inventory { get; }

	public IPrimitiveData<int> LineCount { get; }

	public IPrimitiveData<int> TakeOnlyLinesCount { get; }
}
