using System;
using Unity.Mathematics;

namespace UnityEngine.Splines;

[Serializable]
public struct BezierKnot : ISerializationCallbackReceiver, IEquatable<BezierKnot>
{
	public float3 Position = default;

	public float3 TangentIn = default;

	public float3 TangentOut = default;

	public quaternion Rotation = default;

	public BezierKnot(float3 position)
	{
	}

	public BezierKnot(float3 position, float3 tangentIn, float3 tangentOut)
	{
	}

	public BezierKnot(float3 position, float3 tangentIn, float3 tangentOut, quaternion rotation)
	{
	}

	public BezierKnot Transform(float4x4 matrix)
	{
		return default;
	}

	public static BezierKnot operator +(BezierKnot knot, float3 rhs)
	{
		return default;
	}

	public static BezierKnot operator -(BezierKnot knot, float3 rhs)
	{
		return default;
	}

	internal BezierKnot BakeTangentDirectionToRotation(bool mirrored, BezierTangent main = BezierTangent.Out)
	{
		return default;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	public override string ToString()
	{
		return null;
	}

	public bool Equals(BezierKnot other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
