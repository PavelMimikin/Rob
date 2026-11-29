using System.Collections.Generic;
using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models;

public class Marker3DBlockRaidModel : Marker3DModel
{
	public enum RaidMarkerType
	{
		RaidedTimer,
		UnRaidedTimer,
		UnRaidedTimerExpired,
		RaidedTimerExpired
	}

	public FlagComponent IsPlayerInsideVehicle { get; }

	public TimerComponent Timer { get; set; }

	public TargetColliderComponent TargetCollider { get; }

	public RaidMarkerType StateType { get; set; }

	public Marker3DBlockRaidModel(MapMarkerType markerType, RaidMarkerType stateType, Vector3 position, long endTs, HashSet<Collider> targetColliders)
		: base(MapMarkerType.Player, default)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
