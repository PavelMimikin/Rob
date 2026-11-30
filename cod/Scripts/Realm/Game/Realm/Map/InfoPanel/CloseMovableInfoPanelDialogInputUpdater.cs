using Core.Updater;
using Game.Global.Settings;
using Game.Realm.Map.InfoPanel.Model;

namespace Game.Realm.Map.InfoPanel
{
	public class CloseMovableInfoPanelDialogInputUpdater : IUpdater
	{
		private readonly InputActions _inputActions;

		private readonly InBattleSettingsModel _settingsModel;

		private readonly RealmModel _realmModel;

		private readonly InfoPanelDialogModel _dialogModel;

		public CloseMovableInfoPanelDialogInputUpdater(RealmModel realmModel, InputActions inputActions, InBattleSettingsModel settingsModel)
		{
		}

		public void Update()
		{
		}
	}
}
