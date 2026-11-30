using Core.Updater;
using Game.Realm.Map.Camera;
using UnityEngine;

namespace Game.Realm.Map.Zoom
{
	public class RealmZoomSliderHandleUpdater : IUpdater
	{
		private readonly MapCameraModel _model;

		private readonly RectTransform _handleView;

		public RealmZoomSliderHandleUpdater(MapCameraModel model, RectTransform handleView)
		{
		}

		public void Update()
		{
		}
	}
}
