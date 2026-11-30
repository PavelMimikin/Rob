using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Settlement;
using Models.Data.Settlement.Builder;
using Models.Data.Settlement.Loot;
using Models.References;
using Models.References.Builder;

namespace Models.Data
{
	public class PlotData : CompositeData
	{
		[CompilerGenerated]
		private readonly PlotSlotDescription _003CPlotSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003COwnerPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBonusData _003CClanBonus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CVipEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<MainBuildingDescription> _003CMainBuildingSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<CompoundWallDescription> _003CCompoundWallSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData<OutbuildingDescription>> _003COutbuildingSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MainBuildingData _003CMainBuilding_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<OutbuildingSlotDescription, OutbuildingData> _003COutbuildings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CompoundWallData _003CCompoundWall_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingLootData _003CMainBuildingLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<OutbuildingSlotDescription, BuildingLootData> _003COutbuildingLoots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingLootData _003CCompoundWallLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CChangeBuildingExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CChangeBuildingExpiringResourceAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CChangeFurnitureExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CChangeFurnitureExpiringResourceAmount_003Ek__BackingField;

		public PlotSlotDescription PlotSlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSlotDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> OwnerPublicId
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerPublicId_003Ek__BackingField;
			}
		}

		public ClanBonusData ClanBonus
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBonus_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> VipEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CVipEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<MainBuildingDescription> MainBuildingSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<CompoundWallDescription> CompoundWallSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallSlot_003Ek__BackingField;
			}
		}

		public ReferenceMapData<OutbuildingSlotDescription, IPrimitiveData<OutbuildingDescription>> OutbuildingSlots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingSlots_003Ek__BackingField;
			}
		}

		public MainBuildingData MainBuilding
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuilding_003Ek__BackingField;
			}
		}

		public ReferenceMapData<OutbuildingSlotDescription, OutbuildingData> Outbuildings
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildings_003Ek__BackingField;
			}
		}

		public CompoundWallData CompoundWall
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWall_003Ek__BackingField;
			}
		}

		public BuildingLootData MainBuildingLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingLoot_003Ek__BackingField;
			}
		}

		public ReferenceMapData<OutbuildingSlotDescription, BuildingLootData> OutbuildingLoots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingLoots_003Ek__BackingField;
			}
		}

		public BuildingLootData CompoundWallLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallLoot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ChangeBuildingExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeBuildingExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ChangeBuildingExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeBuildingExpiringResourceAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ChangeFurnitureExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeFurnitureExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ChangeFurnitureExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CChangeFurnitureExpiringResourceAmount_003Ek__BackingField;
			}
		}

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
}
