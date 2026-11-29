using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;

namespace Unity.Mathematics;

[Serializable]
[Il2CppEagerStaticClassConstruction]
public struct uint4x4 : IEquatable<uint4x4>, IFormattable
{
	public uint4 c0 = default;

	public uint4 c1 = default;

	public uint4 c2 = default;

	public uint4 c3 = default;

	public static readonly uint4x4 identity;

	public static readonly uint4x4 zero;

	public ref uint4 this[int index]
	{
		get
		{
			throw null;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint4x4(uint4 c0, uint4 c1, uint4 c2, uint4 c3)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint4x4(uint m00, uint m01, uint m02, uint m03, uint m10, uint m11, uint m12, uint m13, uint m20, uint m21, uint m22, uint m23, uint m30, uint m31, uint m32, uint m33)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint4x4(uint v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint4x4(bool v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint4x4(bool4x4 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint4x4(int v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint4x4(int4x4 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint4x4(float v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint4x4(float4x4 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint4x4(double v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint4x4(double4x4 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator uint4x4(uint v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint4x4(bool v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint4x4(bool4x4 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint4x4(int v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint4x4(int4x4 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint4x4(float v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint4x4(float4x4 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint4x4(double v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator uint4x4(double4x4 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator *(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator *(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator *(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator +(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator +(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator +(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator -(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator -(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator -(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator /(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator /(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator /(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator %(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator %(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator %(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator ++(uint4x4 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator --(uint4x4 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator <(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator <(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator <(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator <=(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator <=(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator <=(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator >(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator >(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator >(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator >=(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator >=(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator >=(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator -(uint4x4 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator +(uint4x4 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator <<(uint4x4 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator >>(uint4x4 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator ==(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator ==(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator ==(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator !=(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator !=(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool4x4 operator !=(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator ~(uint4x4 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator &(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator &(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator &(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator |(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator |(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator |(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator ^(uint4x4 lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator ^(uint4x4 lhs, uint rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint4x4 operator ^(uint lhs, uint4x4 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(uint4x4 rhs)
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
