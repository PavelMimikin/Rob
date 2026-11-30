using Core.Updater;
using Game.Global.UI.Map;
using UnityEngine;

namespace Game.Battle.Map
{
	internal class ScaleObjectsViewUpdater : IUpdater
	{
		private readonly RectTransform[] _scaleContentObjects;

		private readonly MapView _mapView;

		public ScaleObjectsViewUpdater(RectTransform[] scaleContentObjects, MapView mapView)
		{
		}

		public void Update()
		{
		}
	}
}
