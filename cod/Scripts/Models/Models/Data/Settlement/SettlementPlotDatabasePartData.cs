using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Settlement.Builder;
using Models.Data.Settlement.Doors;
using Models.Data.Settlement.Loot;
using Models.References.Builder;
using Models.References.Collection;

namespace Models.Data.Settlement
{
	public class SettlementPlotDatabasePartData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerPrivateId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CollectionTableSlotDescription, CollectionSlotData> _003CCollectionTableSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBonusData _003CClanBonus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CVipEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DatabaseMainBuildingData _003CMainBuilding_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DatabaseCompoundWallData _003CCompoundWall_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<OutbuildingSlotDescription, DatabaseOutbuildingData> _003COutbuildings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DatabaseBuilderLootData _003CMainBuildingLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<OutbuildingSlotDescription, DatabaseBuilderLootData> _003COutbuildingLoots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DatabaseBuilderLootData _003CCompoundWallLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DatabaseKinematicObjectsControllersData _003CKinematicObjectsControllers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CEvictorPrivateId_003Ek__BackingField;

		public IPrimitiveData<string> OwnerPrivateId
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerPrivateId_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CollectionTableSlotDescription, CollectionSlotData> CollectionTableSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTableSlots_003Ek__BackingField;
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

		public DatabaseMainBuildingData MainBuilding
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuilding_003Ek__BackingField;
			}
		}

		public DatabaseCompoundWallData CompoundWall
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWall_003Ek__BackingField;
			}
		}

		public ReferenceMapData<OutbuildingSlotDescription, DatabaseOutbuildingData> Outbuildings
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildings_003Ek__BackingField;
			}
		}

		public DatabaseBuilderLootData MainBuildingLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingLoot_003Ek__BackingField;
			}
		}

		public ReferenceMapData<OutbuildingSlotDescription, DatabaseBuilderLootData> OutbuildingLoots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingLoots_003Ek__BackingField;
			}
		}

		public DatabaseBuilderLootData CompoundWallLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallLoot_003Ek__BackingField;
			}
		}

		public DatabaseKinematicObjectsControllersData KinematicObjectsControllers
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjectsControllers_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> EvictorPrivateId
		{
			[CompilerGenerated]
			get
			{
				return _003CEvictorPrivateId_003Ek__BackingField;
			}
		}
	}
}
