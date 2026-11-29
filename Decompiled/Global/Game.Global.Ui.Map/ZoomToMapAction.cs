using Game.Global.UI.Map;

namespace Game.Global.Ui.Map;

public class ZoomToMapAction : IMapAction
{
	public MapPosition Position { get; }

	public float NormalizedZoom { get; }

	public ZoomToMapAction(MapPosition position, float normalizedZoom)
	{
	}
}
