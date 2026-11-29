using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;

namespace Unity.Mathematics;

[Serializable]
[Il2CppEagerStaticClassConstruction]
public struct int3x2 : IEquatable<int3x2>, IFormattable
{
	public int3 c0 = default;

	public int3 c1 = default;

	public static readonly int3x2 zero;

	public ref int3 this[int index]
	{
		get
		{
			throw null;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x2(int3 c0, int3 c1)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x2(int m00, int m01, int m10, int m11, int m20, int m21)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x2(int v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x2(bool v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x2(bool3x2 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x2(uint v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x2(uint3x2 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x2(float v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x2(float3x2 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x2(double v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x2(double3x2 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator int3x2(int v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x2(bool v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x2(bool3x2 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x2(uint v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x2(uint3x2 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x2(float v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x2(float3x2 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x2(double v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x2(double3x2 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator *(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator *(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator *(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator +(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator +(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator +(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator -(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator -(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator -(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator /(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator /(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator /(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator %(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator %(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator %(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator ++(int3x2 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator --(int3x2 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator <(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator <(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator <(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator <=(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator <=(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator <=(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator >(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator >(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator >(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator >=(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator >=(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator >=(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator -(int3x2 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator +(int3x2 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator <<(int3x2 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator >>(int3x2 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator ==(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator ==(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator ==(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator !=(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator !=(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x2 operator !=(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator ~(int3x2 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator &(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator &(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator &(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator |(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator |(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator |(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator ^(int3x2 lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator ^(int3x2 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x2 operator ^(int lhs, int3x2 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(int3x2 rhs)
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
