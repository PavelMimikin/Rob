using System.Collections.Generic;

namespace Game.Battle.Markers;

public class MarkersModel : IMarkersModel
{
	private int _counter;

	public readonly Dictionary<IMarkerModel, MarkerView> ActiveMarkers;

	public HashSet<IMarkerModel> IncomingMarkers { get; }

	public HashSet<IMarkerModel> Removed { get; }

	public void AddMarker(IMarkerModel model)
	{
	}

	public void RemoveMarker(IMarkerModel model)
	{
	}

	public void Clear()
	{
	}
}
