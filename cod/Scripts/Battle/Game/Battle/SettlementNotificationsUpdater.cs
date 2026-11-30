using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Global;
using Models.Models.Settlement;

namespace Game.Battle
{
	public class SettlementNotificationsUpdater : IUpdater
	{
		private readonly SettlementModel _settlementModel;

		private readonly GlobalModel _globalModel;

		private readonly NotificationKeys _notificationKeys;

		private bool? _hasOwner;

		public SettlementNotificationsUpdater(SettlementModel settlementModel, GlobalModel globalModel, NotificationKeys notificationKeys)
		{
		}

		public void Update()
		{
		}
	}
}
