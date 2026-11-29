using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models;

public class Marker3DCargoWorkbenchModel : Marker3DModel
{
	public TimerComponent Timer { get; }

	public Marker3DCargoWorkbenchModel(MapMarkerType markerType, Vector3 position, long endTs)
		: base(MapMarkerType.Player, default)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
