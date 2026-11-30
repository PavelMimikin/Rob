using Core.Updater;
using Game.Global.Notification;

namespace Game.Global.Reputation
{
	public class ReputationNotificationViewUpdater : IUpdater
	{
		private readonly ReputationViewModel _reputationViewModel;

		private readonly PersonalNotificationView _view;

		private string _shownText;

		public ReputationNotificationViewUpdater(ReputationViewModel reputationViewModel, PersonalNotificationView view)
		{
		}

		public void Update()
		{
		}
	}
}
