using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Tutorial;
using Game.Targets;

namespace Game.Battle.Entities.BuyerEntity
{
	public class BuyerCashLootPointTargetProvider : TargetProvider
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BuyerCashLootNodeEntityModel _cashLootNodeEntityModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BuyerCashLootPointTargetActions _actions;

		private readonly NotificationKeys _notificationKeys;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		public BuyerCashLootPointTargetProvider(GlobalModel globalModel, BuyerCashLootNodeEntityModel cashLootNodeEntityModel, BuyerCashLootPointTargetActions actions, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private bool CanTakeMoney(PlayerEntityModel player)
		{
			return false;
		}
	}
}
