using System;
using Game.Battle.Map;

namespace Game.Battle;

public struct MapMarkerViewData
{
	public MapMarkerView View { get; set; } = null;

	public MapMarkerViewDescription ViewDescription { get; set; } = null;

	public IDisposable Content { get; set; } = null;

	public MapMarkerViewData(MapMarkerView view, MapMarkerViewDescription viewDescription, IDisposable content)
	{
	}
}
