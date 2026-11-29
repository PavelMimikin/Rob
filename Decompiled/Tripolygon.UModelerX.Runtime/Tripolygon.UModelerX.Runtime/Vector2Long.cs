using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UMX3rdParty.Clipper2Lib;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

public struct Vector2Long
{
	public class Vector2LongComparer : IEqualityComparer<Vector2Long>
	{
		public bool Equals(Vector2Long a, Vector2Long b)
		{
			return false;
		}

		public int GetHashCode(Vector2Long edgeKey)
		{
			return 0;
		}
	}

	public long x = 0L;

	public long y = 0L;

	internal static Vector2Long zero;

	public const double VectorLongPrecision = 10000.0;

	public Vector2Long(Vector2 vector)
	{
	}

	public Vector2Long(Point64 vector)
	{
	}

	public Vector2Long(long x, long y)
	{
	}

	public Vector2Long(double x, double y)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Vector2Long(Vector2 v)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Vector2(Vector2Long v)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static Vector2Long operator +(Vector2Long a, Vector2Long b)
	{
		return default;
	}

	public static Vector2Long operator -(Vector2Long a, Vector2Long b)
	{
		return default;
	}

	public static double operator *(Vector2Long a, Vector2Long b)
	{
		return 0.0;
	}

	public static Vector2Long operator *(Vector2Long a, double b)
	{
		return default;
	}

	internal static float Distance(Vector2Long min, Vector2Long max)
	{
		return 0f;
	}
}
