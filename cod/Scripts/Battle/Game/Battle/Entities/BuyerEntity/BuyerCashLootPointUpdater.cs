using Core;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Global;
using Game.Locations;
using Game.Targets;

namespace Game.Battle.Entities.BuyerEntity
{
	public class BuyerCashLootPointUpdater : IUpdater
	{
		private readonly CashLootNodeView _view;

		private readonly BuyerCashLootNodeEntityModel _cashLootNodeEntityModel;

		private readonly BattleModel _battleModel;

		private readonly IUpdater _updater;

		private readonly ITargetSubsystem _targetSubsystem;

		private readonly BuyerCashLootPointTargetProvider _targetProvider;

		private readonly BuyerCashLootPointTargetActions _actions;

		private readonly ITargetObject _targetObject;

		private int _currentCashAmount;

		private bool _isTargetBindingAdded;

		public BuyerCashLootPointUpdater(BuyerCashLootNodeEntityModel cashLootNodeEntityModel, GlobalModel globalModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void AddTargetBinding()
		{
		}

		private void RemoveTargetBinding()
		{
		}
	}
}
