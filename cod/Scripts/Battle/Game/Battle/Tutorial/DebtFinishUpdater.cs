using Core.Updater;
using Game.Global.Tutorial;
using Game.Shared.Models;

namespace Game.Battle.Tutorial
{
	public class DebtFinishUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly GlobalNotificationModel _notificationModel;

		private readonly LocalizationKeys _battleLocalizationKeys;

		private bool _isDebtActive;

		public DebtFinishUpdater(TutorialModel tutorialModel, BattleModel battleModel, GlobalNotificationModel notificationModel, LocalizationKeys battleLocalizationKeys)
		{
		}

		public void Update()
		{
		}

		private bool IsDebtActive()
		{
			return false;
		}
	}
}
