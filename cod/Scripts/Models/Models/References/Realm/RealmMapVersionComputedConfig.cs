using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.SettlementBuilding;

namespace Models.References.Realm
{
	public class RealmMapVersionComputedConfig
	{
		[CompilerGenerated]
		private readonly IReadOnlyDictionary<SectorDescription, SectorParams> _003CSectorParams_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<TierDescription, TierParams> _003CTierParams_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<SettlementBuildingDescription, SettlementBuildingParams> _003CSettlementBuildingParams_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmSectorsConfig _003CSectorsConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<SectorDescription, IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingBonusDescription>>> _003CSettlementBonuses_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<TierDescription, InventoryItemsPrice> _003CPlotWithBuildingItemsPrices_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<TierDescription, InventoryItemsPrice> _003CSettlementWithBuildingItemsPrices_003Ek__BackingField;

		public IReadOnlyDictionary<SectorDescription, SectorParams> SectorParams
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorParams_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<TierDescription, TierParams> TierParams
		{
			[CompilerGenerated]
			get
			{
				return _003CTierParams_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<SettlementBuildingDescription, SettlementBuildingParams> SettlementBuildingParams
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementBuildingParams_003Ek__BackingField;
			}
		}

		public RealmSectorsConfig SectorsConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorsConfig_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<SectorDescription, IReadOnlyDictionary<SettlementDescription, IReadOnlyList<SettlementBuildingBonusDescription>>> SettlementBonuses
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementBonuses_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<TierDescription, InventoryItemsPrice> PlotWithBuildingItemsPrices
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotWithBuildingItemsPrices_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<TierDescription, InventoryItemsPrice> SettlementWithBuildingItemsPrices
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementWithBuildingItemsPrices_003Ek__BackingField;
			}
		}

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
}
