using Core.Updater;
using Game.Global;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Realm.Map.Selection;
using Game.Shared.Models;

namespace Game.Realm.Map.InfoPanel
{
	public class RealmSelectionSoundUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private RealmSelection _selection;

		private bool _hasQuickAccessSelection;

		private bool _hasHiddenQuickAccessSelection;

		public RealmSelectionSoundUpdater(GlobalModel globalModel, RealmModel realmModel)
		{
		}

		public void Update()
		{
		}
	}
}
