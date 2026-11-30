using Game.Battle.Map;
using Game.Global.UI.Map.Models;

namespace Game.Battle.ZoomLevel
{
	public class ZoomLevelActions
	{
		private readonly MapMarkerViewDescriptions _mapMarkerViewDescriptions;

		private readonly MapConfigModel _mapConfigModel;

		public ZoomLevelActions(MapMarkerViewDescriptions mapMarkerViewDescriptions, MapConfigModel mapConfigModel)
		{
		}

		public MapZoomLevel GetMapZoomLevel()
		{
			return MapZoomLevel.FirstLevel;
		}
	}
}
