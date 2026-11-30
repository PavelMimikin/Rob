using Core.Updater;
using Game.Battle.Ui.ResourceNotification;
using Models.Models.Coins;

namespace Game.Battle.UiUpdater
{
	public class CopSalaryBattleNotificationUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ResourceNotificationModel _resourceNotificationModel;

		private CoinsModel _coinsModel;

		private int _wasValue;

		public CopSalaryBattleNotificationUpdater(IBattleEntitiesModel battleEntitiesModel, ResourceNotificationModel resourceNotificationModel)
		{
		}

		public void Update()
		{
		}
	}
}
