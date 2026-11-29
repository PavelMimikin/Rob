using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(false)]
public struct Quaternion
{
	[Key(0)]
	public float x = 0f;

	[Key(1)]
	public float y = 0f;

	[Key(2)]
	public float z = 0f;

	[Key(3)]
	public float w = 0f;

	[SerializationConstructor]
	public Quaternion(float x, float y, float z, float w)
	{
	}

	public Quaternion(Quaternion quaternion)
	{
	}

	public static implicit operator Quaternion(Quaternion v)
	{
		return default;
	}

	public static implicit operator Quaternion(Quaternion v)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
