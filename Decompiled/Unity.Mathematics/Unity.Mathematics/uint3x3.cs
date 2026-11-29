using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;

namespace Unity.Mathematics;

[Serializable]
[Il2CppEagerStaticClassConstruction]
public struct uint3x3 : IEquatable<uint3x3>, IFormattable
{
	public uint3 c0 = default;

	public uint3 c1 = default;

	public uint3 c2 = default;

	public static readonly uint3x3 identity;

	public static readonly uint3x3 zero;

	public ref uint3 this[int index]
	{
		get
		{
			throw null;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint3x3(uint3 c0, uint3 c1, uint3 c2)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint3x3(uint m00, uint m01, uint m02, uint m10, uint m11, uint m12, uint m20, uint m21, uint m22)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint3x3(uint v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint3x3(bool v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint3x3(bool3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint3x3(int v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint3x3(int3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint3x3(float v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint3x3(float3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint3x3(double v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint3x3(double3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator uint3x3(uint v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint3x3(bool v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint3x3(bool3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint3x3(int v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint3x3(int3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint3x3(float v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint3x3(float3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint3x3(double v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint3x3(double3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator *(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator *(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator *(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator +(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator +(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator +(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator -(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator -(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator -(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator /(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator /(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator /(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator %(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator %(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator %(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator ++(uint3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator --(uint3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <=(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <=(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <=(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >=(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >=(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >=(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator -(uint3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator +(uint3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator <<(uint3x3 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator >>(uint3x3 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator ==(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator ==(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator ==(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator !=(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator !=(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator !=(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator ~(uint3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator &(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator &(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator &(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator |(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator |(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator |(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator ^(uint3x3 lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator ^(uint3x3 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint3x3 operator ^(uint lhs, uint3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(uint3x3 rhs)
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
