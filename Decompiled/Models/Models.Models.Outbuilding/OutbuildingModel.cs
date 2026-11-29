using System.Collections.Generic;
using Models.Data.Settlement.Builder;
using Models.Models.BuilderDoor;
using Models.Models.CargoChargeWorkbenches;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoProductionWorkbench;
using Models.Models.CargoWorkbenches;
using Models.Models.CollectionTableModel;
using Models.Models.CryptoWorkbenchModel;
using Models.Models.DefenseBlock;
using Models.Models.DescriptionModel;
using Models.Models.DestroyOutbuilding;
using Models.Models.FirstAidCabinet;
using Models.Models.InitializeOutbuilding;
using Models.Models.Plot;
using Models.Models.PlotBuildingKinematicEntities;
using Models.Models.PlotCarGarage;
using Models.Models.PlotHelicopterGarage;
using Models.Models.PrimitiveModel;
using Models.Models.Shelving;
using Models.Models.StorageBox;
using Models.Models.WaterZone;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.CargoProductionWorkbench;
using Models.References.Collection;
using Models.References.CryptoFarm;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water.Plot;
using Models.Utils.Data.Colliders;

namespace Models.Models.Outbuilding;

public class OutbuildingModel
{
	public DescriptionModel<LocationOutbuildingDescription> DescriptionModel { get; }

	public InitializeOutbuildingModel InitializeModel { get; }

	public DestroyOutbuildingModel DestroyModel { get; }

	public IPrimitiveModel<CollectionTableDescription> CollectionTableSlot { get; }

	public ICollectionTableModel CollectionTableModel { get; }

	public PlotCarGarageModel CarGarage { get; }

	public PlotHelicopterGarageModel HelicopterGarage { get; }

	public IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel<StorageDescription>> StorageSlots { get; }

	public IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> Storages { get; }

	public IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel<ShelvingDescription>> ShelvingSlots { get; }

	public IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> Shelvings { get; }

	public List<PhysicsBodyId> BlockingCollidersBodies { get; }

	public CollidersIdData CollidersIdData { get; }

	public PlotBuildingKinematicEntitiesModel BuildingKinematicEntitiesModel { get; }

	public IReadOnlyDictionary<OutbuildingDoorSlotDescription, BuilderDoorModel> Doors { get; }

	public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneModel> WaterZones { get; }

	public IPrimitiveModel<bool> BlockingColliderFlagModel { get; }

	public DefenseBlockPublicModel DefenseBlockPublicModel { get; }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel<FirstAidCabinetDescription>> FirstAidCabinetSlots { get; }

	public IReadOnlyDictionary<FirstAidCabinetSlotDescription, FirstAidCabinetModel> FirstAidCabinets { get; }

	public CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel { get; }

	public CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel { get; }

	public Dictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels { get; }

	public Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> CargoProductionWorkbenchModels { get; }

	public CargoChargeWorkbenchesModel CargoChargeWorkbenchesModel { get; }

	public OutbuildingModel(OutbuildingData data, OutbuildingSlotDescription outbuildingSlotDescription, PlotModel plotModel)
	{
	}
}
