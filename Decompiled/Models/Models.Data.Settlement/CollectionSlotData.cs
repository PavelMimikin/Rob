using Framework.Replication.Data;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;
using Models.References.Collection;

namespace Models.Data.Settlement;

public class CollectionSlotData : CompositeData
{
	public IPrimitiveData<CollectionDescription> Description { get; }

	public ListData<IPrimitiveData<CollectionDescription>> LastSelectedCollections { get; }

	public IPrimitiveData<long> RefreshCooldownEndTs { get; }
}
