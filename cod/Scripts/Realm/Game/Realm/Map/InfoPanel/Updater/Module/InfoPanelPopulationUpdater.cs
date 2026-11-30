using Core.Updater;
using Game.Global;
using Game.Global.Models;
using Game.Global.Settings;
using Game.Global.StreamerMode;

namespace Game.Realm.Map.InfoPanel.Updater.Module
{
	public class InfoPanelPopulationUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmInfoPopulationView _view;

		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly RegionUserModel _regionUserModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		public InfoPanelPopulationUpdater(GlobalModel globalModel, RealmModel realmModel, RealmInfoPopulationView view)
		{
		}

		public void Update()
		{
		}
	}
}
