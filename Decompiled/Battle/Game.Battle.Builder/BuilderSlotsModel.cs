using System.Collections.Generic;
using Game.Battle.Entities.Plot;
using Game.Battle.Entities.Plot.DefenseBlock;
using Game.Battle.EntityModel.CollectionTable;
using Game.Battle.EntityModel.Plot;
using Game.Battle.EntityModel.Plot.Builder;
using Game.Battle.SettlementBuilder;
using Game.Battle.SettlementBuilder.CargoOpenWorkbench;
using Game.Battle.SettlementBuilder.CargoProductionWorkbench;
using Models.Models.CargoChargeWorkbench;
using Models.Models.CargoChargeWorkbenches;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoProductionWorkbench;
using Models.Models.CargoWorkbenches;
using Models.Models.CollectionTableModel;
using Models.Models.DefenseBlock;
using Models.Models.ExpiringResource;
using Models.Models.MainBuildingModel;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.Outbuilding;
using Models.Models.Plot;
using Models.Models.PrimitiveModel;
using Models.Models.Shelving;
using Models.Models.StorageBox;
using Models.References.Builder;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Collection;
using Models.References.FirstAidCabinet;
using Models.References.Location;
using Models.References.Shelving;
using Models.References.Storage;
using UnityEngine.Localization;

namespace Game.Battle.Builder;

public class BuilderSlotsModel
{
	public LocalizedString Header { get; }

	public List<(string, BuilderSlotModel[])> Groups { get; }

	private BuilderSlotsModel(LocalizedString header, List<(string, BuilderSlotModel[])> groups)
	{
	}

	public static BuilderSlotsModel OfPlotScheme(PlotSchemeViewDescription plotSchemeViewDescription, PlotModel plotModel)
	{
		return null;
	}

	public static BuilderSlotsModel OfMainBuilding(PlotMainBuildingViewDescriptions mainBuildingViewDescriptions, MainBuildingEntityIds mainBuildingEntityIds, IMainBuildingModel mainBuildingModel, ExpiringResourceModel changeFurnitureExpiringResource)
	{
		return null;
	}

	public static BuilderSlotsModel OfOutbuilding(PlotOutbuildingViewDescriptions outbuildingViewDescriptions, OutbuildingEntityIds outbuildingEntityIds, OutbuildingModel outbuildingModel, ExpiringResourceModel changeFurnitureExpiringResource)
	{
		return null;
	}

	public static BuilderSlotsModel OfCargoOpenWorkbench(CargoOpenWorkbenchViewDescriptions cargoOpenWorkbenchViewDescriptions, CargoOpenWorkbenchEntityIds cargoOpenWorkbenchEntityIds, CargoOpenWorkbenchModel cargoOpenWorkbenchModel, DefenseBlockPublicModel defenseBlockPublicModel)
	{
		return null;
	}

	public static BuilderSlotsModel OfCargoExchangeWorkbench(CargoExchangeWorkbenchViewDescriptions cargoExchangeWorkbenchViewDescriptions, CargoExchangeWorkbenchEntityIds cargoExchangeWorkbenchEntityIds, CargoExchangeWorkbenchModel cargoExchangerModel, DefenseBlockPublicModel defenseBlockPublicModel)
	{
		return null;
	}

	public static BuilderSlotsModel OfCargoProductionWorkbench(CargoProductionWorkbenchViewDescriptions cargoProductionWorkbenchViewDescriptions, CargoProductionWorkbenchEntityIds cargoProductionWorkbenchEntityIds, CargoProductionWorkbenchModel cargoProductionWorkbenchModel, DefenseBlockPublicModel defenseBlockPublicModel)
	{
		return null;
	}

	private static void AddCollectionTable(IPrimitiveModel<CollectionTableDescription> collectionTableDescription, int collectionTableSlotId, ICollectionTableModel collectionTableModel, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, List<BuilderSlotModel> builderModels, BuilderSlotViewDescription builderSlotViewDescription)
	{
	}

	public static BuilderSlotsModel OfCollectionTable(CollectionTableViewDescriptions collectionTableViewDescriptions, CollectionTableEntityIds collectionTableEntityIds, ICollectionTableModel collectionTableModel, DefenseBlockPublicModel defenseBlockPublicModel)
	{
		return null;
	}

	public static BuilderSlotsModel OfMoneyWorkbench(MoneyWorkbenchViewDescription moneyWorkbenchViewDescription, MoneyWorkbenchEntityIds moneyWorkbenchEntityIds, IMoneyWorkbenchModel moneyWorkbenchModel, DefenseBlockPublicModel defenseBlockPublicModel)
	{
		return null;
	}

	public static BuilderSlotsModel OfCargoChargeWorkbench(CargoChargeWorkbenchViewDescriptions cargoChargeWorkbenchViewDescriptions, CargoChargeWorkbenchEntityIds cargoChargeWorkbenchEntityIds, CargoChargeWorkbenchModel model, DefenseBlockPublicModel defenseBlockPublicModel)
	{
		return null;
	}

	public static BuilderSlotsModel OfDefenseBlock(DefenseBlockViewDescriptions defenseBlockViewDescriptions, DefenseBlockPrivateModel defenseBlockPrivateModel, DefenseBlockPublicModel defenseBlockPublicModel)
	{
		return null;
	}

	private static void AddCargoWorkbenches(CargoWorkbenchesModel<CargoOpenWorkbenchModel> cargoOpenWorkbenchesModel, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> cargoExchangeWorkbenchesModel, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, int> entityIds, IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, (OrientedPoint Point, CargoWorkbenchTypeDescription WorkbenchType)> cargoWorkbenchPoints, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> builderModels, CargoWorkbenchTypeViewDescriptions cargoWorkbenchTypeViewDescriptions)
	{
	}

	private static void AddFirstAidCabinets(IReadOnlyDictionary<FirstAidCabinetSlotDescription, (OrientedPoint Point, bool IsBuiltIn)> firstAidCabinetPoints, IReadOnlyDictionary<FirstAidCabinetSlotDescription, int> entityIds, IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel<FirstAidCabinetDescription>> slots, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> builderModels, BuilderSlotViewDescription builderSlotViewDescription)
	{
	}

	private static void AddCargoChargeWorkbenches(CargoChargeWorkbenchesModel cargoChargeWorkbenchesModel, IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, (OrientedPoint Point, CargoChargeWorkbenchTypeDescription WorkbenchType)> workbenchSlots, IReadOnlyDictionary<PlotBuildingCargoChargeWorkbenchSlotDescription, int> entityIds, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> cargoWorkbenchGardenBeds, CargoChargeWorkbenchTypeViewDescriptions cargoChargeWorkbenchTypeViewDescriptions)
	{
	}

	private static void AddCargoProductionWorkbenches(IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, OrientedPoint> workbenchSlots, IReadOnlyDictionary<CargoProductionWorkbenchSlotDescription, int> entityIds, Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> workbenches, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> builderSlots, BuilderSlotViewDescription builderSlotViewDescription)
	{
	}

	private static void AddStorages(IReadOnlyDictionary<StorageSlotDescription, OrientedPoint> storageSlots, IReadOnlyDictionary<StorageSlotDescription, int> entityIds, IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel<StorageDescription>> slots, IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> storages, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> builderSlots, BuilderSlotViewDescription builderSlotViewDescription)
	{
	}

	private static void AddShelves(IReadOnlyDictionary<ShelvingSlotDescription, OrientedPoint> shelvingSlots, IReadOnlyDictionary<ShelvingSlotDescription, int> entityIds, IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel<ShelvingDescription>> slots, IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> shelvings, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeExpiringResource, List<BuilderSlotModel> builderSlots, BuilderSlotViewDescription builderSlotViewDescription)
	{
	}

	private static List<(string, BuilderSlotModel[])> ToGroups(GroupsOrderList groupsOrder, List<BuilderSlotModel> slots)
	{
		return null;
	}
}
