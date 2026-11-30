using System.Collections;
using System.Collections.Generic;
using ClientCore.DataTickModel;
using Framework.Replication.Data.Primitive;
using Game.Battle.EntityModel;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Plot;
using Models.Data;
using Models.Data.Car;
using Models.Data.DefenseBlock;
using Models.Data.FurnitureLoot;
using Models.Data.Helicopter;
using Models.Data.HoldingCell;
using Models.Data.Settlement;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Data.Settlement.CryptoWorkbench;
using Models.Data.Settlement.Loot;
using Models.Data.Settlement.PlotContainer;
using Models.Data.Settlement.Storage;
using Models.Data.Vehicle;
using Models.Data.VehicleLoot;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PlotCarModel;
using Models.Models.SecurityAlarm;
using Models.Models.WorldEntities;
using Models.References.SecurityAlarm;
using Models.Utils.Collections;

namespace Game.Battle
{
	public interface IBattleEntitiesModel : IEnumerable<IEntityModel>, IEnumerable
	{
		PlayerEntityModel Player { get; }

		PlotEntityModel SelfPlot { get; }

		IEntityModel this[int id] { get; }

		WorldEntitiesModel WorldEntitiesModel { get; }

		PhysicsBodiesModel PhysicsBodiesModel { get; }

		ReadOnlyDictionaryNonAlloc<int, IEntityModel> EntityModels { get; }

		Dictionary<int, IEntityModel>.ValueCollection EntityModelsValues { get; }

		PhysicsSceneModel PhysicsScene { get; }

		ReadOnlyDictionaryNonAlloc<LocationSecurityAlarmDescription, SecurityAlarmModel> SecurityAlarmByDescription { get; }

		void SetSelfPlot(PlotEntityModel value);

		PlayerEntityModel CreatePlayer(int id, BattleCharacterData data);

		void CreateBattleCharacter(int id, BattleCharacterData data, BattleCharacterData simulatedData);

		void CreateContainer(int id, ContainerData data);

		void CreateInventoryContainer(int id, ContainerEntityInventoryData data);

		void CreateLoot(int id, LootData data);

		void CreateLootInventory(int id, LootEntityInventoryData data);

		void CreateLocationDoor(int id, LocationDoorData data);

		void CreateKinematicObjectsController(int id, KinematicObjectsControllerData data);

		void CreateCar(int id, CarData data);

		void CreateHelicopter(int id, HelicopterData data);

		void CreateBreakableColliderSet(int id, BreakableColliderSetData data);

		void CreateBuildingModel(int id, BuildingData data);

		void CreateMetalDetectorModel(int id, MetalDetectorData metalDetectorData);

		void CreateTrunkModel(int id, VehicleEntityTrunkData data);

		void CreateCargoModel(int id, CargoDroppedData data);

		void CreateVehicleLootModel(int id, VehicleLootData vehicleLootData);

		void CreateVehicleLootInventoryModel(int id, VehicleLootEntityInventoryData data);

		void CreateStorageBoxInventory(int id, StorageBoxInventoryData data);

		void CreatePlotContainerInventory(int id, PlotContainerInventoryData data);

		void CreateCargoOpenWorkbenchSlotInventory(int id, CargoOpenWorkbenchSlotPrivateData data);

		void CreatePlot(int id, PlotData plotData);

		void CreateGrenade(int id, GrenadeData data);

		void CreateCargoExchanger(int id, CargoExchangerData data);

		void CreateSettlementCash(int id, SettlementCashPublicData data);

		void CreatePlotCarTrunk(int id, PlotCarTrunkEntityData data);

		void CreatePlotHelicopterTrunk(int id, PlotHelicopterTrunkEntityData data);

		void CreateFurnitureLoot(int id, FurnitureLootData data);

		void CreateFurnitureLootInventory(int id, FurnitureLootEntityInventoryData data);

		void CreateBuilderLootInventory(int id, BuilderLootEntityInventoryData data);

		void CreateLocationEventCargo(int id, LocationEventCargoData data);

		void CreateCashLootNode(int id, CashLootNodeData data);

		void CreateLocationLootNode(int id, LootNodeData data);

		void CreateLocationStaticLootObject(int id, IPrimitiveData<bool> data);

		void CreateLocationRandomLootObject(int id, RandomLootObjectData data);

		void CreateDefenseBlockPrivate(int id, DefenseBlockPrivateData data);

		void CreateLocationDefenseBlock(int id, DefenseBlockPublicData data);

		void CreateHoldingCell(int id, HoldingCellData data);

		void CreateBuyer(int id, BuyerData data);

		void CreateBuyerInventory(int id, BuyerEntityInventoryData data);

		void CreateCopRewardBox(int id, CopRewardBoxInventoryData copRewardBoxInventoryData);

		void CreateCryptoWorkbench(int id, CryptoWorkbenchDatabaseData cryptoWorkbenchDatabaseData);

		void CreateRoulette(int id, RouletteData data, IDataTickModel dataTickModel);

		void CreatePlotLoot(int id, PlotLootData data);

		void CreatePointOfInterest(int id, PointOfInterestData data);

		void CreatePersonalRepository(int id, PersonalRepositoryData data);

		void CreatePoliceBadgeRepository(int id, PoliceBadgeRepositoryData data);

		void Remove(int id);

		bool TryGetValue(int id, out IEntityModel entity);

		bool TryGetPlotCarModel(int id, out IPlotCarModel data);
	}
}
