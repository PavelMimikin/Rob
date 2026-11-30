using Core.Updater;
using Game.Battle.Car;
using Game.Battle.EntityModel.Helicopter;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Game.Shared.Models;

namespace Game.Battle
{
	public class BattleLoadingUpdater : IUpdater
	{
		private readonly LoadingModel _loadingModel;

		private readonly StartGameModel _startGameModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IUpdater _roleTipLoadedContentUpdater;

		private readonly CarViewDescriptions _carViewDescriptions;

		private readonly HelicopterViewDescriptions _helicopterViewDescriptions;

		private bool _initialized;

		private bool _wasLoadedRoleTips;

		public BattleLoadingUpdater(GlobalModel globalModel, StartGameModel startGameModel, ScopesLoadingModel scopesLoadingModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent content)
		{
		}

		public void Update()
		{
		}

		private bool IsScopesLoading()
		{
			return false;
		}

		private bool IsPlayerCustomizationLoaded(PlayerEntityModel player)
		{
			return false;
		}

		private bool CheckVehicleIsLoadedIfPlayerIsInTheVehicle(PlayerEntityModel player)
		{
			return false;
		}
	}
}
