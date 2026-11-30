using Core.Updater;
using Game.Global.UI.Map;
using UnityEngine;

namespace Game.Battle.Map
{
	internal class MapViewportSizeUpdater : IUpdater
	{
		private readonly Vector2 _mapSize;

		private readonly Vector2 _visualMargin;

		private readonly MapView _mapView;

		private readonly RectTransform _container;

		private Vector2 _wasViewportSize;

		public MapViewportSizeUpdater(Vector2 mapSize, Vector2 visualMargin, MapView mapView, RectTransform container)
		{
		}

		public void Update()
		{
		}
	}
}
