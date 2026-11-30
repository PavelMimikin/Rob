using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using UI;

namespace Game.Realm.Map.ServerName
{
	public class RealmInfoViewUpdater : IUpdater
	{
		private readonly RealmInfoView _view;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private readonly Text _hiddenInfoLabel;

		private readonly string _realmId;

		private readonly string _realmName;

		private bool _isStreamerMode;

		public RealmInfoViewUpdater(GlobalModel globalModel, RealmInfoView view, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void SetRealmInfo()
		{
		}
	}
}
