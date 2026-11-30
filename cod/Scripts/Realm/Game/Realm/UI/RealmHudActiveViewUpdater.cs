using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.Clan.Model;
using Game.Shared.Models;

namespace Game.Realm.UI
{
	public class RealmHudActiveViewUpdater : IUpdater
	{
		private readonly RealmHudActiveView _view;

		private readonly TopRealmHudActiveView _topView;

		private readonly ClanModel _clanModel;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly INow _now;

		private readonly ScreenOpenChecker _screensToHideHudChecker;

		private readonly ScreenOpenChecker _screensToHideNotificationChecker;

		public RealmHudActiveViewUpdater(GlobalModel globalModel, RealmHudActiveView view, TopRealmHudActiveView topView)
		{
		}

		public void Update()
		{
		}
	}
}
