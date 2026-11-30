using Game.Global.Ui.Map;

namespace Game.Global.UI.Map
{
	public class MapModel
	{
		public IMapAction Action { get; set; }

		public float NormalizedZoom { get; set; }

		public bool IsInputLocked { get; set; }
	}
}
