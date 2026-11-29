using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(false)]
public struct Vector2
{
	[Key(0)]
	public float x = 0f;

	[Key(1)]
	public float y = 0f;

	[SerializationConstructor]
	public Vector2(float x, float y)
	{
	}

	public Vector2(Vector2 vector)
	{
	}

	public static implicit operator Vector2(Vector2 v)
	{
		return default;
	}

	public static implicit operator Vector2(Vector2 v)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static Vector2[] Convert(Vector2[] v)
	{
		return null;
	}

	public static Vector2[] Convert(Vector2[] v)
	{
		return null;
	}
}
