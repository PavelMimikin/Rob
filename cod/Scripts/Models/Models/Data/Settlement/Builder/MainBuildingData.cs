using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Settlement.CargoExchangeWorkbench;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Data.Settlement.MoneyWorkbench;
using Models.Data.Settlement.PlotContainer;
using Models.Data.Settlement.Shelving;
using Models.Data.Settlement.Storage;
using Models.References;
using Models.References.CargoWorkbench;
using Models.References.Collection;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.PlotContainers;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.WindowBlinds;

namespace Models.Data.Settlement.Builder
{
	public class MainBuildingData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CollectionTableDescription> _003CCollectionTableSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollectionTableData _003CCollectionTable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<StorageSlotDescription, IPrimitiveData<StorageDescription>> _003CStorageSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<StorageSlotDescription, StorageBoxData> _003CStorages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ShelvingSlotDescription, IPrimitiveData<ShelvingDescription>> _003CShelvingSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ShelvingSlotDescription, ShelvingData> _003CShelvings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<PlotCarSlotDescription, PlotCarData> _003CCarSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<MainBuildingDoorSlotDescription, BuilderDoorData> _003CDoors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<MainBuildingWindowBlindsSlotDescription, IPrimitiveData<bool>> _003CWindowBlinds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<PlotContainerDescription, PlotContainerData> _003CPlotContainers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MoneyWorkbenchData _003CMoneyWorkbench_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsBlockingColliderActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimestampData _003CRaidLockTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoolData _003CIsRaided_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoolData _003CIsDefenseBlockSlotsEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData<FirstAidCabinetDescription>> _003CFirstAidSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> _003CCargoOpenWorkbenches_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> _003CCargoExchangeWorkbenches_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsLaunderingCableBroken_003Ek__BackingField;

		public IPrimitiveData<CollectionTableDescription> CollectionTableSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTableSlot_003Ek__BackingField;
			}
		}

		public CollectionTableData CollectionTable
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTable_003Ek__BackingField;
			}
		}

		public ReferenceMapData<StorageSlotDescription, IPrimitiveData<StorageDescription>> StorageSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageSlots_003Ek__BackingField;
			}
		}

		public ReferenceMapData<StorageSlotDescription, StorageBoxData> Storages
		{
			[CompilerGenerated]
			get
			{
				return _003CStorages_003Ek__BackingField;
			}
		}

		public ReferenceMapData<ShelvingSlotDescription, IPrimitiveData<ShelvingDescription>> ShelvingSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingSlots_003Ek__BackingField;
			}
		}

		public ReferenceMapData<ShelvingSlotDescription, ShelvingData> Shelvings
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvings_003Ek__BackingField;
			}
		}

		public ReferenceMapData<PlotCarSlotDescription, PlotCarData> CarSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSlots_003Ek__BackingField;
			}
		}

		public ReferenceMapData<MainBuildingDoorSlotDescription, BuilderDoorData> Doors
		{
			[CompilerGenerated]
			get
			{
				return _003CDoors_003Ek__BackingField;
			}
		}

		public ReferenceMapData<MainBuildingWindowBlindsSlotDescription, IPrimitiveData<bool>> WindowBlinds
		{
			[CompilerGenerated]
			get
			{
				return _003CWindowBlinds_003Ek__BackingField;
			}
		}

		public DictionaryData<PlotContainerDescription, PlotContainerData> PlotContainers
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotContainers_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchData MoneyWorkbench
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbench_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsBlockingColliderActive
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBlockingColliderActive_003Ek__BackingField;
			}
		}

		public TimestampData RaidLockTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRaidLockTs_003Ek__BackingField;
			}
		}

		public BoolData IsRaided
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRaided_003Ek__BackingField;
			}
		}

		public BoolData IsDefenseBlockSlotsEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDefenseBlockSlotsEmpty_003Ek__BackingField;
			}
		}

		public ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData<FirstAidCabinetDescription>> FirstAidSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidSlots_003Ek__BackingField;
			}
		}

		public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> CargoOpenWorkbenches
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenches_003Ek__BackingField;
			}
		}

		public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> CargoExchangeWorkbenches
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenches_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsLaunderingCableBroken
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLaunderingCableBroken_003Ek__BackingField;
			}
		}

		public static MainBuildingData BuildServer(DatabaseMainBuildingData data)
		{
			return null;
		}

		public static MainBuildingData BuildClient()
		{
			return null;
		}

		private MainBuildingData(IPrimitiveData<CollectionTableDescription> collectionTableSlot, CollectionTableData collectionTable, ReferenceMapData<StorageSlotDescription, IPrimitiveData<StorageDescription>> storageSlots, ReferenceMapData<StorageSlotDescription, StorageBoxData> storages, ReferenceMapData<ShelvingSlotDescription, IPrimitiveData<ShelvingDescription>> shelvingSlots, ReferenceMapData<ShelvingSlotDescription, ShelvingData> shelvings, ReferenceMapData<PlotCarSlotDescription, PlotCarData> carSlots, ReferenceMapData<MainBuildingDoorSlotDescription, BuilderDoorData> doors, ReferenceMapData<MainBuildingWindowBlindsSlotDescription, IPrimitiveData<bool>> windowBlinds, DictionaryData<PlotContainerDescription, PlotContainerData> plotContainers, MoneyWorkbenchData moneyWorkbench, TimestampData raidLockTs, BoolData isRaided, ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData<FirstAidCabinetDescription>> firstAidSlots, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> cargoOpenWorkbenches, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> cargoExchangeWorkbenches, IPrimitiveData<bool> isLaunderingCableBroken)
		{
		}
	}
}
