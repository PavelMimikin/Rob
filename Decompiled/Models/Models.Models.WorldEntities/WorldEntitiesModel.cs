using System.Collections.Generic;
using System.Numerics;
using Framework.Core.Collections;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.AccessEntity;
using Models.Models.ArchitectTable;
using Models.Models.BattleCharacter;
using Models.Models.Bollard;
using Models.Models.BreachEntity;
using Models.Models.BreakableCollider;
using Models.Models.BreakableColliderSet;
using Models.Models.BuilderDoor;
using Models.Models.BuilderSlotModel;
using Models.Models.BuildingCargoModel;
using Models.Models.BuildingLoot;
using Models.Models.BuildingLootEntityInventory;
using Models.Models.BuildingModel;
using Models.Models.Buyer;
using Models.Models.BuyerEntityInventory;
using Models.Models.Car;
using Models.Models.Cargo;
using Models.Models.CargoChargeWorkbench;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoExchangeWorkbenchSlot;
using Models.Models.CargoExchanger;
using Models.Models.CargoInventorySlot;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoOpenWorkbenchSlot;
using Models.Models.CargoOpenWorkbenchSlotEntityInventory;
using Models.Models.CargoProductionWorkbench;
using Models.Models.CargoProductionWorkbenchResultCargoSlot;
using Models.Models.CashLootNode;
using Models.Models.CollectionTableModel;
using Models.Models.CollectionTableReward;
using Models.Models.Container;
using Models.Models.ContainerEntityInventory;
using Models.Models.CopEquipBox;
using Models.Models.CopRewardBox;
using Models.Models.CryptoWorkbenchModel;
using Models.Models.CumulativeCharger;
using Models.Models.DefenseBlock;
using Models.Models.Door;
using Models.Models.EnterLeaveVehicleRequest;
using Models.Models.FirstAidCabinet;
using Models.Models.FurnitureLoot;
using Models.Models.FurnitureLootEntityInventory;
using Models.Models.Grenade;
using Models.Models.Helicopter;
using Models.Models.HideObject;
using Models.Models.HoldingCell;
using Models.Models.InteractEntity;
using Models.Models.InventoryModel;
using Models.Models.KinematicObjectsController;
using Models.Models.LaunderingCable;
using Models.Models.LocationDoor;
using Models.Models.LocationEventCargoSpawnPoint;
using Models.Models.LootEntityInventory;
using Models.Models.LootModel;
using Models.Models.LootNode;
using Models.Models.LootObjectModel.Random;
using Models.Models.LootObjectModel.Static;
using Models.Models.LootableObjectGroup;
using Models.Models.MetalDetector;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.OpenCloseRequest;
using Models.Models.PersonalRepository;
using Models.Models.PlayerObserver;
using Models.Models.Plot;
using Models.Models.PlotCarGarage;
using Models.Models.PlotCarModel;
using Models.Models.PlotContainer;
using Models.Models.PlotContainerInventory;
using Models.Models.PlotHelicopter;
using Models.Models.PlotHelicopterGarage;
using Models.Models.PlotLoot;
using Models.Models.PlotVehicleModel;
using Models.Models.PlotVehicleTrunk;
using Models.Models.PointOfInterest;
using Models.Models.PoliceBadgeRepository;
using Models.Models.PositionModel;
using Models.Models.Roulette;
using Models.Models.SafeClosePanel;
using Models.Models.SafeDoor;
using Models.Models.SecurityAlarm;
using Models.Models.SecurityPanel;
using Models.Models.SettlementCash;
using Models.Models.Shelving;
using Models.Models.StorageBox;
using Models.Models.StorageBoxInventory;
using Models.Models.SubscribeEntity;
using Models.Models.UnlockEntity;
using Models.Models.Vehicle;
using Models.Models.VehicleLootEntityInventory;
using Models.Models.VehicleLootModel;
using Models.Models.VehicleSpawner;
using Models.Models.VehicleTrunk;
using Models.Models.VehicleTrunkInventories;
using Models.Models.VigilantNpc;
using Models.Models.WaterZone;
using Models.Models.WindowBlinds;
using Models.Models.WorldEntitiesSet;
using Models.Physics.PhysicsBodies;
using Models.References;
using Models.References.BankManager;
using Models.References.Barter;
using Models.References.BreakableCollider;
using Models.References.Builder;
using Models.References.Building;
using Models.References.CargoInventory;
using Models.References.CargoSeller;
using Models.References.CashWithdrawal;
using Models.References.CharacterLaundering;
using Models.References.ClanBattle;
using Models.References.Container;
using Models.References.Cop;
using Models.References.Interact;
using Models.References.Location;
using Models.References.Location.LocationTraders;
using Models.References.LootNode;
using Models.References.LootObject;
using Models.References.PersonalRepository;
using Models.References.PoliceBadgeRepository;
using Models.References.Prison;
using Models.References.SecurityAlarm;
using Models.References.Tattoo;
using Models.References.Vehicle;
using Models.References.VigilantNpc;

namespace Models.Models.WorldEntities;

public class WorldEntitiesModel
{
	private readonly Dictionary<int, BattleCharacterModel> _notSpawnedBattleCharacters;

	private readonly Dictionary<int, BattleCharacterModel> _battleCharacters;

	private readonly Dictionary<int, ContainerModel> _containers;

	private readonly Dictionary<int, AccessEntityModel> _accessEntities;

	private readonly Dictionary<int, SecurityAlarmModel> _securityAlarms;

	private readonly Dictionary<int, ILootModel> _loots;

	private readonly Dictionary<int, IVehicleLootModel> _vehicleLoots;

	private readonly Dictionary<int, DoorModel> _doors;

	private readonly Dictionary<int, KinematicObjectsControllerModel> _kinematicObjectsControllers;

	private readonly Dictionary<int, VehicleModel> _vehicles;

	private readonly Dictionary<int, CarModel> _cars;

	private readonly Dictionary<int, HelicopterModel> _helicopters;

	private readonly Dictionary<int, BreakableColliderSetModel> _breakableColliderSets;

	private readonly Dictionary<int, OpenCloseRequestModel> _openCloseRequests;

	private readonly Dictionary<int, UnlockEntityModel> _unlockEntities;

	private readonly Dictionary<int, BreachEntityModel> _breachEntities;

	private readonly Dictionary<int, MetalDetectorModel> _metalDetectors;

	private readonly Dictionary<int, StaticLootObjectModel> _staticLootObjects;

	private readonly Dictionary<int, RandomLootObjectModel> _randomLootObjects;

	private readonly Dictionary<int, IInteractEntityModel> _interactEntities;

	private readonly Dictionary<int, LootNodeModel> _lootNodes;

	private readonly Dictionary<int, SecurityPanelModel> _securityPanels;

	private readonly Dictionary<int, VehicleTrunkModel> _vehicleTrunks;

	private readonly Dictionary<int, CargoModel> _cargos;

	private readonly Dictionary<int, CollectionTableRewardModel> _collectionCargos;

	private readonly Dictionary<int, ICollectionTableModel> _collections;

	private readonly Dictionary<int, CargoOpenWorkbenchModel> _cargoOpenWorkbenches;

	private readonly Dictionary<int, CargoOpenWorkbenchSlotModel> _cargoOpenWorkbenchSlots;

	private readonly Dictionary<int, CargoExchangeWorkbenchModel> _cargoExchangeWorkbenches;

	private readonly Dictionary<int, CargoExchangeWorkbenchSlotModel> _cargoExchangeWorkbenchSlots;

	private readonly Dictionary<int, IBuildingCargoModel> _buildingCargos;

	private readonly Dictionary<int, SubscribeEntityModel> _subscribeEntities;

	private readonly Dictionary<int, SafeDoorModel> _safeDoors;

	private readonly Dictionary<int, SafeClosePanelModel> _safeClosePanels;

	private readonly Dictionary<int, VigilantNpcModel> _vigilantNpc;

	private readonly Dictionary<int, StorageBoxModel> _storages;

	private readonly Dictionary<int, StorageBoxInventoryModel> _storageInventories;

	private readonly Dictionary<int, PlotContainerInventoryModel> _plotContainerInventories;

	private readonly Dictionary<int, PlotContainerModel> _plotContainers;

	private readonly Dictionary<int, ShelvingModel> _shelvings;

	private readonly Dictionary<int, PlotModel> _plots;

	private readonly Dictionary<int, IMoneyWorkbenchModel> _moneyWorkbenches;

	private readonly Dictionary<int, LootEntityInventoryModel> _lootInventories;

	private readonly Dictionary<int, ContainerEntityInventoryModel> _containerInventories;

	private readonly Dictionary<int, VehicleLootEntityInventoryModel> _vehicleLootInventories;

	private readonly Dictionary<int, CargoOpenWorkbenchSlotEntityInventoryModel> _cargoOpenWorkbenchSlotInventories;

	private readonly Dictionary<int, BollardModel> _bollards;

	private readonly Dictionary<int, VehicleSpawnerModel> _vehicleSpawnerModel;

	private readonly Dictionary<int, IBuildingModel> _buildings;

	private readonly Dictionary<int, EnterLeaveVehicleRequestModel> _enterLeaveVehicleRequests;

	private readonly Dictionary<int, GrenadeModel> _grenades;

	private readonly Dictionary<int, CargoInventorySlotModel> _cargoInventorySlots;

	private readonly Dictionary<int, HideObjectModel> _hideObjects;

	private readonly Dictionary<int, CargoExchangerModel> _cargoExchangers;

	private readonly Dictionary<int, PlayerObserverModel> _playerObservers;

	private readonly Dictionary<int, SettlementCashModel> _settlementCashModels;

	private readonly Dictionary<int, IPlotVehicleModel> _plotVehicles;

	private readonly Dictionary<int, IPlotCarModel> _plotCars;

	private readonly Dictionary<int, PlotHelicopterModel> _plotHelicopters;

	private readonly Dictionary<int, PlotVehicleTrunkModel> _plotVehicleTrunks;

	private readonly Dictionary<int, VehicleTrunkInventoriesModel> _vehicleTrunkInventories;

	private readonly Dictionary<int, PlotBuilderSlotModel> _plotBuilderSlots;

	private readonly Dictionary<int, PlotCarGarageModel> _carGarages;

	private readonly Dictionary<int, PlotHelicopterGarageModel> _helicopterGarages;

	private readonly Dictionary<int, LocationDoorModel> _locationDoors;

	private readonly Dictionary<int, BuilderDoorModel> _builderDoors;

	private readonly Dictionary<int, FurnitureLootModel> _furnitureLoots;

	private readonly Dictionary<int, FurnitureLootEntityInventoryModel> _furnitureLootEntityInventories;

	private readonly Dictionary<int, IInventoryModel> _furnitureLootInventories;

	private readonly Dictionary<int, BuildingLootModel> _buildingLoots;

	private readonly Dictionary<int, BuilderLootEntityInventoryModel> _builderLootEntityInventories;

	private readonly Dictionary<int, IInventoryModel> _builderLootInventories;

	private readonly Dictionary<int, WindowBlindsModel> _windowBlindsModel;

	private readonly Dictionary<int, CumulativeChargerModel> _cumulativeChargersModel;

	private readonly Dictionary<int, LocationEventCargoSpawnPointModel> _locationEventCargoSpawnPoints;

	private readonly Dictionary<int, CashLootNodeModel> _cashLootNodes;

	private readonly Dictionary<int, PointOfInterestModel> _pointsOfInterest;

	private readonly Dictionary<int, DefenseBlockPublicModel> _defenseBlockPublicModels;

	private readonly Dictionary<int, DefenseBlockPrivateModel> _defenseBlockPrivateModels;

	private readonly Dictionary<int, WaterZoneModel> _waterZones;

	private readonly Dictionary<int, FirstAidCabinetModel> _firstAidCabinetModels;

	private readonly Dictionary<int, HoldingCellModel> _holdingCells;

	private readonly Dictionary<int, BuyerModel> _buyers;

	private readonly Dictionary<int, BuyerEntityInventoryModel> _buyerInventories;

	private readonly Dictionary<int, CopEquipBoxModel> _copEquipBoxes;

	private readonly Dictionary<int, CopRewardBoxModel> _copRewardBoxes;

	private readonly Dictionary<int, CargoProductionWorkbenchModel> _cargoProductionWorkbenches;

	private readonly Dictionary<int, CargoProductionWorkbenchResultCargoSlotModel> _cargoProductionWorkbenchResultCargoSlots;

	private readonly Dictionary<int, CargoChargeWorkbenchModel> _cargoChargeWorkbenches;

	private readonly Dictionary<int, CryptoWorkbenchPublicModel> _cryptoWorkbenchPublicModels;

	private readonly Dictionary<int, CryptoWorkbenchPrivateModel> _cryptoWorkbenchPrivateModels;

	private readonly Dictionary<int, ArchitectTableModel> _architectTables;

	private readonly Dictionary<int, PlotLootModel> _plotLoots;

	private readonly Dictionary<int, LaunderingCableModel> _plotLaunderingCables;

	private readonly Dictionary<int, PersonalRepositoryModel> _personalRepositoryModels;

	private readonly Dictionary<int, PoliceBadgeRepositoryModel> _policeBadgeRepositoryModels;

	private readonly Dictionary<int, LootableObjectGroupModel> _lootableObjectGroups;

	private readonly WorldEntitiesSetModel _bots;

	private readonly Dictionary<LocationSecurityAlarmDescription, SecurityAlarmModel> _alarmLocationDescription;

	private readonly Dictionary<LocationContainerDescription, ContainerModel> _locationContainers;

	private readonly Dictionary<BreakableColliderSetDescription, BreakableColliderSetModel> _locationBreakableColliderSets;

	private readonly Dictionary<int, BreakableColliderModel> _breakableColliderModels;

	private readonly Dictionary<LocationVigilantNpcDescription, IBuildingModel> _vigilantNpcBuildings;

	private readonly Dictionary<int, IBuildingModel> _buildingsByLootNodes;

	private readonly Dictionary<int, IBuildingModel> _buildingsByCumulativeChargers;

	private readonly Dictionary<int, IBuildingModel> _lootObjectsBuildings;

	private readonly Dictionary<int, IBuildingModel> _cargoBuildings;

	private readonly Dictionary<int, IBuildingModel> _safeDoorBuildings;

	private readonly Dictionary<int, IBuildingModel> _securityAlarmBuildings;

	private readonly Dictionary<LocationBuildingDescription, IBuildingModel> _locationBuildings;

	private readonly Dictionary<PlotSlotDescription, PlotModel> _slotPlotModels;

	private readonly Dictionary<int, PlotSlotDescription> _plotSlotByEntity;

	private readonly Dictionary<int, ContainerModel> _containerByInventory;

	private readonly Dictionary<int, BuyerModel> _buyerByInventory;

	private readonly Dictionary<int, CargoOpenWorkbenchSlotModel> _cargoOpenWorkbenchSlotByInventory;

	private readonly Dictionary<int, StorageBoxModel> _storageByInventory;

	private readonly Dictionary<int, PlotContainerModel> _plotContainerByInventory;

	private readonly Dictionary<int, CargoOpenWorkbenchModel> _cargoOpenWorkbenchBySlot;

	private readonly Dictionary<int, LocationNpcDescription> _npcDescriptions;

	private readonly Dictionary<CargoInventorySlotModel, int> _cargoInventorySlotIds;

	private readonly Dictionary<int, VehicleTrunkInventoriesModel> _vehicleTrunkInventoriesModelByCargoInventorySlot;

	private readonly Dictionary<int, VehicleLootEntityInventoryModel> _vehicleLootInventoryByCargoInventorySlot;

	private readonly Dictionary<int, LocationCargoSellerDescription> _cargoSellers;

	private readonly Dictionary<int, LocationPlanningBoardDescription> _planningBoardDescriptions;

	private readonly Dictionary<int, OutbuildingSlotDescription> _outbuildingByPlotCar;

	private readonly Dictionary<int, OutbuildingSlotDescription> _outbuildingByPlotHelicopter;

	private readonly Dictionary<int, OutbuildingSlotDescription> _outbuildingByCargoProductionWorkbench;

	private readonly Dictionary<int, FurnitureLootEntityInventoryModel> _furnitureLootInventoryByPageInventory;

	private readonly Dictionary<int, FurnitureLootEntityInventoryModel> _furnitureLootInventoryByCargoInventorySlot;

	private readonly Dictionary<int, BuilderLootEntityInventoryModel> _builderLootInventoryByPageInventory;

	private readonly Dictionary<int, BuilderLootEntityInventoryModel> _builderLootInventoryByCargoInventorySlot;

	private readonly Dictionary<int, BuildingLootModel> _buildingLootByInventory;

	private readonly Dictionary<int, IPositionModel> _builderLootInventoryOwnerPositions;

	private readonly Dictionary<int, int> _plotBuilderSlotsEntityIdToParentSlotsEntityId;

	private readonly Dictionary<int, ShelvingModel> _shelvingByCargoInventorySlot;

	private readonly Dictionary<int, DefenseBlockPublicModel> _defenseBlockPublicModelsByEntity;

	private readonly Dictionary<int, LocationBarterTraderDescription> _barterTraders;

	private readonly Dictionary<int, LocationCharacterLaunderingDescription> _characterLaunderers;

	private readonly Dictionary<int, LocationCashWithdrawalDescription> _cashWithdrawal;

	private readonly Dictionary<int, LocationBankManagerDescription> _bankManagers;

	private readonly Dictionary<int, CargoProductionWorkbenchModel> _cargoProductionWorkbenchByResultCargoSlot;

	private readonly Dictionary<int, RouletteModel> _rouletteModels;

	public ReadOnly.Dictionary<int, BattleCharacterModel> NotSpawnedBattleCharacters { get; }

	public ReadOnly.Dictionary<int, BattleCharacterModel> BattleCharacters { get; }

	public ReadOnly.Dictionary<int, ContainerModel> Containers { get; }

	public ReadOnly.Dictionary<int, AccessEntityModel> AccessEntities { get; }

	public ReadOnly.Dictionary<int, ILootModel> Loots { get; }

	public ReadOnly.Dictionary<int, IVehicleLootModel> VehicleLoots { get; }

	public ReadOnly.Dictionary<int, DoorModel> Doors { get; }

	public ReadOnly.Dictionary<int, KinematicObjectsControllerModel> KinematicObjectsControllers { get; }

	public ReadOnly.Dictionary<int, VehicleModel> Vehicles { get; }

	public ReadOnly.Dictionary<int, CarModel> Cars { get; }

	public ReadOnly.Dictionary<int, HelicopterModel> Helicopters { get; }

	public ReadOnly.Dictionary<int, BreakableColliderSetModel> BreakableColliderSets { get; }

	public ReadOnly.Dictionary<int, IBuildingModel> Buildings { get; }

	public ReadOnly.Dictionary<int, MetalDetectorModel> MetalDetectors { get; }

	public ReadOnly.Dictionary<int, StaticLootObjectModel> StaticLootObjects { get; }

	public ReadOnly.Dictionary<int, RandomLootObjectModel> RandomLootObjects { get; }

	public ReadOnly.Dictionary<int, LootNodeModel> LootNodes { get; }

	public ReadOnly.Dictionary<int, SecurityPanelModel> SecurityPanels { get; }

	public ReadOnly.Dictionary<int, VehicleTrunkModel> VehicleTrunks { get; }

	public ReadOnly.Dictionary<int, CargoModel> Cargos { get; }

	public ReadOnly.Dictionary<int, CollectionTableRewardModel> CollectionCargos { get; }

	public ReadOnly.Dictionary<int, ICollectionTableModel> Collections { get; }

	public ReadOnly.Dictionary<int, IMoneyWorkbenchModel> MoneyWorkbenches { get; }

	public ReadOnly.Dictionary<int, CargoOpenWorkbenchModel> CargoOpenWorkbenches { get; }

	public ReadOnly.Dictionary<int, CargoOpenWorkbenchSlotModel> CargoOpenWorkbenchSlots { get; }

	public ReadOnly.Dictionary<int, CargoExchangeWorkbenchModel> CargoExchangeWorkbenches { get; }

	public ReadOnly.Dictionary<int, CargoExchangeWorkbenchSlotModel> CargoExchangeWorkbenchSlots { get; }

	public ReadOnly.Dictionary<int, IBuildingCargoModel> BuildingCargos { get; }

	public ReadOnly.Dictionary<int, StorageBoxModel> Storages { get; }

	public ReadOnly.Dictionary<int, StorageBoxInventoryModel> StorageInventories { get; }

	public ReadOnly.Dictionary<int, PlotContainerInventoryModel> PlotContainerInventories { get; }

	public ReadOnly.Dictionary<int, PlotContainerModel> PlotContainers { get; }

	public ReadOnly.Dictionary<int, ShelvingModel> Shelvings { get; }

	public ReadOnly.Dictionary<int, HideObjectModel> HideObjects { get; }

	public ReadOnly.Dictionary<int, PlayerObserverModel> PlayerObservers { get; }

	public ReadOnly.Dictionary<int, OpenCloseRequestModel> OpenCloseRequests { get; }

	public ReadOnly.Dictionary<int, UnlockEntityModel> UnlockEntities { get; }

	public ReadOnly.Dictionary<int, BreachEntityModel> BreachEntities { get; }

	public ReadOnly.Dictionary<int, EnterLeaveVehicleRequestModel> EnterLeaveVehicleRequests { get; }

	public ReadOnly.Dictionary<int, IInteractEntityModel> InteractEntities { get; }

	public ReadOnly.Dictionary<int, SubscribeEntityModel> SubscribeEntities { get; }

	public ReadOnly.Dictionary<int, SafeDoorModel> SafeDoors { get; }

	public ReadOnly.Dictionary<int, SafeClosePanelModel> SafeClosePanels { get; }

	public ReadOnly.Dictionary<int, VigilantNpcModel> VigilantNpc { get; }

	public ReadOnly.Dictionary<int, SecurityAlarmModel> SecurityAlarms { get; }

	public ReadOnly.Dictionary<int, PlotModel> Plots { get; }

	public ReadOnly.Dictionary<int, LootEntityInventoryModel> LootInventories { get; }

	public ReadOnly.Dictionary<int, ContainerEntityInventoryModel> ContainerInventories { get; }

	public ReadOnly.Dictionary<int, VehicleLootEntityInventoryModel> VehicleLootInventories { get; }

	public ReadOnly.Dictionary<int, CargoOpenWorkbenchSlotEntityInventoryModel> CargoOpenWorkbenchSlotInventories { get; }

	public ReadOnly.Dictionary<int, BollardModel> Bollards { get; }

	public ReadOnly.Dictionary<int, VehicleSpawnerModel> VehicleSpawners { get; }

	public ReadOnly.Dictionary<int, GrenadeModel> Grenades { get; }

	public ReadOnly.Dictionary<int, CargoInventorySlotModel> CargoInventorySlots { get; }

	public ReadOnly.Dictionary<int, CargoExchangerModel> CargoExchangers { get; }

	public ReadOnly.Dictionary<int, PlotBuilderSlotModel> PlotBuilderSlots { get; }

	public ReadOnly.Dictionary<int, BuildingLootModel> BuildingLootByInventory { get; }

	public ReadOnly.Dictionary<int, int> PlotBuilderSlotsEntityIdToParentSlotsEntityId { get; }

	public ReadOnly.Dictionary<int, SettlementCashModel> SettlementCashModels { get; }

	public ReadOnly.Dictionary<int, IPlotVehicleModel> PlotVehicles { get; }

	public ReadOnly.Dictionary<int, IPlotCarModel> PlotCars { get; }

	public ReadOnly.Dictionary<int, PlotHelicopterModel> PlotHelicopters { get; }

	public ReadOnly.Dictionary<int, PlotVehicleTrunkModel> PlotVehicleTrunks { get; }

	public ReadOnly.Dictionary<int, VehicleTrunkInventoriesModel> VehicleTrunkInventories { get; }

	public ReadOnly.Dictionary<int, PlotCarGarageModel> CarGarages { get; }

	public ReadOnly.Dictionary<int, PlotHelicopterGarageModel> HelicopterGarages { get; }

	public ReadOnly.Dictionary<int, LocationDoorModel> LocationDoors { get; }

	public ReadOnly.Dictionary<int, BuilderDoorModel> BuilderDoors { get; }

	public ReadOnly.Dictionary<int, FurnitureLootModel> FurnitureLoots { get; }

	public ReadOnly.Dictionary<int, FurnitureLootEntityInventoryModel> FurnitureLootEntityInventories { get; }

	public ReadOnly.Dictionary<int, IInventoryModel> FurnitureLootInventories { get; }

	public ReadOnly.Dictionary<int, BuildingLootModel> BuildingLoots { get; }

	public ReadOnly.Dictionary<int, BuilderLootEntityInventoryModel> BuilderLootEntityInventories { get; }

	public ReadOnly.Dictionary<int, IInventoryModel> BuilderLootInventories { get; }

	public ReadOnly.Dictionary<int, CumulativeChargerModel> CumulativeChargers { get; }

	public ReadOnly.Dictionary<int, WaterZoneModel> WaterZones { get; }

	public ReadOnly.Dictionary<int, LocationEventCargoSpawnPointModel> LocationEventCargoSpawnPoints { get; }

	public ReadOnly.Dictionary<int, CashLootNodeModel> CashLootNodes { get; }

	public ReadOnly.Dictionary<int, PointOfInterestModel> PointsOfInterest { get; }

	public ReadOnly.Dictionary<int, DefenseBlockPublicModel> DefenseBlockPublicModels { get; }

	public ReadOnly.Dictionary<int, DefenseBlockPrivateModel> DefenseBlockPrivateModels { get; }

	public ReadOnly.Dictionary<int, DefenseBlockPublicModel> DefenseBlockPublicModelsByEntity { get; }

	public ReadOnly.Dictionary<int, FirstAidCabinetModel> FirstAidCabinetModels { get; }

	public ReadOnly.Dictionary<int, HoldingCellModel> HoldingCells { get; }

	public ReadOnly.Dictionary<int, BuyerModel> Buyers { get; }

	public ReadOnly.Dictionary<int, BuyerEntityInventoryModel> BuyerInventories { get; }

	public ReadOnly.Dictionary<int, CopEquipBoxModel> CopEquipBoxes { get; }

	public ReadOnly.Dictionary<int, CopRewardBoxModel> CopRewardBoxes { get; }

	public ReadOnly.Dictionary<int, CargoProductionWorkbenchModel> CargoProductionWorkbenches { get; }

	public ReadOnly.Dictionary<int, CargoProductionWorkbenchResultCargoSlotModel> CargoProductionWorkbenchResultCargoSlots { get; }

	public ReadOnly.Dictionary<int, CargoChargeWorkbenchModel> CargoChargeWorkbenches { get; }

	public ReadOnly.Dictionary<int, CryptoWorkbenchPublicModel> CryptoWorkbenchPublicModels { get; }

	public ReadOnly.Dictionary<int, CryptoWorkbenchPrivateModel> CryptoWorkbenchPrivateModels { get; }

	public ReadOnly.Dictionary<int, ArchitectTableModel> ArchitectTables { get; }

	public ReadOnly.Dictionary<int, PlotLootModel> PlotLoots { get; }

	public ReadOnly.Dictionary<int, LaunderingCableModel> PlotLaunderingCables { get; }

	public ReadOnly.Dictionary<int, PersonalRepositoryModel> PersonalRepositories { get; }

	public ReadOnly.Dictionary<int, PoliceBadgeRepositoryModel> PoliceBadgeRepositories { get; }

	public ReadOnly.Dictionary<int, LootableObjectGroupModel> LootableObjectGroups { get; }

	public IWorldEntitiesSetModel Bots => null;

	public ReadOnly.Dictionary<LocationContainerDescription, ContainerModel> LocationContainers { get; }

	public ReadOnly.Dictionary<BreakableColliderSetDescription, BreakableColliderSetModel> LocationBreakableColliderSets { get; }

	public ReadOnly.Dictionary<int, BreakableColliderModel> BreakableColliderModels { get; }

	public ReadOnly.Dictionary<LocationSecurityAlarmDescription, SecurityAlarmModel> LocationSecurityAlarms { get; }

	public ReadOnly.Dictionary<LocationVigilantNpcDescription, IBuildingModel> VigilantNpcBuildings { get; }

	public ReadOnly.Dictionary<int, IBuildingModel> BuildingsByLootNodes { get; }

	public ReadOnly.Dictionary<int, IBuildingModel> BuildingsByCumulativeChargers { get; }

	public ReadOnly.Dictionary<int, IBuildingModel> LootObjectsBuildings { get; }

	public ReadOnly.Dictionary<int, IBuildingModel> CargoBuildings { get; }

	public ReadOnly.Dictionary<int, IBuildingModel> SafeDoorBuildings { get; }

	public ReadOnly.Dictionary<int, IBuildingModel> SecurityAlarmBuildings { get; }

	public ReadOnly.Dictionary<LocationBuildingDescription, IBuildingModel> LocationBuildings { get; }

	public ReadOnly.Dictionary<PlotSlotDescription, PlotModel> SlotPlotModels { get; }

	public ReadOnly.Dictionary<int, PlotSlotDescription> PlotSlotByEntity { get; }

	public ReadOnly.Dictionary<int, ContainerModel> ContainerByInventory { get; }

	public ReadOnly.Dictionary<int, BuyerModel> BuyerByInventory { get; }

	public ReadOnly.Dictionary<int, CargoOpenWorkbenchSlotModel> CargoOpenWorkbenchSlotByInventory { get; }

	public ReadOnly.Dictionary<int, StorageBoxModel> StorageByInventory { get; }

	public ReadOnly.Dictionary<int, PlotContainerModel> PlotContainerByInventory { get; }

	public ReadOnly.Dictionary<int, CargoOpenWorkbenchModel> CargoOpenWorkbenchBySlot { get; }

	public ReadOnly.Dictionary<int, LocationNpcDescription> NpcDescriptions { get; }

	public ReadOnly.Dictionary<CargoInventorySlotModel, int> CargoInventorySlotIds { get; }

	public ReadOnly.Dictionary<int, VehicleTrunkInventoriesModel> VehicleTrunkInventoriesModelByCargoInventorySlot { get; }

	public ReadOnly.Dictionary<int, VehicleLootEntityInventoryModel> VehicleLootInventoryByCargoInventorySlot { get; }

	public ReadOnly.Dictionary<int, LocationCargoSellerDescription> CargoSellers { get; }

	public ReadOnly.Dictionary<int, LocationPlanningBoardDescription> PlanningBoardDescriptions { get; }

	public ReadOnly.Dictionary<int, OutbuildingSlotDescription> OutbuildingByPlotCar { get; }

	public ReadOnly.Dictionary<int, OutbuildingSlotDescription> OutbuildingByPlotHelicopter { get; }

	public ReadOnly.Dictionary<int, OutbuildingSlotDescription> OutbuildingByCargoProductionWorkbench { get; }

	public ReadOnly.Dictionary<int, FurnitureLootEntityInventoryModel> FurnitureLootInventoryByPageInventory { get; }

	public ReadOnly.Dictionary<int, FurnitureLootEntityInventoryModel> FurnitureLootInventoryByCargoInventorySlot { get; }

	public ReadOnly.Dictionary<int, BuilderLootEntityInventoryModel> BuilderLootInventoryByPageInventory { get; }

	public ReadOnly.Dictionary<int, BuilderLootEntityInventoryModel> BuilderLootInventoryByCargoInventorySlot { get; }

	public ReadOnly.Dictionary<int, ShelvingModel> ShelvingByCargoInventorySlot { get; }

	public ReadOnly.Dictionary<int, LocationBarterTraderDescription> BarterTraders { get; }

	public ReadOnly.Dictionary<int, LocationCharacterLaunderingDescription> CharacterLaunderers { get; }

	public ReadOnly.Dictionary<int, LocationCashWithdrawalDescription> CashWithdrawal { get; }

	public ReadOnly.Dictionary<int, LocationBankManagerDescription> BankManagers { get; }

	public ReadOnly.Dictionary<int, CargoProductionWorkbenchModel> CargoProductionWorkbenchByResultCargoSlot { get; }

	public ReadOnly.Dictionary<int, RouletteModel> RouletteModels { get; }

	public void AddBattleCharacter(int id, BattleCharacterModel battleCharacterModel)
	{
	}

	public void RemoveBattleCharacter(int id)
	{
	}

	public void AddUnlockBuilderPanel(int entityId, Vector3 position)
	{
	}

	public void RemoveUnlockBuilderPanel(int entityId)
	{
	}

	public void AddContainer(int id, ContainerModel containerModel)
	{
	}

	public void RemoveContainer(int id)
	{
	}

	private void AddAccessEntity(int id, AccessEntityModel accessEntityModel)
	{
	}

	private void RemoveAccessEntity(int id)
	{
	}

	public void AddContainerInventory(int id, ContainerEntityInventoryModel containerEntityInventoryModel)
	{
	}

	public void RemoveContainerInventory(int id)
	{
	}

	public void AddLoot(int id, ILootModel lootModel)
	{
	}

	public void RemoveLoot(int id)
	{
	}

	public void AddLootInventory(int id, LootEntityInventoryModel lootEntityInventoryModel)
	{
	}

	public void RemoveLootInventory(int id)
	{
	}

	public void AddVehicleLoot(int id, IVehicleLootModel vehicleLootModel)
	{
	}

	public void RemoveVehicleLoot(int id)
	{
	}

	public void AddVehicleLootInventory(int id, VehicleLootEntityInventoryModel vehicleLootEntityInventoryModel)
	{
	}

	public void RemoveVehicleLootInventory(int id)
	{
	}

	public void AddVehicleLootCargoInventorySlot(int id, CargoInventorySlotModel slotModel, VehicleLootEntityInventoryModel vehicleLootEntityInventoryModel)
	{
	}

	public void RemoveVehicleLootCargoInventorySlot(int id)
	{
	}

	private void AddDoor(int id, DoorModel doorModel, IInteractEntityModel interactModel)
	{
	}

	private void RemoveDoor(int id)
	{
	}

	public void AddBuilderDoor(BuilderDoorModel model)
	{
	}

	public void RemoveBuilderDoor(BuilderDoorModel model)
	{
	}

	public void AddLocationDoor(LocationDoorModel model)
	{
	}

	public void RemoveLocationDoor(LocationDoorModel model)
	{
	}

	public void AddKinematicObjectsController(int id, KinematicObjectsControllerModel kinematicObjectsControllerModel)
	{
	}

	public void RemoveKinematicObjectsController(int id)
	{
	}

	public void AddPlotKinematicObjectsController(int id, KinematicObjectsControllerModel kinematicObjectsControllerModel, PlotSlotDescription plotSlotDescription)
	{
	}

	public void RemovePlotKinematicObjectsController(int id)
	{
	}

	public void AddPlayerObserver(int id, PlayerObserverModel model)
	{
	}

	public void RemovePlayerObserver(int id)
	{
	}

	public void AddVehicle(int id, VehicleModel vehicleModel)
	{
	}

	public void RemoveVehicle(int id)
	{
	}

	public void AddCar(int id, CarModel carModel)
	{
	}

	public void RemoveCar(int id)
	{
	}

	public void AddHelicopter(int id, HelicopterModel helicopterModel)
	{
	}

	public void RemoveHelicopter(int id)
	{
	}

	private void AddVehicleCargoInventorySlotsInteractEntity(CargoInventoryDescription inventoryDescription, int carTrunkId, IInteractEntityModel interactEntityModel)
	{
	}

	private void RemoveVehicleCargoInventorySlotsInteractEntity(CargoInventoryDescription inventoryDescription, int carTrunkId)
	{
	}

	public void AddVehicleTrunk(int id, VehicleTrunkModel vehicleTrunkModel, VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel)
	{
	}

	public void RemoveVehicleTrunk(int id)
	{
	}

	public void AddVehicleTrunkCargoSlot(int id, CargoInventorySlotModel slotModel, VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel)
	{
	}

	public void RemoveVehicleTrunkCargoSlot(int id)
	{
	}

	public void AddBreakableColliderSet(int id, BreakableColliderSetModel breakableColliderSetModel)
	{
	}

	public void RemoveBreakableColliderSet(int id)
	{
	}

	public void AddBuilding(int id, IBuildingModel buildingModel)
	{
	}

	public void RemoveBuilding(int id)
	{
	}

	public void AddMetalDetector(int id, MetalDetectorModel metalDetectorModel)
	{
	}

	public void RemoveMetalDetector(int id)
	{
	}

	public void AddBot(int id)
	{
	}

	public void RemoveBot(int id)
	{
	}

	public void AddHideObject(int id, HideObjectModel hideObjectModel)
	{
	}

	public void RemoveHideObject(int id)
	{
	}

	public void AddSubscribeEntity(int id, SubscribeEntityModel subscribeEntityModel)
	{
	}

	public void RemoveSubscribeEntity(int id)
	{
	}

	public void AddCargo(int id, CargoModel cargoModel)
	{
	}

	public void RemoveCargo(int id)
	{
	}

	public void AddStorageBox(StorageBoxModel storageBoxModel)
	{
	}

	public void RemoveStorageBox(StorageBoxModel storageBoxModel)
	{
	}

	public void AddPlotContainer(PlotContainerModel plotContainerModel)
	{
	}

	public void RemovePlotContainer(PlotContainerModel plotContainerModel)
	{
	}

	public void AddStorageBoxInventory(int id, StorageBoxInventoryModel storageBoxInventoryModel)
	{
	}

	public void RemoveStorageBoxInventory(int id)
	{
	}

	public void AddPlotContainerInventory(int id, PlotContainerInventoryModel plotContainerInventory)
	{
	}

	public void RemovePlotContainerInventory(int id)
	{
	}

	public void AddPlot(int id, PlotModel plotModel)
	{
	}

	public void RemovePlot(int id)
	{
	}

	public void AddCargoOpenWorkbench(CargoOpenWorkbenchModel model, OutbuildingSlotDescription outbuildingSlotDescription)
	{
	}

	public void RemoveCargoOpenWorkbench(CargoOpenWorkbenchModel model)
	{
	}

	public void AddCargoOpenWorkbenchSlotInventory(int id, CargoOpenWorkbenchSlotEntityInventoryModel cargoOpenWorkbenchSlotEntityInventoryModel)
	{
	}

	public void RemoveCargoOpenWorkbenchSlotInventory(int id)
	{
	}

	public void AddCargoExchangeWorkbench(CargoExchangeWorkbenchModel model, OutbuildingSlotDescription outbuildingSlotDescription)
	{
	}

	public void RemoveCargoExchangeWorkbench(CargoExchangeWorkbenchModel model)
	{
	}

	public void AddBollard(int id, BollardModel bollardModel)
	{
	}

	public void RemoveBollard(int id)
	{
	}

	public void AddVehicleSpawner(int id, VehicleTypeDescription vehicleType, Vector3 position, IReadOnlyList<OrientedPoint> pointsTransforms, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
	{
	}

	public void RemoveVehicleSpawner(int id)
	{
	}

	public void AddCollectionTable(ICollectionTableModel model, OutbuildingSlotDescription outbuildingSlot)
	{
	}

	public void RemoveCollectionTable(ICollectionTableModel model)
	{
	}

	public void AddShelving(ShelvingModel model)
	{
	}

	public void RemoveShelving(ShelvingModel model)
	{
	}

	public void AddMoneyWorkbench(IMoneyWorkbenchModel model)
	{
	}

	public void RemoveMoneyWorkbench(IMoneyWorkbenchModel model)
	{
	}

	public void AddTattooMaster(int id, LocationTattooUnlockDescription tattooUnlockDescription)
	{
	}

	public void AddClanBattleConquestObject(int id, LocationClanBattleConquestObjectDescription conquestObjectDescription)
	{
	}

	public void AddCopPoint(int id, LocationCopPointDescription copPointDescription)
	{
	}

	public void AddPrisonEscape(int id, LocationPrisonEscapeDescription prisonEscapeDescription)
	{
	}

	public void AddNpc(int id, LocationNpcDescription locationNpcDescription)
	{
	}

	public void RemoveNpc(int id)
	{
	}

	public void AddGrenade(int id, GrenadeModel grenadeModel)
	{
	}

	public void RemoveGrenade(int id)
	{
	}

	public void AddCargoSeller(int id, LocationCargoSellerDescription description)
	{
	}

	public void RemoveCargoSeller(int id)
	{
	}

	public void AddCargoExchanger(int id, CargoExchangerModel cargoExchangerModel)
	{
	}

	public void RemoveCargoExchanger(int id)
	{
	}

	public void AddSettlementCash(int id, SettlementCashModel settlementCashModel)
	{
	}

	public void RemoveSettlementCash(int id)
	{
	}

	public void AddCarGarage(int id, PlotCarGarageModel model)
	{
	}

	public void RemoveCarGarage(int id)
	{
	}

	public void AddHelicopterGarage(int id, PlotHelicopterGarageModel model)
	{
	}

	public void RemoveHelicopterGarage(int id)
	{
	}

	public void AddPlotCar(int id, IPlotCarModel model)
	{
	}

	public void RemovePlotCar(int id)
	{
	}

	public void AddPlotHelicopter(int id, PlotHelicopterModel model)
	{
	}

	public void RemovePlotHelicopter(int id)
	{
	}

	private void AddPlotVehicleSlotInteraction(int id, IPlotVehicleModel plotVehicleModel)
	{
	}

	public void AddPlotVehicleTrunkInteraction(IPlotVehicleModel plotVehicleModel)
	{
	}

	public void RemovePlotVehicleTrunkInteraction(int id)
	{
	}

	public void AddPlotCarUpgradeHolders(IPlotCarModel plotCarModel)
	{
	}

	public void RemovePlotCarUpgradeHolders(int plotCarEntityId)
	{
	}

	public void AddPlotVehicleTrunk(PlotVehicleTrunkModel plotVehicleTrunkModel, VehicleTrunkInventoriesModel vehicleTrunkInventoriesModel)
	{
	}

	public void RemovePlotVehicleTrunk(int id)
	{
	}

	public void AddNotSpawnedBattleCharacter(BattleCharacterModel battleCharacterModel)
	{
	}

	public void RemoveNotSpawnedBattleCharacter(int id)
	{
	}

	private void AddPlotBuilderSlot(int entityId, PlotBuilderSlotModel slotModel, IInteractEntityModel interactEntityModel)
	{
	}

	private void RemovePlotBuilderSlot(int entityId)
	{
	}

	public void AddMainBuilding(PlotModel plotModel)
	{
	}

	public void RemoveMainBuilding(PlotModel plotModel)
	{
	}

	public void AddOutbuilding(PlotModel plotModel, OutbuildingSlotDescription outbuildingSlotDescription)
	{
	}

	public void RemoveOutbuilding(PlotModel plotModel, OutbuildingSlotDescription outbuildingSlotDescription)
	{
	}

	public void AddCompoundWall(PlotModel plotModel)
	{
	}

	public void RemoveCompoundWall(PlotModel plotModel)
	{
	}

	private void AddToDefenseBlockPublicModelsByEntity(IEnumerable<int> doorIds, DefenseBlockPublicModel defenseBlockPublicModel)
	{
	}

	private void RemoveFromDefenseBlockPublicModelsByEntity(IEnumerable<int> doorIds)
	{
	}

	public void AddFurnitureLoot(FurnitureLootModel model)
	{
	}

	public void RemoveFurnitureLoot(int id)
	{
	}

	public void AddFurnitureLootInventory(FurnitureLootEntityInventoryModel model)
	{
	}

	public void RemoveFurnitureLootInventory(int id)
	{
	}

	public void AddFurnitureLootInventoryPage(int id, IInventoryModel pageInventoryModel, FurnitureLootEntityInventoryModel entityInventoryModel)
	{
	}

	public void RemoveFurnitureLootInventoryPage(int id)
	{
	}

	public void AddFurnitureLootCargoInventorySlot(int id, CargoInventorySlotModel slotModel, FurnitureLootEntityInventoryModel entityInventoryModel)
	{
	}

	public void RemoveFurnitureLootCargoInventorySlot(int id)
	{
	}

	public void AddBuildingLoot(BuildingLootModel model, PlotSlotDescription plotSlotDescription)
	{
	}

	public void RemoveBuildingLoot(int id)
	{
	}

	public void AddBuilderLootInventory(BuilderLootEntityInventoryModel model)
	{
	}

	public void RemoveBuilderLootInventory(int id)
	{
	}

	public void AddBuilderLootInventoryPage(int id, IInventoryModel pageInventoryModel, BuilderLootEntityInventoryModel entityInventoryModel)
	{
	}

	public void RemoveBuilderLootInventoryPage(int id)
	{
	}

	public void AddBuilderLootCargoInventorySlot(int id, CargoInventorySlotModel slotModel, BuilderLootEntityInventoryModel entityInventoryModel)
	{
	}

	public void RemoveBuilderLootCargoInventorySlot(int id)
	{
	}

	public void AddWindowBlinds(WindowBlindsModel model)
	{
	}

	public void RemoveWindowBlinds(WindowBlindsModel model)
	{
	}

	public void AddLocationEventCargoSpawnPoint(int id, LocationEventCargoSpawnPointModel locationEventCargoSpawnPointModel)
	{
	}

	public void RemoveLocationEventCargoSpawnPoint(int id)
	{
	}

	public void AddCashLootNode(int id, CashLootNodeModel cashLootNodeModel)
	{
	}

	public void RemoveCashLootNode(int id)
	{
	}

	public void AddPointOfInterest(int id, PointOfInterestModel pointOfInterestModel)
	{
	}

	public void RemovePointOfInterest(int id)
	{
	}

	public void AddLocationLootNode(int id, LocationLootNodeDescription description, LootNodeData data)
	{
	}

	public void RemoveLocationLootNode(int id)
	{
	}

	private void RemoveLootNodeEntity(int entityId)
	{
	}

	public void AddLocationStaticLootObject(int id, StaticLootObjectDescription description, IPrimitiveData<bool> data)
	{
	}

	public void RemoveLocationStaticLootObject(int id)
	{
	}

	public void AddLocationRandomLootObject(int id, RandomLootObjectDescription description, RandomLootObjectData data)
	{
	}

	public void RemoveLocationRandomLootObject(int id)
	{
	}

	private void AddLootNodeEntity(LocationLootNodeDescription lootNodeDescription, LootNodeModel lootNodeModel)
	{
	}

	private void AddStaticLootObjectEntity(StaticLootObjectModel staticLootObjectModel)
	{
	}

	private void AddRandomLootObjectEntity(RandomLootObjectModel randomLootObjectModel)
	{
	}

	public void AddDefenseBlockPublicModel(int id, DefenseBlockPublicModel defenseBlockPublicModel, IReadOnlyCollection<int> connectedEntityIds)
	{
	}

	public void RemoveDefenseBlockPublicModel(int id, IReadOnlyCollection<int> connectedEntityIds)
	{
	}

	public void AddDefenseBlockPrivateModel(int id, DefenseBlockPrivateModel defenseBlockPrivateModel)
	{
	}

	public void RemoveDefenseBlockPrivateModel(int id)
	{
	}

	public void AddWaterZone(WaterZoneModel waterZone)
	{
	}

	public void RemoveWaterZone(WaterZoneModel waterZone)
	{
	}

	public void AddFirstAidCabinet(FirstAidCabinetModel model)
	{
	}

	public void RemoveFirstAidCabinet(FirstAidCabinetModel model)
	{
	}

	public void AddHoldingCell(int id, HoldingCellModel holdingCell)
	{
	}

	public void RemoveHoldingCell(int id)
	{
	}

	public void AddBuyer(int id, BuyerModel buyerModel)
	{
	}

	public void RemoveBuyer(int id)
	{
	}

	public void AddBuyerInventory(int id, BuyerEntityInventoryModel buyerEntityInventoryModel)
	{
	}

	public void RemoveBuyerInventory(int id)
	{
	}

	public void AddBarterTrader(int id, LocationBarterTraderDescription barterTraderDescription)
	{
	}

	public void RemoveBarterTrader(int id)
	{
	}

	public void AddCopRewardBox(int id, CopRewardBoxModel copRewardBoxModel, LocationCopRewardBoxDescription copRewardBox)
	{
	}

	public void RemoveCopRewardBox(int id)
	{
	}

	public void AddCryptoWorkbenchPublicModel(int id, CryptoWorkbenchPublicModel model, OutbuildingSlotDescription outbuildingSlotDescription)
	{
	}

	public void RemoveCryptoWorkbenchPublicModel(int id)
	{
	}

	public void AddCryptoWorkbenchPrivateModel(CryptoWorkbenchPrivateModel model)
	{
	}

	public void RemoveCryptoWorkbenchPrivateModel(int id)
	{
	}

	public void AddCharacterLaundering(int id, LocationCharacterLaunderingDescription characterLaundering)
	{
	}

	public void RemoveCharacterLaundering(int id)
	{
	}

	public void AddCashWithdrawal(int id, LocationCashWithdrawalDescription cashWithdrawal)
	{
	}

	public void RemoveCashWithdrawal(int id)
	{
	}

	public void AddBankManager(int id, LocationBankManagerDescription bankManager)
	{
	}

	public void RemoveBankManager(int id)
	{
	}

	public void AddPlotCargoProductionWorkbench(CargoProductionWorkbenchModel model, PlotSlotDescription plotSlot, OutbuildingSlotDescription outbuildingSlot)
	{
	}

	public void RemovePlotCargoProductionWorkbench(CargoProductionWorkbenchModel model)
	{
	}

	public void AddCargoChargeWorkbench(CargoChargeWorkbenchModel model, PlotSlotDescription plotSlotDescription, OutbuildingSlotDescription outbuildingSlotDescription)
	{
	}

	public void RemoveCargoChargeWorkbench(CargoChargeWorkbenchModel model)
	{
	}

	public void AddArchitectTable(ArchitectTableModel model)
	{
	}

	public void RemoveArchitectTable(int id)
	{
	}

	public void AddRoulette(int id, RouletteModel roulette)
	{
	}

	public void RemoveRoulette(int id)
	{
	}

	public void AddPlotLoot(PlotLootModel model)
	{
	}

	public void RemovePlotLoot(int id)
	{
	}

	public void AddLaunderingCable(int entityId, LaunderingCableModel model)
	{
	}

	public void RemoveLaunderingCable(int id)
	{
	}

	public void AddPersonalRepository(int id, PersonalRepositoryModel model, LocationPersonalRepositoryDescription locationDescription)
	{
	}

	public void RemovePersonalRepository(int id)
	{
	}

	public void AddPoliceBadgeRepository(int id, PoliceBadgeRepositoryModel model, LocationPoliceBadgeRepositoryDescription locationDescription)
	{
	}

	public void RemovePoliceBadgeRepository(int id)
	{
	}

	public void AddLootableObjectGroup(int id, LootableObjectGroupModel lootableObjectGroupModel)
	{
	}

	public void RemoveLootableObjectGroup(int id)
	{
	}

	public void Clear()
	{
	}
}
