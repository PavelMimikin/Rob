using Core.Updater;
using Game.Global.UI.Camera;

namespace Game.Realm.Map.Camera
{
	public class KeyboardMapCameraModelZoomUpdater : IUpdater
	{
		private readonly MapCameraModel _mapCameraModel;

		private readonly CameraHoverInputView _hoverInputView;

		private readonly InputActions.BattleActions _inputActions;

		private readonly MapCameraSettingsViewDescription _cameraSettings;

		public KeyboardMapCameraModelZoomUpdater(MapCameraModel mapCameraModel, CameraHoverInputView hoverInputView, InputActions.BattleActions inputActions, MapCameraSettingsViewDescription cameraSettings)
		{
		}

		public void Update()
		{
		}
	}
}
