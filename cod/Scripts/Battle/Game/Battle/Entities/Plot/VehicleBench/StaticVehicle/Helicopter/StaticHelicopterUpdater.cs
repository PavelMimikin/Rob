using System;
using System.Collections.Generic;
using AK.Wwise;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.CollectionTableDescriptionModel;
using Models.Models.Plot;
using Models.Models.PlotHelicopter;
using Models.References.Collection;
using Models.References.Helicopter;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Entities.Plot.VehicleBench.StaticVehicle.Helicopter
{
	public class StaticHelicopterUpdater : IUpdater
	{
		private readonly PlotHelicopterModel _plotHelicopterModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly InputActions _inputActions;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly PlotModel _plotModel;

		private readonly ICollectionTableDescriptionModel _collectionTableDescriptionModel;

		private readonly ScopesLoadingModel _vehiclesLoadingModel;

		private IUpdater _updater;

		private CollectionTableDescription _collectionTableDescription;

		private IRegisterDisposable _registerDisposable;

		private bool _isActive;

		private HelicopterDescription _vehicleDescription;

		private bool _isPlaySound;

		private bool _needPlaySound;

		private bool _needCreateMarker;

		private IDisposable _switchHelicopterLayer;

		public StaticHelicopterUpdater(PlotHelicopterModel plotHelicopterModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRoomConnection roomConnectionsBattle, PlotModel plotModel, IRegisterDisposable plotEntityRegisterDisposable)
		{
		}

		public void Update()
		{
		}

		private void InitializeStaticHelicopterUpdater()
		{
		}

		private static void PlaySound(GameObject vehicleSoundEmitter, Event spawnEvent, IRegisterDisposable registerDisposable)
		{
		}

		private void UnregisterVehicleColliders(HashSet<Collider> viewVehicleColliders)
		{
		}

		private void RegisterVehicleColliders(VehicleEntityView editorVehicleEntity)
		{
		}
	}
}
