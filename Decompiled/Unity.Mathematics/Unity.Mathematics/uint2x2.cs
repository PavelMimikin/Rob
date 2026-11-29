using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;

namespace Unity.Mathematics;

[Serializable]
[Il2CppEagerStaticClassConstruction]
public struct uint2x2 : IEquatable<uint2x2>, IFormattable
{
	public uint2 c0 = default;

	public uint2 c1 = default;

	public static readonly uint2x2 identity;

	public static readonly uint2x2 zero;

	public ref uint2 this[int index]
	{
		get
		{
			throw null;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x2(uint2 c0, uint2 c1)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x2(uint m00, uint m01, uint m10, uint m11)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x2(uint v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x2(bool v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x2(bool2x2 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x2(int v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x2(int2x2 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x2(float v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x2(float2x2 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x2(double v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint2x2(double2x2 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator uint2x2(uint v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x2(bool v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x2(bool2x2 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x2(int v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x2(int2x2 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x2(float v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x2(float2x2 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x2(double v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint2x2(double2x2 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator *(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator *(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator *(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator +(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator +(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator +(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator -(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator -(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator -(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator /(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator /(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator /(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator %(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator %(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator %(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator ++(uint2x2 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator --(uint2x2 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator <(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator <(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator <(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator <=(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator <=(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator <=(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator >(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator >(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator >(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator >=(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator >=(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator >=(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator -(uint2x2 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator +(uint2x2 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator <<(uint2x2 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator >>(uint2x2 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator ==(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator ==(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator ==(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator !=(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator !=(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool2x2 operator !=(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator ~(uint2x2 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator &(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator &(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator &(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator |(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator |(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator |(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator ^(uint2x2 lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator ^(uint2x2 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint2x2 operator ^(uint lhs, uint2x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(uint2x2 rhs)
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
