using Core.Updater;
using Game.Global;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Realm.Map.InfoPanel.View.Module;
using Game.Realm.Sectors;
using Game.Realm.SettlementBuilding;
using Models.Models.Realm;

namespace Game.Realm.Map.InfoPanel.Updater.Module
{
	public class InfoPanelBuildingBonusUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmInfoBonusView[] _views;

		private readonly SettlementBuildingViewDescriptions _buildingViewDescriptions;

		private readonly TierViewDescriptions _tierViewDescriptions;

		private readonly RealmLocalizationKeys _localizationKeys;

		private readonly RealmVersion _realmVersion;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		public InfoPanelBuildingBonusUpdater(GlobalModel globalModel, RealmModel realmModel, RealmInfoBonusView[] views, SettlementBuildingViewDescriptions buildingViewDescriptions, TierViewDescriptions tierViewDescriptions, RealmLocalizationKeys localizationKeys)
		{
		}

		public void Update()
		{
		}
	}
}
