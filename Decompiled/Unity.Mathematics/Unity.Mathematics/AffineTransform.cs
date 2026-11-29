using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;

namespace Unity.Mathematics;

[Serializable]
[Il2CppEagerStaticClassConstruction]
public struct AffineTransform : IEquatable<AffineTransform>, IFormattable
{
	public float3x3 rs = default;

	public float3 t = default;

	public static readonly AffineTransform identity;

	public static readonly AffineTransform zero;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public AffineTransform(float3 translation, quaternion rotation)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public AffineTransform(float3 translation, quaternion rotation, float3 scale)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public AffineTransform(float3 translation, float3x3 rotationScale)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public AffineTransform(float3x3 rotationScale)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public AffineTransform(RigidTransform rigid)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public AffineTransform(float3x4 m)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public AffineTransform(float4x4 m)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator float3x4(AffineTransform m)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator float4x4(AffineTransform m)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(AffineTransform rhs)
	{
		return false;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override int GetHashCode()
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override string ToString()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}
}
