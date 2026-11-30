using Core.Updater;
using UI;

namespace Game.Global.UI.Map
{
	public class MapZoomSliderInputUpdater : IUpdater
	{
		private readonly SliderView _view;

		private readonly MapModel _mapModel;

		private float _lastZoom;

		public MapZoomSliderInputUpdater(MapModel mapModel, SliderView view)
		{
		}

		public void Update()
		{
		}
	}
}
