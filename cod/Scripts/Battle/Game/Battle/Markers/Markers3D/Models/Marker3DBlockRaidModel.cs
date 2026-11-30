using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models
{
	public class Marker3DBlockRaidModel : Marker3DModel
	{
		public enum RaidMarkerType
		{
			RaidedTimer = 0,
			UnRaidedTimer = 1,
			UnRaidedTimerExpired = 2,
			RaidedTimerExpired = 3
		}

		[CompilerGenerated]
		private readonly FlagComponent _003CIsPlayerInsideVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetColliderComponent _003CTargetCollider_003Ek__BackingField;

		public FlagComponent IsPlayerInsideVehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPlayerInsideVehicle_003Ek__BackingField;
			}
		}

		public TimerComponent Timer { get; set; }

		public TargetColliderComponent TargetCollider
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetCollider_003Ek__BackingField;
			}
		}

		public RaidMarkerType StateType { get; set; }

		public Marker3DBlockRaidModel(MapMarkerType markerType, RaidMarkerType stateType, Vector3 position, long endTs, HashSet<Collider> targetColliders)
			: base(MapMarkerType.Player, default(Vector3))
		{
		}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)

	}
}
