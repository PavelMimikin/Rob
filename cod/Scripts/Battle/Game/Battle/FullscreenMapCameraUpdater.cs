using Core.Updater;
using Game.Battle.Map;
using Game.Locations;

namespace Game.Battle
{
	public class FullscreenMapCameraUpdater : IUpdater
	{
		private const float _eps = 0.001f;

		private readonly MapMeshView _mapMeshView;

		private readonly MapConfigModel _mapConfigModel;

		private float _cameraSize;

		public FullscreenMapCameraUpdater(MapMeshView mapMeshView, MapConfigModel mapConfigModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateFullscreenPosition()
		{
		}

		private void UpdateFullscreenZoom()
		{
		}
	}
}
