using Core.Updater;
using Game.Global.UI.Map;

namespace Game.Global.Ui.Map
{
	public class ZoomToMapActionUpdater : IUpdater
	{
		private const float _actionTime = 0.05f;

		private readonly MapModel _mapModel;

		private readonly MapView _mapView;

		private ZoomToMapAction _action;

		private float _progress;

		private float _fromZoom;

		private float _toZoom;

		public ZoomToMapActionUpdater(MapModel mapModel, MapView mapView)
		{
		}

		public void Update()
		{
		}

		private void Start()
		{
		}

		private void Process()
		{
		}

		private void Resolve()
		{
		}

		private void Reject()
		{
		}
	}
}
