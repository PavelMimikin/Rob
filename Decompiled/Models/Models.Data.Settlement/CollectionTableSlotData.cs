using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Collection;

namespace Models.Data.Settlement;

public class CollectionTableSlotData : CompositeData
{
	public CollectionSlotData CollectionSlot { get; }

	public ReferenceMapData<CollectionItemSlotDescription, IPrimitiveData<int>> Items { get; }
}
