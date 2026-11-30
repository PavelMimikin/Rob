using Core.Updater;
using Game.Global;
using Game.Global.Cinematic;
using Game.Global.PopupNotificationDialog;
using Game.Shared.Models;
using UI;

namespace Game.Battle.UiUpdater
{
	public class BattleNotificationViewUpdater : IUpdater
	{
		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly GlobalNotificationView _notificationView;

		private readonly LocationEventNotificationView _locationEventNotificationView;

		private readonly GlobalNotificationDescription _globalNotificationDescription;

		private readonly BattleUISoundModel _uiSoundModel;

		private readonly IntroCinematicModel _introCinematicModel;

		public BattleNotificationViewUpdater(GlobalNotificationModel globalNotificationModel, IntroCinematicModel introCinematicModel, BattleUISoundModel uiSoundModel, GlobalNotificationView notificationView, LocationEventNotificationView locationEventNotificationView, GlobalNotificationDescription globalNotificationDescription)
		{
		}

		public void Update()
		{
		}
	}
}
