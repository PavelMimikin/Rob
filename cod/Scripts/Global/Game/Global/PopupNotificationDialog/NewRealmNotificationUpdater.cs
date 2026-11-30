using Core.Updater;
using Game.Shared.Models;

namespace Game.Global.PopupNotificationDialog
{
	public class NewRealmNotificationUpdater : IUpdater
	{
		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private bool _wasInit;

		private int _lastCreatedRealmId;

		public NewRealmNotificationUpdater(GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
