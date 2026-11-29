using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

public struct Vector2d
{
	public double x = 0.0;

	public double y = 0.0;

	public static Vector2d zero;

	public double magnitude => 0.0;

	public double sqrMagnitude => 0.0;

	public double absSize => 0.0;

	public Vector2d normalized => default;

	public Vector2d(Vector3 vector)
	{
	}

	public Vector2d(double x, double y)
	{
	}

	public static implicit operator Vector2(Vector2d a)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static implicit operator Vector3d(Vector2d a)
	{
		return default;
	}

	public static Vector2d operator -(Vector2d a, Vector2d b)
	{
		return default;
	}

	public static Vector2d operator +(Vector2d a, Vector2d b)
	{
		return default;
	}

	public static double operator *(Vector2d a, Vector2d b)
	{
		return 0.0;
	}

	public static Vector2d operator *(Vector2d a, double b)
	{
		return default;
	}

	public static Vector2d operator *(double b, Vector2d a)
	{
		return default;
	}

	public static Vector2d operator /(Vector2d a, double b)
	{
		return default;
	}

	public static double Dot(Vector2d a, Vector2d b)
	{
		return 0.0;
	}
}
