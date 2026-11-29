using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models;

public sealed class Marker3DNpcModel : Marker3DModel
{
	public FlagComponent IsVigilant { get; }

	public FlagComponent IsDead { get; }

	public Marker3DNpcModel(MapMarkerType markerType, Vector3 position, bool isVigilant)
		: base(MapMarkerType.Player, default)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
