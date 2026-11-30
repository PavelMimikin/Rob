using System;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	public struct BezierCurve : IEquatable<BezierCurve>
	{
		public float3 P0;

		public float3 P1;

		public float3 P2;

		public float3 P3;

		public float3 Tangent0
		{
			get
			{
				return default(float3);
			}
			set
			{
			}
		}

		public float3 Tangent1
		{
			get
			{
				return default(float3);
			}
			set
			{
			}
		}

		public BezierCurve(float3 p0, float3 p1)
		{
			P0 = default(float3);
			P1 = default(float3);
			P2 = default(float3);
			P3 = default(float3);
		}

		public BezierCurve(float3 p0, float3 p1, float3 p2)
		{
			P0 = default(float3);
			P1 = default(float3);
			P2 = default(float3);
			P3 = default(float3);
		}

		public BezierCurve(float3 p0, float3 p1, float3 p2, float3 p3)
		{
			P0 = default(float3);
			P1 = default(float3);
			P2 = default(float3);
			P3 = default(float3);
		}

		public BezierCurve(BezierKnot a, BezierKnot b)
		{
			P0 = default(float3);
			P1 = default(float3);
			P2 = default(float3);
			P3 = default(float3);
		}

		public BezierCurve Transform(float4x4 matrix)
		{
			return default(BezierCurve);
		}

		public static BezierCurve FromTangent(float3 pointA, float3 tangentOutA, float3 pointB, float3 tangentInB)
		{
			return default(BezierCurve);
		}

		public BezierCurve GetInvertedCurve()
		{
			return default(BezierCurve);
		}

		public bool Equals(BezierCurve other)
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

		public static bool operator ==(BezierCurve left, BezierCurve right)
		{
			return false;
		}

		public static bool operator !=(BezierCurve left, BezierCurve right)
		{
			return false;
		}
	}
}
