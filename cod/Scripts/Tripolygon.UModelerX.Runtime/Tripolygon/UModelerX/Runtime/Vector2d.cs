using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public struct Vector2d
	{
		public double x;

		public double y;

		public static Vector2d zero;

		public double magnitude
		{
			get
			{
				return 0.0;
			}
		}

		public double sqrMagnitude
		{
			get
			{
				return 0.0;
			}
		}

		public double absSize
		{
			get
			{
				return 0.0;
			}
		}

		public Vector2d normalized
		{
			get
			{
				return default(Vector2d);
			}
		}

		public Vector2d(Vector3 vector)
		{
			x = 0.0;
			y = 0.0;
		}

		public Vector2d(double x, double y)
		{
			this.x = 0.0;
			this.y = 0.0;
		}

		public static implicit operator Vector2(Vector2d a)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static implicit operator Vector3d(Vector2d a)
		{
			return default(Vector3d);
		}

		public static Vector2d operator -(Vector2d a, Vector2d b)
		{
			return default(Vector2d);
		}

		public static Vector2d operator +(Vector2d a, Vector2d b)
		{
			return default(Vector2d);
		}

		public static double operator *(Vector2d a, Vector2d b)
		{
			return 0.0;
		}

		public static Vector2d operator *(Vector2d a, double b)
		{
			return default(Vector2d);
		}

		public static Vector2d operator *(double b, Vector2d a)
		{
			return default(Vector2d);
		}

		public static Vector2d operator /(Vector2d a, double b)
		{
			return default(Vector2d);
		}

		public static double Dot(Vector2d a, Vector2d b)
		{
			return 0.0;
		}
	}
}
