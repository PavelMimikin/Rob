using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Sectors;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Realm.SettlementBuilding;
using UI;
using UnityEngine.Localization;

namespace Game.Realm.Map.InfoPanel.Module
{
	public class InfoPanelTitleUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly RealmInfoTitleView _view;

		private readonly LocationNameViewDescriptions _locationNameViewDescriptions;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly SettlementBuildingViewDescriptions _buildingViewDescriptions;

		private readonly Text<LocalizedString> _sectorCenterHeader;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private readonly Text _hiddenInfoLabel;

		private readonly string _hiddenInfo;

		public InfoPanelTitleUpdater(GlobalModel globalModel, RealmModel realmModel, RealmInfoTitleView view, GlobalScreenContent globalScreenContent, RealmScreenContent realmScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
