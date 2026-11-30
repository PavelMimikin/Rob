using Core.Updater;
using Game.Global.UI;
using Game.Shared.Models;

namespace Game.Global.Notification
{
	public class PersonalNotificationUpdater : IUpdater
	{
		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly PersonalNotificationView _personalNotificationView;

		private readonly PersonalNotificationView _personalCodexNotificationView;

		private readonly PersonalNotificationView _personalShopPackNotificationView;

		private readonly PercentBuffNotificationView _percentBuffNotificationView;

		private readonly UiContainersView _uiContainersView;

		private PersonalNotificationActionIds _currentActionId;

		private bool _isActive;

		public PersonalNotificationUpdater(PersonalNotificationModel personalNotificationModel, PersonalNotificationView personalNotificationView, PersonalNotificationView personalCodexNotificationView, PersonalNotificationView personalShopPackNotificationView, UiContainersView uiContainersView, PercentBuffNotificationView percentBuffNotificationView)
		{
		}

		public void Update()
		{
		}
	}
}
