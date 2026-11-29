using System.Collections.Generic;

namespace Game.Battle.Map;

public class MapMarkersModel
{
	private readonly List<IMapMarkerModel> _newMarkers;

	private readonly List<IMapMarkerModel> _removeMarkers;

	public readonly Dictionary<IMapMarkerModel, MapMarkerViewData> StaticMarkerViews;

	public readonly Dictionary<IMapMarkerModel, MapMarkerViewData> DynamicMarkerViews;

	public List<IMapMarkerModel> NewMarkers => null;

	public List<IMapMarkerModel> RemoveMarkers => null;

	public HashSet<IMapMarkerModel> Markers { get; }

	public void AddMarker(IMapMarkerModel model)
	{
	}

	public void RemoveMarker(IMapMarkerModel model)
	{
	}
}
