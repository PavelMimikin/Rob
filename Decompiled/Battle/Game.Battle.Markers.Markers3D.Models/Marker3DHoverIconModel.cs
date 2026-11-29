using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models;

public sealed class Marker3DHoverIconModel : Marker3DModel
{
	public TargetColliderComponent TargetCollider { get; }

	public Marker3DHoverIconModel(MapMarkerType markerType, Vector3 position, HashSet<Collider> targetColliders)
		: base(MapMarkerType.Player, default)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
