using Core.Updater;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Realm.Map.Camera;
using Game.Realm.Sectors;

namespace Game.Realm.Inputs
{
	public class RealmTriggerredSelectionProcessUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmGridView _gridView;

		private readonly MapCameraSettingsViewDescription _cameraSettings;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		public RealmTriggerredSelectionProcessUpdater(RealmModel realmModel, RealmGridView gridView, MapCameraSettingsViewDescription cameraSettings, GameSettingsModel gameSettings, StreamerModeModel streamerModeModel)
		{
		}

		public void Update()
		{
		}
	}
}
