using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;

namespace Unity.Mathematics;

[Serializable]
[Il2CppEagerStaticClassConstruction]
public struct double3x3 : IEquatable<double3x3>, IFormattable
{
	public double3 c0 = default;

	public double3 c1 = default;

	public double3 c2 = default;

	public static readonly double3x3 identity;

	public static readonly double3x3 zero;

	public ref double3 this[int index]
	{
		get
		{
			throw null;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double3x3(double3 c0, double3 c1, double3 c2)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double3x3(double m00, double m01, double m02, double m10, double m11, double m12, double m20, double m21, double m22)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double3x3(double v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double3x3(bool v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double3x3(bool3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double3x3(int v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double3x3(int3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double3x3(uint v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double3x3(uint3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double3x3(float v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double3x3(float3x3 v)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator double3x3(double v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator double3x3(bool v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator double3x3(bool3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator double3x3(int v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator double3x3(int3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator double3x3(uint v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator double3x3(uint3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator double3x3(float v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator double3x3(float3x3 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator *(double3x3 lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator *(double3x3 lhs, double rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator *(double lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator +(double3x3 lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator +(double3x3 lhs, double rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator +(double lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator -(double3x3 lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator -(double3x3 lhs, double rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator -(double lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator /(double3x3 lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator /(double3x3 lhs, double rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator /(double lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator %(double3x3 lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator %(double3x3 lhs, double rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator %(double lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator ++(double3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator --(double3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <(double3x3 lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <(double3x3 lhs, double rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <(double lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <=(double3x3 lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <=(double3x3 lhs, double rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator <=(double lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >(double3x3 lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >(double3x3 lhs, double rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >(double lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >=(double3x3 lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >=(double3x3 lhs, double rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator >=(double lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator -(double3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double3x3 operator +(double3x3 val)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator ==(double3x3 lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator ==(double3x3 lhs, double rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator ==(double lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator !=(double3x3 lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator !=(double3x3 lhs, double rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool3x3 operator !=(double lhs, double3x3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(double3x3 rhs)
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
