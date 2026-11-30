using Core.Updater;

namespace Game.Global.UI.Map
{
	public class MapViewUpdater : IUpdater
	{
		private const float _tollerance = 0.001f;

		private readonly MapModel _mapModel;

		private readonly MapView _mapView;

		private readonly float _minZoomSize;

		private readonly float _maxZoomSize;

		private float _wasZoom;

		private bool _wasInputLocked;

		public MapViewUpdater(MapModel mapModel, MapView mapView, float minZoomSize, float maxZoomSize)
		{
		}

		public void Update()
		{
		}

		private void UpdateViewByZoom()
		{
		}

		private void UpdateViewByInputLock()
		{
		}
	}
}
