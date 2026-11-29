using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Settlement.CargoChargeWorkbench;
using Models.Data.Settlement.CargoExchangeWorkbench;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Data.Settlement.CargoProductionWorkbench;
using Models.Data.Settlement.CryptoWorkbench;
using Models.Data.Settlement.Shelving;
using Models.Data.Settlement.Storage;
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

public class OutbuildingData : CompositeData
{
	public IPrimitiveData<CollectionTableDescription> CollectionTableSlot { get; }

	public CollectionTableData CollectionTable { get; }

	public ReferenceMapData<PlotCarSlotDescription, PlotCarData> CarSlots { get; }

	public ReferenceMapData<PlotHelicopterSlotDescription, PlotHelicopterData> HelicopterSlots { get; }

	public ReferenceMapData<StorageSlotDescription, IPrimitiveData<StorageDescription>> StorageSlots { get; }

	public ReferenceMapData<StorageSlotDescription, StorageBoxData> Storages { get; }

	public ReferenceMapData<ShelvingSlotDescription, IPrimitiveData<ShelvingDescription>> ShelvingSlots { get; }

	public ReferenceMapData<ShelvingSlotDescription, ShelvingData> Shelvings { get; }

	public ReferenceMapData<OutbuildingDoorSlotDescription, BuilderDoorData> Doors { get; }

	public IPrimitiveData<bool> IsBlockingColliderActive { get; }

	public TimestampData RaidLockTs { get; }

	public BoolData IsRaided { get; }

	public BoolData IsDefenseBlockSlotsEmpty { get; }

	public ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData<FirstAidCabinetDescription>> FirstAidSlots { get; }

	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> CargoOpenWorkbenches { get; }

	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> CargoExchangeWorkbenches { get; }

	public DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicData> CryptoWorkbenches { get; }

	public DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> CargoProductionWorkbenches { get; }

	public DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> CargoChargeWorkbenches { get; }

	public static OutbuildingData BuildServer(DatabaseOutbuildingData databaseData)
	{
		return null;
	}

	public static OutbuildingData BuildClient()
	{
		return null;
	}

	private OutbuildingData(IPrimitiveData<CollectionTableDescription> collectionTableSlot, CollectionTableData collectionTable, ReferenceMapData<PlotCarSlotDescription, PlotCarData> carSlots, ReferenceMapData<PlotHelicopterSlotDescription, PlotHelicopterData> helicopterSlots, ReferenceMapData<StorageSlotDescription, IPrimitiveData<StorageDescription>> storageSlots, ReferenceMapData<StorageSlotDescription, StorageBoxData> storages, ReferenceMapData<ShelvingSlotDescription, IPrimitiveData<ShelvingDescription>> shelvingSlots, ReferenceMapData<ShelvingSlotDescription, ShelvingData> shelvings, ReferenceMapData<OutbuildingDoorSlotDescription, BuilderDoorData> doors, TimestampData raidLockTs, BoolData isRaided, ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData<FirstAidCabinetDescription>> firstAidSlots, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> cargoOpenWorkbenches, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> cargoExchangeWorkbenches, DictionaryData<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicData> cryptoWorkbenches, DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> cargoProductionWorkbenches, DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> cargoChargeWorkbenches)
	{
	}
}
