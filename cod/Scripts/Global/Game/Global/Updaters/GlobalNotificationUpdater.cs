using Core.Updater;
using Game.Shared.Models;
using UI;
using UnityEngine;

namespace Game.Global.Updaters
{
	public class GlobalNotificationUpdater : IUpdater
	{
		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly LoadingModel _loadingModel;

		private readonly GameObject _notificationsContainer;

		private readonly INotificationView[] _notificationViews;

		private bool _isActiveCnt;

		private bool _finalCountdownHandled;

		public GlobalNotificationUpdater(GlobalNotificationModel globalNotificationModel, LoadingModel loadingModel, GameObject notificationsContainer, INotificationView[] notificationViews)
		{
		}

		public void Update()
		{
		}
	}
}
