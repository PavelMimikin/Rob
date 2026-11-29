using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models;

public abstract class Marker3DModel
{
	public MarkerTypeComponent MarkerType { get; }

	public PositionComponent Position { get; }

	protected Marker3DModel(MapMarkerType markerType, Vector3 position)
	{
	}
}
