using Core.Updater;
using Game.Global.UI.Camera;
using Game.Realm.Map.Camera;
using Game.Shared.Models;

namespace Game.Realm.Map.Zoom
{
	public class ZoomViewInputUpdater : IUpdater
	{
		private readonly MapCameraModel _mapCameraModel;

		private readonly CameraDragInputView _dragInputView;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly RealmZoomView _zoomView;

		private readonly MapCameraSettingsViewDescription _cameraSettings;

		private float _wasValue;

		public ZoomViewInputUpdater(MapCameraModel mapCameraModel, CameraDragInputView dragInputView, GlobalUISoundModel uiSoundModel, RealmZoomView zoomView, MapCameraSettingsViewDescription cameraSettings)
		{
		}

		public void Update()
		{
		}
	}
}
