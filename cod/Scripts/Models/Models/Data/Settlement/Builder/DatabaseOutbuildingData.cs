using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.DefenseBlock;
using Models.Data.Settlement.CargoChargeWorkbench;
using Models.Data.Settlement.CargoExchangeWorkbench;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Data.Settlement.CargoProductionWorkbench;
using Models.Data.Settlement.CryptoWorkbench;
using Models.Data.Settlement.Doors;
using Models.Data.Settlement.Shelving;
using Models.Data.Settlement.Storage;
using Models.Data.Settlement.Vehicle;
using Models.References;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Collection;
using Models.References.CryptoFarm;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Shelving;
using Models.References.Storage;

namespace Models.Data.Settlement.Builder
{
	public class DatabaseOutbuildingData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CollectionTableDescription> _003CCollectionTableSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollectionTableData _003CCollectionTable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<PlotCarSlotDescription, DatabaseCarSlotData> _003CCarSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<PlotHelicopterSlotDescription, DatabaseHelicopterSlotData> _003CHelicopterSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<StorageSlotDescription, IPrimitiveData<StorageDescription>> _003CStorageSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<StorageSlotDescription, DatabaseStorageBoxData> _003CStorages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ShelvingSlotDescription, IPrimitiveData<ShelvingDescription>> _003CShelvingSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ShelvingSlotDescription, DatabaseShelvingData> _003CShelvings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<OutbuildingDoorSlotDescription, DatabaseDoorData> _003CDoors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DefenseBlockDatabaseData _003CDefenseBlock_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData<FirstAidCabinetDescription>> _003CFirstAidSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchDatabaseData> _003CCargoOpenWorkbenches_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> _003CCargoExchangeWorkbenches_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchDatabaseData> _003CCryptoWorkbenches_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> _003CCargoProductionWorkbenches_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> _003CCargoChargeWorkbenches_003Ek__BackingField;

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

		public ReferenceMapData<PlotCarSlotDescription, DatabaseCarSlotData> CarSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSlots_003Ek__BackingField;
			}
		}

		public ReferenceMapData<PlotHelicopterSlotDescription, DatabaseHelicopterSlotData> HelicopterSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterSlots_003Ek__BackingField;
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

		public ReferenceMapData<StorageSlotDescription, DatabaseStorageBoxData> Storages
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

		public ReferenceMapData<ShelvingSlotDescription, DatabaseShelvingData> Shelvings
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvings_003Ek__BackingField;
			}
		}

		public ReferenceMapData<OutbuildingDoorSlotDescription, DatabaseDoorData> Doors
		{
			[CompilerGenerated]
			get
			{
				return _003CDoors_003Ek__BackingField;
			}
		}

		public DefenseBlockDatabaseData DefenseBlock
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlock_003Ek__BackingField;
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

		public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchDatabaseData> CargoOpenWorkbenches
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

		public DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchDatabaseData> CryptoWorkbenches
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenches_003Ek__BackingField;
			}
		}

		public DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> CargoProductionWorkbenches
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenches_003Ek__BackingField;
			}
		}

		public DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> CargoChargeWorkbenches
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenches_003Ek__BackingField;
			}
		}
	}
}
