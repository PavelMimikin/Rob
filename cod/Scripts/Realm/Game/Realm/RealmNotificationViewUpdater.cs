using Core.Updater;
using Game.Shared.Models;

namespace Game.Realm
{
	public class RealmNotificationViewUpdater : IUpdater
	{
		private readonly GlobalUISoundModel _soundModel;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly TopRealmUiView _topRealmUiView;

		public RealmNotificationViewUpdater(GlobalUISoundModel soundModel, GlobalNotificationModel globalNotificationModel, TopRealmUiView topRealmUiView)
		{
		}

		public void Update()
		{
		}
	}
}
