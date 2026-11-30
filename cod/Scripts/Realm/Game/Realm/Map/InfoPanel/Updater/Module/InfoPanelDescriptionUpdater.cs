using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Sectors;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Realm.Sectors;
using Game.Realm.SettlementBuilding;
using Models.Models.Realm;
using Models.Models.RegionUserSettlement;

namespace Game.Realm.Map.InfoPanel.Updater.Module
{
	public class InfoPanelDescriptionUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmInfoDescriptionView _view;

		private readonly RealmInfoDescriptionView _attentionView;

		private readonly LocationNameViewDescriptions _locationNameViewDescriptions;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly SettlementBuildingViewDescriptions _buildingViewDescriptions;

		private readonly TierViewDescriptions _tierViewDescriptions;

		private readonly RealmVersion _realmVersion;

		private readonly RegionUserSettlementModel _regionUserSettlementModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		public InfoPanelDescriptionUpdater(GlobalModel globalModel, RealmModel realmModel, RealmInfoDescriptionView view, RealmInfoDescriptionView attentionView, GlobalScreenContent globalScreenContent, SettlementBuildingViewDescriptions buildingViewDescriptions)
		{
		}

		public void Update()
		{
		}
	}
}
