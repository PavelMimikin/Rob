using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models
{
	public class Marker3DCargoLootTimerModel : Marker3DModel
	{
		[CompilerGenerated]
		private readonly TimerComponent _003CTimer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetColliderComponent _003CTargetCollider_003Ek__BackingField;

		public TimerComponent Timer
		{
			[CompilerGenerated]
			get
			{
				return _003CTimer_003Ek__BackingField;
			}
		}

		public TargetColliderComponent TargetCollider
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetCollider_003Ek__BackingField;
			}
		}

		public Marker3DCargoLootTimerModel(MapMarkerType markerType, Vector3 position, long endTs, HashSet<Collider> targetColliders)
			: base(MapMarkerType.Player, default(Vector3))
		{
		}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)

	}
}
