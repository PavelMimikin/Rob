using System;

namespace Game.Battle.Map
{
	public static class PointerMapRule
	{
		public static MapInfoPanelBehavior MapLeftClick(MapPoint mapPoint, MapDialogModel mapDialogModel)
		{
			return null;
		}

		public static MapMarkerBehavior MapSetMarkerClick(MapPoint mapPoint, IBuildingMapMarkerModel previousBuilding)
		{
			return null;
		}

		public static ValueTuple<MapMarkerBehavior, MapInfoPanelBehavior> GetBehaviorOnMapClick(MapPoint mapPoint, MapDialogModel mapDialogModel)
		{
			return default(ValueTuple<MapMarkerBehavior, MapInfoPanelBehavior>);
		}
	}
}
