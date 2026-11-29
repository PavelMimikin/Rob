using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Rendering.SDFEffects.SDFs;

[Serializable]
public struct BoxSdf
{
	[SerializeField]
	[HideInInspector]
	private Vector3 _localScaleOffset;

	[field: SerializeField]
	[field: Tooltip("Transform that the box's center, orientation, and size are relative to. Uses local position, rotation, and scale relative to the emitter when unset.")]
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
	public Vector3 Size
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
	[field: Tooltip("Use this box's effect type instead of the emitter's effect type.")]
	public bool OverrideEffectType { get; private set; }

	[field: SerializeField]
	public SDFEffectType Type { get; private set; }

	public BoxSdf(Vector3 localCenter, Vector3 size, Transform relativeTransform = null, bool overrideEffectType = false, SDFEffectType type = SDFEffectType.All)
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
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		LocalCenter = default;
		LocalRotation = default;
		_localScaleOffset = default;
		Size = default;
		OverrideEffectType = false;
		Type = SDFEffectType.All;
	}
}
