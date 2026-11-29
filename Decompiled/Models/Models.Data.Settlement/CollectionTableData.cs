using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Cargo;
using Models.References.Collection;

namespace Models.Data.Settlement;

public class CollectionTableData : CompositeData
{
	public ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> Slots { get; }

	public IPrimitiveData<CargoDescription> Reward { get; }

	public ReferenceMapData<CollectionTableUpgradeSlotDescription, IPrimitiveData<bool>> UpgradeSlots { get; }
}
