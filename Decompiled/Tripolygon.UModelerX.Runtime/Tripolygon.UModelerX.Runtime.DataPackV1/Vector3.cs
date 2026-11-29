using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(false)]
public struct Vector3
{
	[Key(0)]
	public float x = 0f;

	[Key(1)]
	public float y = 0f;

	[Key(2)]
	public float z = 0f;

	[SerializationConstructor]
	public Vector3(float x, float y, float z)
	{
	}

	public Vector3(Vector3 vector)
	{
	}

	public static implicit operator Vector3(Vector3 v)
	{
		return default;
	}

	public static implicit operator Vector3(Vector3 v)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static Vector3[] Convert(Vector3[] v)
	{
		return null;
	}

	public static Vector3[] Convert(Vector3[] v)
	{
		return null;
	}

	public static Vector3 operator *(Vector3 a, float d)
	{
		return default;
	}
}
