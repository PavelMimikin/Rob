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

namespace Models.Data.Settlement.Builder;

public class MainBuildingData : CompositeData
{
	public IPrimitiveData<CollectionTableDescription> CollectionTableSlot { get; }

	public CollectionTableData CollectionTable { get; }

	public ReferenceMapData<StorageSlotDescription, IPrimitiveData<StorageDescription>> StorageSlots { get; }

	public ReferenceMapData<StorageSlotDescription, StorageBoxData> Storages { get; }

	public ReferenceMapData<ShelvingSlotDescription, IPrimitiveData<ShelvingDescription>> ShelvingSlots { get; }

	public ReferenceMapData<ShelvingSlotDescription, ShelvingData> Shelvings { get; }

	public ReferenceMapData<PlotCarSlotDescription, PlotCarData> CarSlots { get; }

	public ReferenceMapData<MainBuildingDoorSlotDescription, BuilderDoorData> Doors { get; }

	public ReferenceMapData<MainBuildingWindowBlindsSlotDescription, IPrimitiveData<bool>> WindowBlinds { get; }

	public DictionaryData<PlotContainerDescription, PlotContainerData> PlotContainers { get; }

	public MoneyWorkbenchData MoneyWorkbench { get; }

	public IPrimitiveData<bool> IsBlockingColliderActive { get; }

	public TimestampData RaidLockTs { get; }

	public BoolData IsRaided { get; }

	public BoolData IsDefenseBlockSlotsEmpty { get; }

	public ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData<FirstAidCabinetDescription>> FirstAidSlots { get; }

	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> CargoOpenWorkbenches { get; }

	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> CargoExchangeWorkbenches { get; }

	public IPrimitiveData<bool> IsLaunderingCableBroken { get; }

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
