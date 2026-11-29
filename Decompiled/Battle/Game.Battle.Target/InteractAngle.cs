using System;
using UnityEngine;

namespace Game.Battle.Target;

[Serializable]
public struct InteractAngle : ISerializationCallbackReceiver
{
	[SerializeField]
	[Range(0f, 180f)]
	private float _angle = 0f;

	public float Value => 0f;

	public float Cos { get; private set; } = 0f;

	public InteractAngle(float angle)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
