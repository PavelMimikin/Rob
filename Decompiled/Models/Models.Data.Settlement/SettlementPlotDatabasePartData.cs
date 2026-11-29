using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Settlement.Builder;
using Models.Data.Settlement.Doors;
using Models.Data.Settlement.Loot;
using Models.References.Builder;
using Models.References.Collection;

namespace Models.Data.Settlement;

public class SettlementPlotDatabasePartData : CompositeData
{
	public IPrimitiveData<string> OwnerPrivateId { get; }

	public ReferenceMapData<CollectionTableSlotDescription, CollectionSlotData> CollectionTableSlots { get; }

	public ClanBonusData ClanBonus { get; }

	public IPrimitiveData<long> VipEndTs { get; }

	public DatabaseMainBuildingData MainBuilding { get; }

	public DatabaseCompoundWallData CompoundWall { get; }

	public ReferenceMapData<OutbuildingSlotDescription, DatabaseOutbuildingData> Outbuildings { get; }

	public DatabaseBuilderLootData MainBuildingLoot { get; }

	public ReferenceMapData<OutbuildingSlotDescription, DatabaseBuilderLootData> OutbuildingLoots { get; }

	public DatabaseBuilderLootData CompoundWallLoot { get; }

	public DatabaseKinematicObjectsControllersData KinematicObjectsControllers { get; }

	public IPrimitiveData<string> EvictorPrivateId { get; }
}
