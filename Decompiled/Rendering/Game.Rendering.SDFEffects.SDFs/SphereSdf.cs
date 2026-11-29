using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Rendering.SDFEffects.SDFs;

[Serializable]
public struct SphereSdf
{
	[SerializeField]
	[HideInInspector]
	private Vector3 _localScaleOffset;

	[field: SerializeField]
	[field: Tooltip("Transform that the sphere's center and radius are relative to. Uses local position, rotation, and scale relative to the emitter when unset.")]
	public Transform RelativeTransform { get; private set; } = null;

	[field: SerializeField]
	public Vector3 LocalCenter
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Vector3 LocalRotation
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector3 LocalScale
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	[field: SerializeField]
	[field: Min(0f)]
	public float Radius { get; private set; }

	public SphereSdf(Vector3 localCenter, float radius, Transform relativeTransform = null)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		LocalCenter = default;
		LocalRotation = default;
		_localScaleOffset = default;
		Radius = 0f;
	}
}
