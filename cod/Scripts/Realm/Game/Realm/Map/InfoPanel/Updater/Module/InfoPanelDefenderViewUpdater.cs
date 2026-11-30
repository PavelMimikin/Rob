using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Clan;
using Game.Global.Clan.Model;
using Game.Global.RealmInfo;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Realm.Map.InfoPanel.View.Module;
using Models.References.Realm;

namespace Game.Realm.Map.InfoPanel.Updater.Module
{
	public class InfoPanelDefenderViewUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly ClanModel _clanModel;

		private readonly RealmInfoProtectView _view;

		private readonly ClanLocalization _clanLocalization;

		private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private readonly string _hiddenInfo;

		private SectorDescription _lastSectorDescription;

		private ClanBattleBetModel _betModel;

		public InfoPanelDefenderViewUpdater(GlobalModel globalModel, RealmModel realmModel, ClanModel clanModel, RealmInfoProtectView view, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void UpdateClan(ClanConquestSectorModel clanConquestSectorModel)
		{
		}

		private void HideClan()
		{
		}
	}
}
