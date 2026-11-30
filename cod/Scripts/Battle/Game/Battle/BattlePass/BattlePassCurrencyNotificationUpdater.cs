using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Ui.ResourceNotification;
using Game.Global.BattlePass;

namespace Game.Battle.BattlePass
{
	public class BattlePassCurrencyNotificationUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ResourceNotificationModel _resourceNotificationModel;

		private readonly INow _now;

		private readonly BattlePassViewDescriptions _battlePassViewDescriptions;

		private bool _wasInit;

		private int _lastCurrency;

		public BattlePassCurrencyNotificationUpdater(IBattleEntitiesModel battleEntitiesModel, ResourceNotificationModel resourceNotificationModel, INow now, BattlePassViewDescriptions battlePassViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void Enqueue(int earned)
		{
		}
	}
}
