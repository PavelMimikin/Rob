using System.Collections.Generic;
using Models.References.SettlementBuilding;

namespace Models.References.Realm;

public class RealmMapVersionComputedConfig
{
	public IReadOnlyDictionary<SectorDescription, SectorParams> SectorParams { get; }

	public IReadOnlyDictionary<TierDescription, TierParams> TierParams { get; }

	public IReadOnlyDictionary<SettlementBuildingDescription, SettlementBuildingParams> SettlementBuildingParams { get; }

	public RealmSectorsConfig SectorsConfig { get; }

	public IReadOnlyDictionary<SectorDescription, IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingBonusDescription>>> SettlementBonuses { get; }

	public IReadOnlyDictionary<TierDescription, InventoryItemsPrice> PlotWithBuildingItemsPrices { get; }

	public IReadOnlyDictionary<TierDescription, InventoryItemsPrice> SettlementWithBuildingItemsPrices { get; }

	public RealmMapVersionComputedConfig(Dictionary<SectorDescription, SectorParams> sectorParams, Dictionary<TierDescription, TierParams> tierParams, Dictionary<SettlementBuildingDescription, SettlementBuildingParams> settlementBuildingParams, Dictionary<SectorDescription, IReadOnlyList<SectorDescription>> sectorNeighbours)
	{
	}

	private static RealmSectorsConfig BuildSectorsConfig(Dictionary<SectorDescription, IReadOnlyList<SectorDescription>> sectorNeighbours)
	{
		return null;
	}

	private static IReadOnlyDictionary<SectorDescription, IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingBonusDescription>>> BuildSettlementBonuses(Dictionary<SectorDescription, SectorParams> sectorParams, Dictionary<SettlementBuildingDescription, SettlementBuildingParams> settlementBuildingParams)
	{
		return null;
	}

	private static IReadOnlyDictionary<TierDescription, InventoryItemsPrice> BuildPlotWithBuildingItemsPrices(Dictionary<TierDescription, TierParams> tierParams)
	{
		return null;
	}

	private static IReadOnlyDictionary<TierDescription, InventoryItemsPrice> BuildSettlementWithBuildingItemsPrices(Dictionary<TierDescription, TierParams> tierParams)
	{
		return null;
	}
}
