using Core.Updater;
using Game.Global.UI.Camera;

namespace Game.Realm.Map.Camera
{
	public class TouchMapCameraModelZoomUpdater : IUpdater
	{
		private readonly MapCameraModel _mapCameraModel;

		private readonly MapCameraLastScreenPositionModel _lastScreenPositionModel;

		private readonly CameraDragInputView _dragInputView;

		private readonly MapCameraSettingsViewDescription _cameraSettings;

		private bool _wasZooming;

		private float _wasFingersDistance;

		public TouchMapCameraModelZoomUpdater(MapCameraModel mapCameraModel, MapCameraLastScreenPositionModel lastScreenPositionModel, CameraDragInputView dragInputView, MapCameraSettingsViewDescription cameraSettings)
		{
		}

		public void Update()
		{
		}
	}
}
