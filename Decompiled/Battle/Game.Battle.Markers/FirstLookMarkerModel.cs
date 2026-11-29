using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using UnityEngine;

namespace Game.Battle.Markers;

public class FirstLookMarkerModel : IMarkerModel, IFirstLookMarkerModel
{
	private readonly HashSet<Collider> _targetColliders;

	private Vector3 _lastTargetColliderPosition;

	public Marker Marker { get; }

	public Vector3 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool ForceRemove { get; set; }

	public bool Loop => false;

	public ReadOnly.HashSet<Collider> TargetColliders { get; }

	public Vector3 TargetColliderPosition
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public float RaycastLength { get; }

	public bool HasSeenMarker { get; set; }

	public long StartTs { get; }

	public bool UseGlowAnimation { get; }

	public FirstLookMarkerModel(Marker marker, Vector3 position, HashSet<Collider> targetColliders, float raycastLength, long startTs, bool useGlowAnimation)
	{
	}
}
