using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;

namespace Unity.Mathematics;

[Serializable]
[Il2CppEagerStaticClassConstruction]
public struct int3x3 : IEquatable<int3x3>, IFormattable
{
	public int3 c0 = default;

	public int3 c1 = default;

	public int3 c2 = default;

	public static readonly int3x3 identity;

	public static readonly int3x3 zero;

	public ref int3 this[int index]
	{
		get
		{
			throw null;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x3(int3 c0, int3 c1, int3 c2)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x3(int m00, int m01, int m02, int m10, int m11, int m12, int m20, int m21, int m22)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x3(int v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x3(bool v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x3(bool3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x3(uint v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x3(uint3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x3(float v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x3(float3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x3(double v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int3x3(double3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator int3x3(int v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x3(bool v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x3(bool3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x3(uint v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x3(uint3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x3(float v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x3(float3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x3(double v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator int3x3(double3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator *(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator *(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator *(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator +(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator +(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator +(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator -(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator -(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator -(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator /(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator /(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator /(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator %(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator %(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator %(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator ++(int3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator --(int3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <=(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <=(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <=(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >=(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >=(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >=(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator -(int3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator +(int3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator <<(int3x3 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator >>(int3x3 x, int n)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator ==(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator ==(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator ==(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator !=(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator !=(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator !=(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator ~(int3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator &(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator &(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator &(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator |(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator |(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator |(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator ^(int3x3 lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator ^(int3x3 lhs, int rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int3x3 operator ^(int lhs, int3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(int3x3 rhs)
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
