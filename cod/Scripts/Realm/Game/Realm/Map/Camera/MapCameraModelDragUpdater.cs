using Core.Updater;
using Game.Global.UI.Camera;
using UnityEngine;

namespace Game.Realm.Map.Camera
{
	public class MapCameraModelDragUpdater : IUpdater
	{
		private readonly MapCameraModel _mapCameraModel;

		private readonly MapCameraLastScreenPositionModel _lastScreenPositionModel;

		private readonly CameraDragInputView _dragInputView;

		private readonly Camera _camera;

		private readonly MapCameraSettingsViewDescription _cameraSettings;

		private Vector3 _lastVelocity;

		public MapCameraModelDragUpdater(MapCameraModel mapCameraModel, MapCameraLastScreenPositionModel lastScreenPositionModel, CameraDragInputView dragInputView, Camera camera, MapCameraSettingsViewDescription cameraSettings)
		{
		}

		public void Update()
		{
		}
	}
}
