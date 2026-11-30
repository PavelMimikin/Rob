using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models
{
	public sealed class Marker3DBreachModel : Marker3DModel
	{
		[CompilerGenerated]
		private readonly FlagComponent _003CIsVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly FlagComponent _003CIsPlayerInsideVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimerComponent _003CTimer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetColliderComponent _003CTargetCollider_003Ek__BackingField;

		public FlagComponent IsVehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CIsVehicle_003Ek__BackingField;
			}
		}

		public FlagComponent IsPlayerInsideVehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPlayerInsideVehicle_003Ek__BackingField;
			}
		}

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

		public Marker3DBreachModel(MapMarkerType markerType, Vector3 position, bool isVehicle, long endTs, HashSet<Collider> targetColliders)
			: base(MapMarkerType.Player, default(Vector3))
		{
		}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)

	}
}
