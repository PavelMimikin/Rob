using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Container;

namespace Models.Data;

public class LootNodeData : CompositeData
{
	public IPrimitiveData<int> Steps { get; }

	public IPrimitiveData<UnlockStateDescription> UnlockState { get; }

	public IPrimitiveData<bool> IsEmpty { get; }
}
