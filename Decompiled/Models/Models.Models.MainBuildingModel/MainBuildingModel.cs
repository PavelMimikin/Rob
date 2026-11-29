using System.Collections.Generic;
using Models.Data.Settlement.Builder;
using Models.Models.BuilderDoor;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoWorkbenches;
using Models.Models.CollectionTableModel;
using Models.Models.DefenseBlock;
using Models.Models.DescriptionModel;
using Models.Models.DestroyMainBuilding;
using Models.Models.FirstAidCabinet;
using Models.Models.InitializeMainBuilding;
using Models.Models.LaunderingCable;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.Plot;
using Models.Models.PlotBuildingKinematicEntities;
using Models.Models.PlotCarGarage;
using Models.Models.PlotContainer;
using Models.Models.PrimitiveModel;
using Models.Models.Shelving;
using Models.Models.StorageBox;
using Models.Models.WaterZone;
using Models.Models.WindowBlinds;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Collection;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.PlotContainers;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water.Plot;
using Models.References.WindowBlinds;
using Models.Utils.Data.Colliders;

namespace Models.Models.MainBuildingModel;

public class MainBuildingModel : IMainBuildingModel
{
	public DescriptionModel<LocationMainBuildingDescription> DescriptionModel { get; }

	public InitializeMainBuildingModel InitializeModel { get; }

	public DestroyMainBuildingModel DestroyModel { get; }

	public IPrimitiveModel<CollectionTableDescription> CollectionTableSlot { get; }

	public ICollectionTableModel CollectionTableModel { get; }

	public IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel<StorageDescription>> StorageSlots { get; }

	public IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> Storages { get; }

	public IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel<ShelvingDescription>> ShelvingSlots { get; }

	public IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> Shelvings { get; }

	public PlotCarGarageModel CarGarage { get; }

	public IMoneyWorkbenchModel MoneyWorkbench { get; }

	public List<PhysicsBodyId> BlockingCollidersBodies { get; }

	public CollidersIdData CollidersIdData { get; }

	public PlotBuildingKinematicEntitiesModel BuildingKinematicEntitiesModel { get; }

	public IReadOnlyDictionary<MainBuildingDoorSlotDescription, BuilderDoorModel> Doors { get; }

	public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, WindowBlindsModel> WindowBlinds { get; }

	public IReadOnlyDictionary<PlotContainerDescription, PlotContainerModel> PlotContainers { get; }

	public IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneModel> WaterZones { get; }

	public IPrimitiveModel<bool> BlockingColliderFlagModel { get; }

	public DefenseBlockPublicModel DefenseBlockPublicModel { get; }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel<FirstAidCabinetDescription>> FirstAidCabinetSlots { get; }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, FirstAidCabinetModel> FirstAidCabinets { get; }

	public CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel { get; }

	public CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel { get; }

	public LaunderingCableModel LaunderingCableModel { get; }

	public MainBuildingModel(MainBuildingData data, PlotModel plotModel)
	{
	}
}
