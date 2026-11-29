using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Settlement;
using Models.Data.Settlement.Builder;
using Models.Data.Settlement.Loot;
using Models.References;
using Models.References.Builder;

namespace Models.Data;

public class PlotData : CompositeData
{
	public PlotSlotDescription PlotSlotDescription { get; }

	public IPrimitiveData<long> OwnerPublicId { get; }

	public ClanBonusData ClanBonus { get; }

	public IPrimitiveData<long> VipEndTs { get; }

	public IPrimitiveData<MainBuildingDescription> MainBuildingSlot { get; }

	public IPrimitiveData<CompoundWallDescription> CompoundWallSlot { get; }

	public ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData<OutbuildingDescription>> OutbuildingSlots { get; }

	public MainBuildingData MainBuilding { get; }

	public ReferenceMapData<OutbuildingSlotDescription, OutbuildingData> Outbuildings { get; }

	public CompoundWallData CompoundWall { get; }

	public BuildingLootData MainBuildingLoot { get; }

	public ReferenceMapData<OutbuildingSlotDescription, BuildingLootData> OutbuildingLoots { get; }

	public BuildingLootData CompoundWallLoot { get; }

	public IPrimitiveData<long> ChangeBuildingExpiringResourceTs { get; }

	public IPrimitiveData<int> ChangeBuildingExpiringResourceAmount { get; }

	public IPrimitiveData<long> ChangeFurnitureExpiringResourceTs { get; }

	public IPrimitiveData<int> ChangeFurnitureExpiringResourceAmount { get; }

	public static PlotData BuildServer(PlotSlotDescription plotSlotDescription, SettlementPlotCommonPartData settlementPlotCommonPartData, SettlementPlotDatabasePartData settlementPlotDatabasePartData)
	{
		return null;
	}

	public static PlotData BuildClient(PlotSlotDescription plotSlotDescription)
	{
		return null;
	}

	private PlotData(PlotSlotDescription plotSlotDescription, IPrimitiveData<long> ownerPublicId, ClanBonusData clanBonus, IPrimitiveData<long> vipEndTs, IPrimitiveData<MainBuildingDescription> mainBuildingSlot, IPrimitiveData<CompoundWallDescription> compoundWallSlot, ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData<OutbuildingDescription>> outbuildingSlots, MainBuildingData mainBuilding, ReferenceMapData<OutbuildingSlotDescription, OutbuildingData> outbuildings, CompoundWallData compoundWall, BuildingLootData mainBuildingLoot, ReferenceMapData<OutbuildingSlotDescription, BuildingLootData> outbuildingLoots, BuildingLootData compoundWallLoot)
	{
	}
}
