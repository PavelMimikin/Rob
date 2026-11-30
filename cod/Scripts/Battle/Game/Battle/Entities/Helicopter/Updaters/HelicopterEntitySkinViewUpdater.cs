using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.EntityModel.Helicopter.Models;
using Game.Battle.EntityModel.Helicopter.Views;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Global;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Locations;
using Game.Targets;
using Models.Models.Raycast;

namespace Game.Battle.Entities.Helicopter.Updaters
{
	public class HelicopterEntitySkinViewUpdater : IUpdater
	{
		private readonly HelicopterEntityModel _entityModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleScreenContent _screenContent;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly RaycastModel _raycastModel;

		private readonly Dictionary<int, HelicopterEntityView> _helicopterEntityViews;

		private readonly Dictionary<int, VehicleEntityView> _vehicleCollidersViews;

		private readonly HelicopterViewDescription _helicopterViewDescription;

		private readonly HelicopterSkinViewDescription _helicopterSkinViewDescription;

		private readonly IRegisterDisposable _registerDisposable;

		private readonly ScopesLoadingModel _vehiclesLoadingModel;

		private IUpdater _viewUpdater;

		public HelicopterEntitySkinViewUpdater(HelicopterEntityModel entityModel, GlobalModel globalModel, BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, RaycastModel raycastModel, BattleScreenContent screenContent, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, Dictionary<int, HelicopterEntityView> helicopterEntityViews, Dictionary<int, VehicleEntityView> vehicleCollidersViews, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void CreateHelicopter()
		{
		}
	}
}
