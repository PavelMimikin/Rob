using System;
using Core;
using Core.Updater;
using Game.Battle;
using Game.Battle.Map;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.CollectionTableDescriptionModel;
using Models.Models.Plot;
using Models.Models.PlotVehicleModel;
using Models.References.Collection;
using Models.References.Vehicle;
using Network.Connection;
using UnityEngine.Localization;

public class GarageVehicleParkingUpdater<TPlotVehicleSlotDescription, TVehicleDescription> : IUpdater
{
	private readonly IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> _plotVehicleModel;

	private readonly GlobalModel _globalModel;

	private readonly BattleModel _battleModel;

	private readonly GlobalScreenContent _globalScreenContent;

	private readonly BattleScreenContent _battleScreenContent;

	private readonly ITargetSubsystem _targetSubsystem;

	private readonly LocationScreenViewModel _locationScreenViewModel;

	private readonly IRoomConnection _roomConnectionsBattle;

	private readonly InputActions _inputActions;

	private readonly Func<LocalizedString> _getVehicleName;

	private readonly MapMarkerType _markerType;

	private readonly PlotModel _plotModel;

	private readonly VehicleTypeDescription _vehicleTypeDescription;

	private readonly ICollectionTableDescriptionModel _collectionTableDescriptionModel;

	private CollectionTableDescription _collectionTableDescription;

	private IRegisterDisposable _registerDisposable;

	private bool _isActive;

	private bool _isVehicleSpawned;

	private bool _isShowParking;

	private bool _isShowVehicle;

	private readonly float _visibleDistanceSqr;

	public GarageVehicleParkingUpdater(IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> plotVehicleModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IRoomConnection roomConnectionsBattle, InputActions inputActions, Func<LocalizedString> getVehicleName, MapMarkerType markerType, PlotModel plotModel, IRegisterDisposable plotEntityRegisterDisposable, VehicleTypeDescription vehicleTypeDescription)
	{
	}

	public void Update()
	{
	}

	private bool IsShowParking()
	{
		return false;
	}

	private void InitializeParking()
	{
	}
}
