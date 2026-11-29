using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.DefenseBlock;
using Models.Data.Settlement.CargoExchangeWorkbench;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Data.Settlement.Doors;
using Models.Data.Settlement.MoneyWorkbench;
using Models.Data.Settlement.PlotContainer;
using Models.Data.Settlement.Shelving;
using Models.Data.Settlement.Storage;
using Models.Data.Settlement.Vehicle;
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

public class DatabaseMainBuildingData : CompositeData
{
	public IPrimitiveData<CollectionTableDescription> CollectionTableSlot { get; }

	public CollectionTableData CollectionTable { get; }

	public ReferenceMapData<StorageSlotDescription, IPrimitiveData<StorageDescription>> StorageSlots { get; }

	public ReferenceMapData<StorageSlotDescription, DatabaseStorageBoxData> Storages { get; }

	public ReferenceMapData<ShelvingSlotDescription, IPrimitiveData<ShelvingDescription>> ShelvingSlots { get; }

	public ReferenceMapData<ShelvingSlotDescription, DatabaseShelvingData> Shelvings { get; }

	public ReferenceMapData<PlotCarSlotDescription, DatabaseCarSlotData> CarSlots { get; }

	public ReferenceMapData<MainBuildingDoorSlotDescription, DatabaseDoorData> Doors { get; }

	public ReferenceMapData<MainBuildingWindowBlindsSlotDescription, IPrimitiveData<bool>> WindowBlinds { get; }

	public DictionaryData<PlotContainerDescription, DatabasePlotContainerData> PlotContainers { get; }

	public MoneyWorkbenchData MoneyWorkbench { get; }

	public DefenseBlockDatabaseData DefenseBlock { get; }

	public ReferenceMapData<FirstAidCabinetSlotDescription, IPrimitiveData<FirstAidCabinetDescription>> FirstAidSlots { get; }

	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchDatabaseData> CargoOpenWorkbenches { get; }

	public DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> CargoExchangeWorkbenches { get; }

	public IPrimitiveData<bool> IsLaunderingCableBroken { get; }
}
