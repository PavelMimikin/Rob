using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Global.Notification;
using Game.Global.UI;
using Network.Connections;

namespace Game.Realm.PopupDialogNotification
{
	public class RealmNotificationsUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public RealmNotificationsUpdater(GlobalModel globalModel, INow now, IRoomConnections roomConnections, IRegisterDisposable registerDisposable, TopRealmUiView topUiView, GlobalScreenContent globalScreenContent, PersonalNotificationView personalNotificationView, PersonalNotificationView personalCodexNotificationView, PersonalNotificationView personalShopPackNotificationView, UiContainersView uiContainersView, PercentBuffNotificationView percentBuffNotificationView)
		{
		}

		public void Update()
		{
		}
	}
}
