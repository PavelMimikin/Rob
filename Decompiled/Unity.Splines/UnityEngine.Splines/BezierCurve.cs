using System;
using Unity.Mathematics;

namespace UnityEngine.Splines;

public struct BezierCurve : IEquatable<BezierCurve>
{
	public float3 P0 = default;

	public float3 P1 = default;

	public float3 P2 = default;

	public float3 P3 = default;

	public float3 Tangent0
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float3 Tangent1
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public BezierCurve(float3 p0, float3 p1)
	{
	}

	public BezierCurve(float3 p0, float3 p1, float3 p2)
	{
	}

	public BezierCurve(float3 p0, float3 p1, float3 p2, float3 p3)
	{
	}

	public BezierCurve(BezierKnot a, BezierKnot b)
	{
	}

	public BezierCurve Transform(float4x4 matrix)
	{
		return default;
	}

	public static BezierCurve FromTangent(float3 pointA, float3 tangentOutA, float3 pointB, float3 tangentInB)
	{
		return default;
	}

	public BezierCurve GetInvertedCurve()
	{
		return default;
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
