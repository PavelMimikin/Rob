using System;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	[Serializable]
	public struct BezierKnot : ISerializationCallbackReceiver, IEquatable<BezierKnot>
	{
		public float3 Position;

		public float3 TangentIn;

		public float3 TangentOut;

		public quaternion Rotation;

		public BezierKnot(float3 position)
		{
			Position = default(float3);
			TangentIn = default(float3);
			TangentOut = default(float3);
			Rotation = default(quaternion);
		}

		public BezierKnot(float3 position, float3 tangentIn, float3 tangentOut)
		{
			Position = default(float3);
			TangentIn = default(float3);
			TangentOut = default(float3);
			Rotation = default(quaternion);
		}

		public BezierKnot(float3 position, float3 tangentIn, float3 tangentOut, quaternion rotation)
		{
			Position = default(float3);
			TangentIn = default(float3);
			TangentOut = default(float3);
			Rotation = default(quaternion);
		}

		public BezierKnot Transform(float4x4 matrix)
		{
			return default(BezierKnot);
		}

		public static BezierKnot operator +(BezierKnot knot, float3 rhs)
		{
			return default(BezierKnot);
		}

		public static BezierKnot operator -(BezierKnot knot, float3 rhs)
		{
			return default(BezierKnot);
		}

		internal BezierKnot BakeTangentDirectionToRotation(bool mirrored, BezierTangent main = BezierTangent.Out)
		{
			return default(BezierKnot);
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
}
