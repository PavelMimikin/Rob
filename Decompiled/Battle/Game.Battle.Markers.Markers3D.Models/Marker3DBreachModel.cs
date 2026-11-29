using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models;

public sealed class Marker3DBreachModel : Marker3DModel
{
	public FlagComponent IsVehicle { get; }

	public FlagComponent IsPlayerInsideVehicle { get; }

	public TimerComponent Timer { get; }

	public TargetColliderComponent TargetCollider { get; }

	public Marker3DBreachModel(MapMarkerType markerType, Vector3 position, bool isVehicle, long endTs, HashSet<Collider> targetColliders)
		: base(MapMarkerType.Player, default)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
