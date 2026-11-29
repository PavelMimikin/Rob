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

namespace Models.Data.Settlement.Builder;

public class DatabaseOutbuildingData : CompositeData
{
	public IPrimitiveData<CollectionTableDescription> CollectionTableSlot { get; }

	public CollectionTableData CollectionTable { get; }

	public ReferenceMapData<PlotCarSlotDescription, DatabaseCarSlotData> CarSlots { get; }

	public ReferenceMapData<PlotHelicopterSlotDescription, DatabaseHelicopterSlotData> HelicopterSlots { get; }

	public ReferenceMapData<StorageSlotDescription, IPrimitiveData<StorageDescription>> StorageSlots { get; }

	public ReferenceMapData<StorageSlotDescription, DatabaseStorageBoxData> Storages { get; }

	public ReferenceMapData<ShelvingSlotDescription, IPrimitiveData<ShelvingDescription>> ShelvingSlots { get; }

	public ReferenceMapData<ShelvingSlotDescription, DatabaseShelvingData> Shelvings { get; }

	public ReferenceMapData<OutbuildingDoorSlotDescription, DatabaseDoorData> Doors { get; }

	public DefenseBlockDatabaseData DefenseBlock { get; }

	public ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData<FirstAidCabinetDescription>> FirstAidSlots { get; }

	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchDatabaseData> CargoOpenWorkbenches { get; }

	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> CargoExchangeWorkbenches { get; }

	public DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchDatabaseData> CryptoWorkbenches { get; }

	public DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> CargoProductionWorkbenches { get; }

	public DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> CargoChargeWorkbenches { get; }
}
