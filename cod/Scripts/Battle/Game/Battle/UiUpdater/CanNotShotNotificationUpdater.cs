using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Inputs;
using Game.Shared.Models;

namespace Game.Battle.UiUpdater
{
	public class CanNotShotNotificationUpdater : IUpdater
	{
		private readonly ShotInputLockModel _shotInputLockModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly NotificationKeys _notificationKeys;

		private bool _isShotInputTriggered;

		private bool _tryAction;

		public CanNotShotNotificationUpdater(ShotInputLockModel shotInputLockModel, IBattleEntitiesModel battleEntitiesModel, PersonalNotificationModel personalNotificationModel, NotificationKeys notificationKeys)
		{
		}

		public void Update()
		{
		}
	}
}
