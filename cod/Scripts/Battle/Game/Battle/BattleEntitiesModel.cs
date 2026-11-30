using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ClientCore.CharacterSlotsModel;
using ClientCore.DataTickModel;
using ClientCore.Time;
using Framework.Replication.Data.Primitive;
using Game.Battle.DirtyCash;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Inventory;
using Game.Global;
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
using Models.Models.BattleCharacter;
using Models.Models.KinematicObjectsController;
using Models.Models.LocationPlotSpots;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PlayerBattle;
using Models.Models.Plot;
using Models.Models.PlotCarModel;
using Models.Models.SecurityAlarm;
using Models.Models.Settlement;
using Models.Models.SettlementBonus;
using Models.Models.WorldEntities;
using Models.Models.WorldSettingsOverride;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Character;
using Models.References.Location;
using Models.References.Realm;
using Models.References.Replication;
using Models.References.SecurityAlarm;
using Models.Replication.EntitiesParams;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;
using Models.Utils.Collections;
using Models.Utils.Pool;

namespace Game.Battle
{
	public class BattleEntitiesModel : IBattleEntitiesModel, IEnumerable<IEntityModel>, IEnumerable
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PlayerBattleModel _playerBattleModel;

		private readonly InventoryModels _inventoryModels;

		private readonly WorldSettingsOverrideModel _worldSettingsOverrideModel;

		private readonly EntitiesParamsModel _entitiesParamsModel;

		private readonly SettlementModel _settlementModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly LocationDescriptionEntitiesModel _locationDescriptionEntitiesModel;

		private readonly Dictionary<int, IEntityModel> _models;

		private readonly Dictionary<int, PlotModel> _plotsModels;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly IReplicationGridLayers _replicationGridLayers;

		private readonly Dictionary<LocationSecurityAlarmDescription, SecurityAlarmModel> _securityAlarmByDescription;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<LocationSecurityAlarmDescription, SecurityAlarmModel> _003CSecurityAlarmByDescription_003Ek__BackingField;

		private static Pool<TimelineSnapshotsData<GrenadeTimelineData>> _grenadeSnapshots;

		private static Pool<TimelineExtrapolationsData<GrenadeTimelineData>> _grenadeExtrapolations;

		private readonly ClientCharacterSlotsModel _characterSlotModel;

		private readonly VehiclesClientModel _vehiclesModel;

		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private readonly LocationDescription _location;

		private readonly SectorDescription _sector;

		private readonly SettlementBonusModel _settlementBonusModel;

		private readonly GlobalModel _globalModel;

		private readonly TimeModel _timeModel;

		private readonly DirtyCashModel _laptopDirtyCashModel;

		private readonly PlotGradeDescription _plotGrade;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<int, IEntityModel> _003CEntityModels_003Ek__BackingField;

		public ReadOnlyDictionaryNonAlloc<LocationSecurityAlarmDescription, SecurityAlarmModel> SecurityAlarmByDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityAlarmByDescription_003Ek__BackingField;
			}
		}

		public PlayerEntityModel Player { get; private set; }

		public PlotEntityModel SelfPlot { get; private set; }

		public IEntityModel this[int id]
		{
			get
			{
				return null;
			}
		}

		public WorldEntitiesModel WorldEntitiesModel
		{
			get
			{
				return null;
			}
		}

		public PhysicsBodiesModel PhysicsBodiesModel
		{
			get
			{
				return null;
			}
		}

		public ReadOnlyDictionaryNonAlloc<int, IEntityModel> EntityModels
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityModels_003Ek__BackingField;
			}
		}

		public PhysicsSceneModel PhysicsScene
		{
			get
			{
				return null;
			}
		}

		public Dictionary<int, IEntityModel>.ValueCollection EntityModelsValues
		{
			get
			{
				return null;
			}
		}

		public BattleEntitiesModel(PhysicsSceneModel physicsSceneModel, ClientCharacterSlotsModel characterSlotsModel, VehiclesClientModel vehiclesClientModel, LocationPlotSpotsModel locationPlotSpotsModel, LocationDescription location, SettlementBonusModel settlementBonusModel, PlayerBattleModel playerBattleModel, InventoryModels inventoryModels, WorldSettingsOverrideModel worldSettingsOverrideModel, EntitiesParamsModel entitiesParamsModel, SettlementModel settlementModel, PhysicsBodiesModel physicsBodiesModel, LocationDescriptionEntitiesModel locationDescriptionEntitiesModel, WorldEntitiesModel worldEntitiesModel, IReplicationGridLayers replicationGridLayers, SectorDescription sector, GlobalModel globalModel, TimeModel timeModel, DirtyCashModel laptopDirtyCashModel)
		{
		}

		public void SetSelfPlot(PlotEntityModel value)
		{
		}

		public PlayerEntityModel CreatePlayer(int id, BattleCharacterData data)
		{
			return null;
		}

		public void CreateBattleCharacter(int id, BattleCharacterData data, BattleCharacterData simulatedData)
		{
		}

		public void CreateContainer(int id, ContainerData data)
		{
		}

		public void CreateInventoryContainer(int id, ContainerEntityInventoryData data)
		{
		}

		public void CreateLoot(int id, LootData data)
		{
		}

		public void CreateLootInventory(int id, LootEntityInventoryData data)
		{
		}

		public void CreateVehicleLootModel(int id, VehicleLootData data)
		{
		}

		public void CreateVehicleLootInventoryModel(int id, VehicleLootEntityInventoryData data)
		{
		}

		public void CreateLocationDoor(int id, LocationDoorData data)
		{
		}

		public void CreateKinematicObjectsController(int id, KinematicObjectsControllerData data)
		{
		}

		private KinematicObjectsControllerModel CreatePlotKinematicObjectsControllerModel(int id, KinematicObjectsControllerData data)
		{
			return null;
		}

		public void CreateCar(int id, CarData data)
		{
		}

		public void CreateHelicopter(int id, HelicopterData data)
		{
		}

		public void CreateBreakableColliderSet(int id, BreakableColliderSetData data)
		{
		}

		public void CreateBuildingModel(int id, BuildingData data)
		{
		}

		public void CreateMetalDetectorModel(int id, MetalDetectorData data)
		{
		}

		public void CreateTrunkModel(int id, VehicleEntityTrunkData data)
		{
		}

		public void CreateCargoModel(int id, CargoDroppedData data)
		{
		}

		private BattleCharacterModel AddBattleCharacter(int id, BattleCharacterConfig config, PhysicsBodyId bodyId, BattleCharacterData battleCharacterData, PlayerBattleModel playerBattleModel)
		{
			return null;
		}

		private PhysicsBodyId AddPhysicsCharacter(BattleCharacterData data, PhysicsCharacterConfig physicsConfig, bool isCrouch)
		{
			return default(PhysicsBodyId);
		}

		public void CreateStorageBoxInventory(int id, StorageBoxInventoryData data)
		{
		}

		public void CreatePlotContainerInventory(int id, PlotContainerInventoryData data)
		{
		}

		public void CreateCargoOpenWorkbenchSlotInventory(int id, CargoOpenWorkbenchSlotPrivateData data)
		{
		}

		public void CreatePlot(int id, PlotData data)
		{
		}

		public void CreateGrenade(int id, GrenadeData data)
		{
		}

		public void CreateCargoExchanger(int id, CargoExchangerData data)
		{
		}

		public void CreateSettlementCash(int id, SettlementCashPublicData data)
		{
		}

		public void CreatePlotCarTrunk(int id, PlotCarTrunkEntityData data)
		{
		}

		public void CreatePlotHelicopterTrunk(int id, PlotHelicopterTrunkEntityData data)
		{
		}

		private void CreatePlotVehicleTrunk(int id, PlotVehicleTrunkEntityData data)
		{
		}

		public void CreateFurnitureLoot(int id, FurnitureLootData data)
		{
		}

		public void CreateFurnitureLootInventory(int id, FurnitureLootEntityInventoryData data)
		{
		}

		public void CreateBuilderLootInventory(int id, BuilderLootEntityInventoryData data)
		{
		}

		public void CreateLocationEventCargo(int id, LocationEventCargoData data)
		{
		}

		public void CreateCashLootNode(int id, CashLootNodeData data)
		{
		}

		public void CreateDefenseBlockPrivate(int id, DefenseBlockPrivateData data)
		{
		}

		public void CreateLocationDefenseBlock(int id, DefenseBlockPublicData data)
		{
		}

		public void CreateHoldingCell(int id, HoldingCellData data)
		{
		}

		public void CreateBuyer(int id, BuyerData data)
		{
		}

		public void CreateBuyerInventory(int id, BuyerEntityInventoryData data)
		{
		}

		public void CreateCopRewardBox(int id, CopRewardBoxInventoryData copRewardBoxInventoryData)
		{
		}

		public void CreateCryptoWorkbench(int id, CryptoWorkbenchDatabaseData cryptoWorkbenchDatabaseData)
		{
		}

		public void CreateRoulette(int id, RouletteData data, IDataTickModel dataTickModel)
		{
		}

		public void CreatePlotLoot(int id, PlotLootData data)
		{
		}

		public void CreatePointOfInterest(int id, PointOfInterestData data)
		{
		}

		public void CreateLocationLootNode(int id, LootNodeData data)
		{
		}

		public void CreateLocationStaticLootObject(int id, IPrimitiveData<bool> data)
		{
		}

		public void CreateLocationRandomLootObject(int id, RandomLootObjectData data)
		{
		}

		public void CreatePersonalRepository(int id, PersonalRepositoryData data)
		{
		}

		public void CreatePoliceBadgeRepository(int id, PoliceBadgeRepositoryData data)
		{
		}

		private void RemovePhysicsCharacter(PhysicsBodyId bodyId)
		{
		}

		public bool TryGetValue(int id, out IEntityModel entity)
		{
			entity = null;
			return false;
		}

		public bool TryGetPlotCarModel(int id, out IPlotCarModel model)
		{
			model = null;
			return false;
		}

		public void Remove(int id)
		{
		}

		public IEnumerator<IEntityModel> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
