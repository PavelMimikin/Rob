using System;
using Game.Global.UI.Map;

namespace Game.Global.Ui.Map;

public class ZoomAndMoveToTargetMapAction : IMapAction
{
	public const float DefaultDuration = 0.5f;

	private readonly Action _onComplete;

	public MapPosition Position { get; }

	public float NormalizedZoom { get; }

	public bool Instantly { get; }

	public float Duration { get; }

	public ZoomAndMoveToTargetMapAction(MapPosition position, float normalizedZoom, bool instantly, float duration, Action onComplete)
	{
	}

	public void OnComplete()
	{
	}
}
