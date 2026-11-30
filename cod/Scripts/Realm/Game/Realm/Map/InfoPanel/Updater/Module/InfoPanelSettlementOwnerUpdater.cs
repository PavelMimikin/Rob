using Core.Updater;
using Game.Global;
using Game.Global.Models;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Shared;
using UI;

namespace Game.Realm.Map.InfoPanel.Updater.Module
{
	public class InfoPanelSettlementOwnerUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly GlobalModel _globalModel;

		private readonly RealmInfoSettlementOwnerView _ownerView;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly RegionUserModel _regionUserModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private readonly string _hiddenInfo;

		public InfoPanelSettlementOwnerUpdater(GlobalModel globalModel, RealmModel realmModel, RealmInfoSettlementOwnerView ownerView, NetworkStatusModel networkStatusModel, Text hiddenInfoLabel)
		{
		}

		public void Update()
		{
		}
	}
}
