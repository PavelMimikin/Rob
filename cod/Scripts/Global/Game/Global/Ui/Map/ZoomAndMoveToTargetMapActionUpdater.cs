using Core.Updater;
using Game.Global.UI.Map;
using UnityEngine;

namespace Game.Global.Ui.Map
{
	public class ZoomAndMoveToTargetMapActionUpdater : IUpdater
	{
		private readonly MapModel _mapModel;

		private readonly MapView _mapView;

		private ZoomAndMoveToTargetMapAction _action;

		private Vector2 _fromPosition;

		private Vector2 _toPosition;

		private float _fromZoom;

		private float _toZoom;

		private float _progress;

		public ZoomAndMoveToTargetMapActionUpdater(MapModel mapModel, MapView mapView)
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
