using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Common;
using Game.Global;
using Game.Global.Chat;
using Models.Models.LocationSafeDoor;

namespace Game.Battle.Entities.SafeDoor
{
	public class SafeDoorNotificationUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly SafeDoorViewDescription _safeDoorViewDescription;

		private readonly LocationSafeDoorModel _locationSafeDoorModel;

		private readonly NotificationKeys _notificationKeys;

		private readonly ChatLocalization _chatLocalization;

		private readonly GlobalScreenContent _globalScreenContent;

		private bool _isUnlockInProcess;

		private bool _isUnlocked;

		public SafeDoorNotificationUpdater(GlobalModel globalModel, BattleModel battleModel, SafeDoorViewDescription safeDoorViewDescription, NotificationKeys notificationKeys, ChatLocalization chatLocalization)
		{
		}

		public void Update()
		{
		}

		private void UnlockInProcessUpdate()
		{
		}

		private void UnlockedUpdate()
		{
		}
	}
}
