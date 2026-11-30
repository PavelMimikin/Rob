using Core.Updater;
using Game.Global;
using Game.Global.ContextActions;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using UI;

namespace Game.Realm.Map.InfoPanel.Module
{
	public class InfoPanelSettlementNameReportUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private readonly GeneralContextActionRules _contextActionRules;

		private readonly CompositeButtonView _button;

		private bool _isVisible;

		private bool _isInteractable;

		public InfoPanelSettlementNameReportUpdater(GlobalModel globalModel, RealmModel realmModel, GeneralContextActionRules contextActionRules, CompositeButtonView button)
		{
		}

		public void Update()
		{
		}

		private void SetInteractable(bool isInteractable)
		{
		}
	}
}
