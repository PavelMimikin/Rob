using System;
using System.Collections.Generic;
using AK.Wwise;
using Core;
using Core.Updater;
using Game.Battle.Car;
using Game.Battle.Entities.Car;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Common;
using Game.Global;
using Game.Targets;
using Models.Models.CollectionTableDescriptionModel;
using Models.Models.Plot;
using Models.Models.PlotCarModel;
using Models.References.Car;
using Models.References.Collection;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class StaticCarUpdater : IUpdater
	{
		private readonly IPlotCarModel _plotCarModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly InputActions _inputActions;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly PlotModel _plotModel;

		private readonly ICollectionTableDescriptionModel _collectionTableDescriptionModel;

		private readonly ScopesLoadingModel _vehiclesLoadingModel;

		private CollectionTableDescription _collectionTableDescription;

		private IRegisterDisposable _registerDisposable;

		private bool _isActive;

		private CarDescription _vehicleDescription;

		private IUpdater _updater;

		private bool _isPlaySound;

		private bool _needPlaySound;

		private bool _needCreateMarker;

		private IDisposable _switchCarLayer;

		public StaticCarUpdater(IPlotCarModel plotCarModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, ITargetSubsystem targetSubsystem, IRoomConnection roomConnectionsBattle, PlotModel plotModel, IRegisterDisposable plotEntityRegisterDisposable)
		{
		}

		public void Update()
		{
		}

		private void InitializeStaticCarUpdater()
		{
		}

		private void UnregisterVehicleColliders(HashSet<Collider> viewVehicleColliders)
		{
		}

		private void RegisterVehicleColliders(VehicleEntityView editorVehicleEntity)
		{
		}

		private void SetWheelsPositions(IPlotCarModel plotCarModel, CarEntityView view, CarViewDescription viewDescription)
		{
		}

		private bool IsActive()
		{
			return false;
		}

		private static void PlaySound(GameObject vehicleSoundEmitter, Event spawnEvent, IRegisterDisposable registerDisposable)
		{
		}
	}
}
