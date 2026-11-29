using System.Collections.Generic;
using UnityEngine;

namespace Game.Targets;

public class TargetHintObject
{
	private readonly Transform[] _hintPositions;

	private readonly Transform _objectTransform;

	public readonly bool HasHint;

	public HashSet<Collider> Colliders { get; }

	public Transform PingMarkerPosition { get; }

	public Vector3 ObjectPosition
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public TargetHintObject(HashSet<Collider> colliders, Transform objectTransform, Transform[] hintPositions, Transform pingMarkerPosition)
	{
	}

	public Transform GetHintTransform(Vector3 position)
	{
		return null;
	}

	public Vector3 GetHintPosition(Vector3 position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
