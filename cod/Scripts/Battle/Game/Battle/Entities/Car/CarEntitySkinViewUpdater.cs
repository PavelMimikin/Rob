using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.Car;
using Game.Battle.EntityModel.Car;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;

namespace Game.Battle.Entities.Car
{
	public class CarEntitySkinViewUpdater : IUpdater
	{
		private readonly CarEntityModel _entityModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly Dictionary<int, CarEntityView> _carEntityViews;

		private readonly Dictionary<int, VehicleEntityView> _vehicleCollidersViews;

		private readonly CarViewDescription _carViewDescription;

		private readonly IRegisterDisposable _registerDisposable;

		private readonly ScopesLoadingModel _vehiclesLoadingModel;

		private IUpdater _viewUpdater;

		public CarEntitySkinViewUpdater(CarEntityModel entityModel, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, Dictionary<int, CarEntityView> carEntityViews, Dictionary<int, VehicleEntityView> vehicleCollidersViews, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void CreateCar()
		{
		}
	}
}
