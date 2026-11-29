using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.Storage;

public class StorageBoxData : CompositeData
{
	public IPrimitiveData<bool> IsOpened { get; }

	public IPrimitiveData<bool> IsEmpty { get; }

	public BreachEntityData BreachData { get; }

	public StorageBoxData(BreachEntityData breachEntityData)
	{
	}
}
