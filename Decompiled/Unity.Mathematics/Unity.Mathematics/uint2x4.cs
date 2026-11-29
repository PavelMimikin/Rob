using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;

namespace Unity.Mathematics;

[Serializable]
[Il2CppEagerStaticClassConstruction]
public struct uint2x4 : IEquatable<uint2x4>, IFormattable
{
	public uint2 c0 = default;

	public uint2 c1 = default;

	public uint2 c2 = default;

	public uint2 c3 = default;

	public static readonly uint2x4 zero;

	public ref uint2 this[int index]
	{
		get
		{
			throw null;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x4(uint2 c0, uint2 c1, uint2 c2, uint2 c3)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x4(uint m00, uint m01, uint m02, uint m03, uint m10, uint m11, uint m12, uint m13)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x4(uint v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x4(bool v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x4(bool2x4 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x4(int v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x4(int2x4 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x4(float v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x4(float2x4 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x4(double v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x4(double2x4 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator uint2x4(uint v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x4(bool v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x4(bool2x4 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x4(int v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x4(int2x4 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x4(float v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x4(float2x4 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x4(double v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x4(double2x4 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator *(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator *(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator *(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator +(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator +(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator +(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator -(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator -(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator -(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator /(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator /(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator /(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator %(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator %(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator %(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator ++(uint2x4 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator --(uint2x4 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator <(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator <(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator <(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator <=(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator <=(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator <=(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator >(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator >(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator >(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator >=(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator >=(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator >=(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator -(uint2x4 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator +(uint2x4 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator <<(uint2x4 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator >>(uint2x4 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator ==(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator ==(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator ==(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator !=(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator !=(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x4 operator !=(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator ~(uint2x4 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator &(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator &(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator &(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator |(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator |(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator |(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator ^(uint2x4 lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator ^(uint2x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x4 operator ^(uint lhs, uint2x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(uint2x4 rhs)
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
