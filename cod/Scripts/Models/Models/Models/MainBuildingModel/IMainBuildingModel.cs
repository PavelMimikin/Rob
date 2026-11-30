using System.Collections.Generic;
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

namespace Models.Models.MainBuildingModel
{
	public interface IMainBuildingModel
	{
		DescriptionModel<LocationMainBuildingDescription> DescriptionModel { get; }

		InitializeMainBuildingModel InitializeModel { get; }

		DestroyMainBuildingModel DestroyModel { get; }

		IPrimitiveModel<CollectionTableDescription> CollectionTableSlot { get; }

		ICollectionTableModel CollectionTableModel { get; }

		IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel<StorageDescription>> StorageSlots { get; }

		IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> Storages { get; }

		IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel<ShelvingDescription>> ShelvingSlots { get; }

		IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> Shelvings { get; }

		PlotCarGarageModel CarGarage { get; }

		IReadOnlyDictionary<MainBuildingDoorSlotDescription, BuilderDoorModel> Doors { get; }

		IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, WindowBlindsModel> WindowBlinds { get; }

		IReadOnlyDictionary<PlotContainerDescription, PlotContainerModel> PlotContainers { get; }

		IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneModel> WaterZones { get; }

		IMoneyWorkbenchModel MoneyWorkbench { get; }

		List<PhysicsBodyId> BlockingCollidersBodies { get; }

		CollidersIdData CollidersIdData { get; }

		PlotBuildingKinematicEntitiesModel BuildingKinematicEntitiesModel { get; }

		IPrimitiveModel<bool> BlockingColliderFlagModel { get; }

		DefenseBlockPublicModel DefenseBlockPublicModel { get; }

		IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel<FirstAidCabinetDescription>> FirstAidCabinetSlots { get; }

		IReadOnlyDictionary<FirstAidCabinetSlotDescription, FirstAidCabinetModel> FirstAidCabinets { get; }

		CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel { get; }

		CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel { get; }

		LaunderingCableModel LaunderingCableModel { get; }
	}
}
