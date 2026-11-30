using System;
using System.Collections.Generic;
using CinemachineTPSO;
using ClientCore.DataModels;
using ClientCore.DataTickModel;
using ClientCore.Prediction;
using ClientCore.Time;
using ClientCore.UpdatedEntitiesModel;
using ClientCore.Utils;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter;
using Game.Battle.Entities.Building;
using Game.Battle.Entities.Building.Models;
using Game.Battle.Entities.BuildingLoot;
using Game.Battle.Entities.BuyerEntity;
using Game.Battle.Entities.Car;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Entities.HoldingCell.Models;
using Game.Battle.Entities.KinematicObjectsController.Models;
using Game.Battle.Entities.LocationDefenseBlock;
using Game.Battle.Entities.MetalDetector.Models;
using Game.Battle.Entities.PlotBuildingDefenseBlockPrivate;
using Game.Battle.Entities.TaxPoint;
using Game.Battle.EntityModel;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.BreakableColliderSet;
using Game.Battle.EntityModel.Car;
using Game.Battle.EntityModel.CarTrunk.Models;
using Game.Battle.EntityModel.Cargo.Model;
using Game.Battle.EntityModel.CargoExchanger;
using Game.Battle.EntityModel.CargoOpenWorkbenchSlot.Models;
using Game.Battle.EntityModel.Container;
using Game.Battle.EntityModel.Door;
using Game.Battle.EntityModel.FurnitureLoot;
using Game.Battle.EntityModel.Helicopter.Models;
using Game.Battle.EntityModel.Helicopter.Views;
using Game.Battle.EntityModel.LocationEventCargo;
using Game.Battle.EntityModel.Loot;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Plot;
using Game.Battle.EntityModel.PlotContainer;
using Game.Battle.EntityModel.PlotLoot.Models;
using Game.Battle.EntityModel.PlotVehicleTrunk.Models;
using Game.Battle.EntityModel.PointOfInterest.Models;
using Game.Battle.EntityModel.Roulette;
using Game.Battle.EntityModel.StorageBox.Models;
using Game.Battle.EntityModel.VehicleLoot;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Battle.Target;
using Game.Battle.Ui;
using Game.Battle.Ui.Aim.Sights;
using Game.Common;
using Game.Global;
using Game.Global.UI;
using Game.Locations;
using Game.Targets;
using Models.Models.CrouchStandUp;
using Models.Models.HitBoxes;
using Models.Models.InteractRaycast;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;
using Models.Models.SphereCast;
using Network.Connection;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Battle
{
	public class BattleEntitiesUpdater : IUpdater
	{
		private readonly IDictionary<int, IDisposable> _entitiesDisposables;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IUpdatedEntitiesModel _updatedEntitiesModel;

		private readonly int _playerEntityId;

		private readonly Dictionary<int, IUpdater> _entitiesModelsUpdaters;

		private readonly Dictionary<int, IUpdater> _entitiesViewsUpdaters;

		private readonly Dictionary<int, IStoppedUpdater> _entitiesViewsStoppedUpdaters;

		private readonly IDataModels _dataModels;

		private readonly IDataTickModel _dataTickModel;

		private readonly UpdaterPool _updaterPool;

		private readonly TimeModel _time;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly GameObject _mainEventObject;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly RaycastModel _raycastModel;

		private readonly SphereCastModel _sphereCastModel;

		private readonly IBattleUiView _battleUi;

		private readonly InputActions _inputActions;

		private readonly ITopBattleUIView _topBattleUIView;

		private readonly AimPointerView _aimPointerView;

		private readonly DepthOfField _depthOfField;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly AimSightsUiView _aimSightsUiView;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly MixingCameraBlendUpdater _mixingCameraBlendUpdater;

		private readonly ParticleCollection _particleCollection;

		private readonly Dictionary<int, BattleCharacterEntityView> _characterEntityViews;

		private readonly Dictionary<int, CarEntityView> _carEntityViews;

		private readonly Dictionary<int, HelicopterEntityView> _helicopterEntityViews;

		private readonly Dictionary<int, VehicleEntityView> _vehicleCollidersViews;

		private readonly LocationDescriptionEntitiesUpdaters _locationDescriptionEntitiesUpdaters;

		private readonly Dictionary<int, IClientUpdater> _plotColliderUpdaters;

		private readonly PredictionSimulationModel _predictionSimulationModel;

		private readonly VehicleOwnersModel _vehicleOwnersModel;

		private readonly UnityCastTargetSubsystemChecker _checker;

		private readonly Vignette _vignette;

		private readonly UiContainersView _uiContainersView;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly CharacterAnimatorControllersPools _animatorControllersPools;

		public BattleEntitiesUpdater(int playerEntityId, Dictionary<int, IUpdater> entitiesModelsUpdaters, Dictionary<int, IUpdater> entitiesViewsUpdaters, Dictionary<int, IStoppedUpdater> entitiesViewsStoppedUpdaters, IBattleEntitiesModel battleEntitiesModel, IUpdatedEntitiesModel updatedEntitiesModel, IDataModels dataModels, IDataTickModel dataTickModel, UpdaterPool updaterPool, TimeModel time, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, BattleModel battleModel, GlobalModel globalModel, GameObject mainEventObject, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, SphereCastModel sphereCastModel, IBattleUiView battleUi, InputActions inputActions, ITopBattleUIView topBattleUIView, AimPointerView aimPointerView, DepthOfField depthOfField, ITargetSubsystem targetSubsystem, IRoomConnection roomConnectionsBattle, LocationScreenViewModel locationScreenViewModel, CrouchStandUpModel crouchStandUpModel, AimSightsUiView aimSightsUiView, Dictionary<int, VehicleEntityView> vehicleCollidersViews, Dictionary<int, BattleCharacterEntityView> characterEntityViews, LocationDescriptionEntitiesUpdaters locationDescriptionEntitiesUpdaters, Dictionary<int, IClientUpdater> plotColliderUpdaters, PredictionSimulationModel predictionSimulationModel, UnityCastTargetSubsystemChecker checker, Vignette vignette, UiContainersView uiContainersView, InteractRaycastModel interactRaycastModel, IRegisterDisposable battleRegisterDisposable)
		{
		}

		public void Update()
		{
		}

		private void TryCreatePlayerUpdaters()
		{
		}

		private void RemoveUpdaters(int id)
		{
		}

		private void CreateUpdaters(int id)
		{
		}

		private void CreatePlayer(PlayerEntityModel playerEntityModel)
		{
		}

		private void CreateBattleCharacter(BattleCharacterEntityModel battleCharacterEntityModel)
		{
		}

		private void CreateContainer(ContainerEntityModel entityModel)
		{
		}

		private void CreateContainerInventory(ContainerInventoryEntityModel entityModel)
		{
		}

		private void CreateBuyerInventory(BuyerInventoryEntityModel entityModel)
		{
		}

		private void CreateLoot(LootEntityModel entityModel)
		{
		}

		private void CreateLootInventory(LootInventoryEntityModel entityModel)
		{
		}

		private void CreateDoor(LocationDoorEntityModel entityModel)
		{
		}

		private void CreateKinematicObjectsController(KinematicObjectsControllerEntityModel entityModel)
		{
		}

		private void CreateCar(CarEntityModel entityModel)
		{
		}

		private void CreateHelicopter(HelicopterEntityModel entityModel)
		{
		}

		private void CreateBreakableColliderSet(BreakableColliderSetEntityModel entityModel)
		{
		}

		private void CreateBuilding(BuildingEntityModel entityModel)
		{
		}

		private void CreateMetalDetector(MetalDetectorEntityModel entityModel)
		{
		}

		private void CreateCarTrunk(VehicleTrunkEntityModel entityModel)
		{
		}

		private void CreateCargo(CargoEntityModel entityModel)
		{
		}

		private void CreateVehicleLoot(VehicleLootEntityModel entityModel)
		{
		}

		private void CreateVehicleLootInventory(VehicleLootInventoryEntityModel entityModel)
		{
		}

		private void CreateStorageInventory(StorageBoxInventoryEntityModel entityModel)
		{
		}

		private void CreatePlotContainerInventory(PlotContainerInventoryEntityModel entityModel)
		{
		}

		private void CreatePlot(PlotEntityModel entityModel)
		{
		}

		private void CreateCargoOpenWorkbenchSlotInventory(CargoOpenWorkbenchSlotInventoryEntityModel entityModel)
		{
		}

		private void CreateGrenade(GrenadeEntityModel entityModel)
		{
		}

		private void CreateCargoExchanger(CargoExchangerEntityModel exchangerEntityModel)
		{
		}

		private void CreateSettlementCash(SettlementCashEntityModel model)
		{
		}

		private void CreatePlotVehicleTrunk(PlotVehicleTrunkEntityModel entityModel)
		{
		}

		private void CreateFurnitureLoot(FurnitureLootEntityModel entityModel)
		{
		}

		private void CreateFurnitureLootInventory(FurnitureLootInventoryEntityModel entityModel)
		{
		}

		private void CreateBuildingLootInventory(BuilderLootInventoryEntityModel entityModel)
		{
		}

		private void CreateLocationEventCargo(LocationEventCargoSpawnPointEntityModel entityModel)
		{
		}

		private void CreateBuyerCashLootNode(BuyerCashLootNodeEntityModel entityModel)
		{
		}

		private void CreatePlotBuildingDefenseBlock(PlotBuildingDefenseBlockPrivateEntityModel entityModel)
		{
		}

		private void CreateLocationDefenseBlock(LocationDefenseBlockEntityModel entityModel)
		{
		}

		private void CreateHoldingCell(HoldingCellEntityModel entityModel)
		{
		}

		private void CreateBuyer(BuyerPrivateEntityModel entityModel)
		{
		}

		private void CreateRoulette(RouletteEntityModel entityModel)
		{
		}

		private void CreatePlotLoot(PlotLootEntityModel entityModel)
		{
		}

		private void CreatePointOfInterest(PointOfInterestEntityModel entityModel)
		{
		}

		private void CreateLocationLootNode(LootNodeEntityModel entityModel)
		{
		}

		private void CreateLocationStaticLootObject(StaticLootEntityModel entityModel)
		{
		}

		private void CreateLocationRandomLootObject(RandomLootEntityModel entityModel)
		{
		}

		private void Dispose()
		{
		}
	}
}
