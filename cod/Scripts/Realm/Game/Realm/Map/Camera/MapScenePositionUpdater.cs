using Core;
using Core.Updater;
using Game.Global;
using Game.Global.PlayerPrefsFile;
using Game.Global.Settings;
using Game.Global.StreamerMode;

namespace Game.Realm.Map.Camera
{
	public class MapScenePositionUpdater : IUpdater
	{
		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly MapCameraModel _mapCameraModel;

		private readonly MapCameraSettingsViewDescription _cameraSettings;

		private readonly GameSettingsModel _gameSettings;

		private readonly StreamerModeModel _streamerModeModel;

		public MapScenePositionUpdater(GlobalModel globalModel, MapCameraModel mapCameraModel, MapCameraSettingsViewDescription cameraSettings, IRegisterDisposable disposable)
		{
		}

		private void Init()
		{
		}

		public void Update()
		{
		}
	}
}
