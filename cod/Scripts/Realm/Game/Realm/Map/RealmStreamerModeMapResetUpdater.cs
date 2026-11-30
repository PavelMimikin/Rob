using Core.Updater;
using Game.Global;
using Game.Global.Settings;
using Game.Global.StreamerMode;
using Game.Realm.Map.Camera;

namespace Game.Realm.Map
{
	public class RealmStreamerModeMapResetUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		private readonly MapCameraSettingsViewDescription _cameraSettings;

		private bool _isStreamerMode;

		public RealmStreamerModeMapResetUpdater(GlobalModel globalModel, RealmModel realmModel, MapCameraSettingsViewDescription cameraSettings)
		{
		}

		public void Update()
		{
		}

		private void CloseDialogs()
		{
		}

		private void ZoomOut()
		{
		}
	}
}
