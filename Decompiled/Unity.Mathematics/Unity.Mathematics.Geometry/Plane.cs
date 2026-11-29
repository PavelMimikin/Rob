using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;

namespace Unity.Mathematics.Geometry;

[Serializable]
[DebuggerDisplay("{Normal}, {Distance}")]
[Il2CppEagerStaticClassConstruction]
public struct Plane
{
	public float4 NormalAndDistance = default;

	public float3 Normal
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float Distance
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Plane Flipped => default;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Plane(float coefficientA, float coefficientB, float coefficientC, float coefficientD)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Plane(float3 normal, float distance)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Plane(float3 normal, float3 pointInPlane)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Plane(float3 vector1InPlane, float3 vector2InPlane, float3 pointInPlane)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Plane CreateFromUnitNormalAndDistance(float3 unitNormal, float distance)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Plane CreateFromUnitNormalAndPointInPlane(float3 unitNormal, float3 pointInPlane)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Plane Normalize(Plane plane)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float4 Normalize(float4 planeCoefficients)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public float SignedDistanceToPoint(float3 point)
	{
		return 0f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public float3 Projection(float3 point)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator float4(Plane plane)
	{
		return default;
	}

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private void CheckPlaneIsNormalized()
	{
	}
}
