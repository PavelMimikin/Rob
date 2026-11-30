using Core.Updater;
using UnityEngine;

namespace Game.Realm.Map.Camera
{
	public class MapCameraViewUpdater : IUpdater
	{
		private readonly MapCameraModel _mapCameraModel;

		private readonly MapCameraView _mapCameraView;

		private readonly MapCameraSettingsViewDescription _cameraSettings;

		private readonly Camera _camera;

		public MapCameraViewUpdater(MapCameraModel mapCameraModel, MapCameraView mapCameraView, MapCameraSettingsViewDescription cameraSettings, Camera camera)
		{
		}

		public void Update()
		{
		}

		private void UpdatePositionByBorder()
		{
		}

		private void UpdateMap(float interpolatePosition, float interpolateDistance)
		{
		}

		private static float BorderLerp(float lookValue, float borderValue, float length)
		{
			return 0f;
		}
	}
}
