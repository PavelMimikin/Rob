using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;

namespace Unity.Mathematics.Geometry;

[Serializable]
[Il2CppEagerStaticClassConstruction]
public struct MinMaxAABB(float3 min, float3 max) : IEquatable<MinMaxAABB>
{
	public float3 Min = default;

	public float3 Max = default;

	public float3 Extents => default;

	public float3 HalfExtents => default;

	public float3 Center => default;

	public bool IsValid => false;

	public float SurfaceArea => 0f;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static MinMaxAABB CreateFromCenterAndExtents(float3 center, float3 extents)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static MinMaxAABB CreateFromCenterAndHalfExtents(float3 center, float3 halfExtents)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Contains(float3 point)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Contains(MinMaxAABB aabb)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Overlaps(MinMaxAABB aabb)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Expand(float signedDistance)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Encapsulate(MinMaxAABB aabb)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Encapsulate(float3 point)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(MinMaxAABB other)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override string ToString()
	{
		return null;
	}
}
